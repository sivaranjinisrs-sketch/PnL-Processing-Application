
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PnL.Application.DTO;
using PnL.Application.Interfaces;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace PnL.Infrastructure.Messaging
{
    public class PnLMessageConsumer : BackgroundService
    {
        private readonly RabbitMqSettings _settings;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<PnLMessageConsumer> _logger;

        public PnLMessageConsumer(IOptions<RabbitMqSettings> options, IServiceScopeFactory scopeFactory, ILogger<PnLMessageConsumer> logger)
        {
            _settings = options.Value;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }


        /// <summary>
        /// Entry point for the RabbitMQ background consumer.
        /// Establishes the connection, creates the channel,
        /// declares queues, starts message consumption,
        /// and keeps the consumer running for the application lifetime.
        /// </summary>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var factory = new ConnectionFactory
            {
                HostName = _settings.HostName,
                UserName = _settings.UserName,
                Password = _settings.Password
            };

            var queueName = _settings.QueueName;
            var deadLetterQueueName = _settings.DeadLetterQueueName;
            var retryQueueName = _settings.RetryQueueName;
            var maxRetryCount = _settings.MaxRetryCount;
            var retryDelay = _settings.RetryDelayMilliseconds;

            //Create Connection
            await using var connection = await factory.CreateConnectionAsync(stoppingToken);
            //Create Channel
            await using var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);

            await DeclareQueuesAsync(channel,stoppingToken);
            //Create Consumer
            var consumer = new AsyncEventingBasicConsumer(channel);
            //Register ReceivedAsync
            consumer.ReceivedAsync += async (sender, eventArgs) =>
            {
                await HandleMessageAsync( channel,eventArgs);
            };

            await channel.BasicConsumeAsync(queue: queueName,autoAck: false,consumer: consumer);

            await Task.Delay(Timeout.Infinite,stoppingToken);
        }


        /// <summary>
        /// Creates and configures the RabbitMQ queues required
        /// main processing queue,retry queue, and dead-letter queue.
        /// </summary>
        private async Task DeclareQueuesAsync(IChannel channel, CancellationToken cancellationToken)
        {
            await channel.QueueDeclareAsync(
                queue: _settings.QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null,
                cancellationToken: cancellationToken);

            await channel.QueueDeclareAsync(
                queue: _settings.DeadLetterQueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null,
                cancellationToken: cancellationToken);

            await channel.QueueDeclareAsync(
                queue: _settings.RetryQueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: new Dictionary<string, object?>
                {
            { "x-message-ttl", _settings.RetryDelayMilliseconds },
            { "x-dead-letter-exchange", "" },
            { "x-dead-letter-routing-key", _settings.QueueName }
                },
                cancellationToken: cancellationToken);
        }

        /// <summary>
        /// Processes a single RabbitMQ message.
        /// Deserializes the incoming payload, invokes the PnL processing service.
        /// </summary>
        private async Task HandleMessageAsync(IChannel channel,BasicDeliverEventArgs eventArgs)
        {
            try
            {
                var message = Encoding.UTF8.GetString(eventArgs.Body.ToArray());

                var row =JsonSerializer.Deserialize<PnLCSVRow>(message);

                if (row == null)
                {
                    throw new InvalidOperationException("Invalid PnL message");
                }

                using var scope =_scopeFactory.CreateScope();

                var pnlService = scope.ServiceProvider.GetRequiredService<IPnLService>();
                await pnlService.ProcessRecordsAsync(new List<PnLCSVRow> { row }, "RabbitMQ");

                await channel.BasicAckAsync(eventArgs.DeliveryTag,false);

                _logger.LogInformation("PnL message processed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,"Message processing failed");

                await HandleRetryAsync( channel,eventArgs);
            }
        }


        /// <summary>
        /// Handles message failures as whether message should be retried or moved to
        /// dead-letter queue after the retry limit is reached.
        /// </summary>
        private async Task HandleRetryAsync(IChannel channel,BasicDeliverEventArgs eventArgs)
        {
            try
            {
                var headers = eventArgs.BasicProperties.Headers;

                var retryCount = 0;

                if (headers != null &&headers.TryGetValue("x-retry-count", out var count))
                {
                    retryCount =Convert.ToInt32(count);
                }

                if (retryCount < _settings.MaxRetryCount)
                {
                    await PublishToRetryQueueAsync( channel,eventArgs,retryCount + 1);
                }
                else
                {
                    await PublishToDeadLetterQueueAsync( channel,eventArgs,retryCount);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Retry handler failed");

                await channel.BasicNackAsync( eventArgs.DeliveryTag,false, true);
            }
        }

        /// <summary>
        /// Publishes a message to the dead-letter queue after 3 retry attempts 
        /// </summary>
        private async Task PublishToRetryQueueAsync(IChannel channel,BasicDeliverEventArgs eventArgs,int retryCount)
        {
            var properties = new BasicProperties
            {
                Persistent = true,Headers = new Dictionary<string, object?>
        {
            { "x-retry-count", retryCount }
        }
            };

            await channel.BasicPublishAsync(
                exchange: "",
                routingKey: _settings.RetryQueueName,
                mandatory: false,
                basicProperties: properties,
                body: eventArgs.Body);

            await channel.BasicAckAsync(
                eventArgs.DeliveryTag,
                false);

            _logger.LogWarning("Message sent to retry queue. Retry Count: {RetryCount}", retryCount);
        }

        private async Task PublishToDeadLetterQueueAsync(IChannel channel,BasicDeliverEventArgs eventArgs, int retryCount)
        {
            var properties = new BasicProperties
            {
                Persistent = true, Headers = new Dictionary<string, object?>
        {
            { "x-retry-count", retryCount }
        }
            };

            await channel.BasicPublishAsync(
                exchange: "",
                routingKey: _settings.DeadLetterQueueName,
                mandatory: false,
                basicProperties: properties,
                body: eventArgs.Body);

            await channel.BasicAckAsync( eventArgs.DeliveryTag,false);

            _logger.LogError("Maximum retries reached. Message moved to DLQ.");
        }
    }
}
