using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

const string ExchangeName = "console-chat";
const string RabbitMqUri = "amqp://guest:guest@localhost:5672";

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

Console.Write("Enter chat room name: ");
var chatRoom = Console.ReadLine();

if (string.IsNullOrWhiteSpace(chatRoom))
{
    Console.Error.WriteLine("Chat room name cannot be empty.");
    return;
}

var factory = new ConnectionFactory { Uri = new Uri(RabbitMqUri) };

await using var connection = await factory.CreateConnectionAsync(cts.Token);
await using var channel = await connection.CreateChannelAsync(cancellationToken: cts.Token);

var queueName = $"console-chat-{Guid.NewGuid()}";

await channel.ExchangeDeclareAsync(ExchangeName, ExchangeType.Direct, cancellationToken: cts.Token);
await channel.QueueDeclareAsync(queueName, durable: true, exclusive: true, cancellationToken: cts.Token);
await channel.QueueBindAsync(queueName, ExchangeName, chatRoom, cancellationToken: cts.Token);

var consumer = new AsyncEventingBasicConsumer(channel);
consumer.ReceivedAsync += (_, args) =>
{
    Console.WriteLine(Encoding.UTF8.GetString(args.Body.Span));
    return Task.CompletedTask;
};

await channel.BasicConsumeAsync(queueName, autoAck: true, consumer: consumer, cancellationToken: cts.Token);

Console.WriteLine($"Joined '{chatRoom}'. Type a message and press Enter to send. Ctrl+C to quit.");

string? input;
while ((input = Console.ReadLine()) != null && !cts.IsCancellationRequested)
{
    if (string.IsNullOrWhiteSpace(input))
        continue;

    var body = Encoding.UTF8.GetBytes(input);
    await channel.BasicPublishAsync(ExchangeName, chatRoom, false, new BasicProperties(), body, cts.Token);
}
