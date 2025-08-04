namespace RabbitMQ.POC.Rabbit.Model
{
    public class Message<T> where T : class
    {
        public Message(T data, string messageId)
        {
            Data = data;
            MessageId = messageId;
            TimestampUtc = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
        }

        public T Data { get; set; }
        public string MessageId { get; set; }
        public string TimestampUtc { get; init; }
    }
}
