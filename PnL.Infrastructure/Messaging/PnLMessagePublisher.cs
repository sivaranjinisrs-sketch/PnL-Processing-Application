using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace PnL.Infrastructure.Messaging
{
    public class PnLMessagePublisher
    {
        private readonly RabbitMqSettings _settings;

        public PnLMessagePublisher(IOptions<RabbitMqSettings> options)
        {
            _settings = options.Value;
        }

        public async Task PublishAsync<T>(T message)
        {
            var factory = new ConnectionFactory
            {
                HostName = _settings.HostName,
                UserName = _settings.UserName,
                Password = _settings.Password
            };

            await using var connection = await factory.CreateConnectionAsync();
            await using var channel = await connection.CreateChannelAsync();

            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));

            var properties = new BasicProperties
            {
                MessageId = Guid.NewGuid().ToString(),
                //MessageId = "IDEMPOTENCY-TEST-001",
                Persistent = true
            };

            await channel.BasicPublishAsync(
                exchange: "",
                routingKey: _settings.QueueName,
                mandatory: false,
                basicProperties: properties,
                body: body);
        }
    }
}