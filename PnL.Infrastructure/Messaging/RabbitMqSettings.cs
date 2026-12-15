
namespace PnL.Infrastructure.Messaging
{
    public class RabbitMqSettings
    {
        public string HostName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string QueueName { get; set; } = string.Empty;
        public string RetryQueueName { get; set; } = string.Empty;
        public string DeadLetterQueueName { get; set; } = string.Empty;
        public int MaxRetryCount { get; set; }
        public int RetryDelayMilliseconds { get; set; }
    }
}
