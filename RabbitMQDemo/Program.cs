using RabbitMQ.Client;
using System.Text;

var factory = new ConnectionFactory()
{
    HostName = "localhost"
};

var connection = await factory.CreateConnectionAsync();
var channel = await connection.CreateChannelAsync();

// tạo queue
await channel.QueueDeclareAsync(
    queue: "hello",
    durable: false,
    exclusive: false,
    autoDelete: false,
    arguments: null);

// message gửi đi
string message = "Hello RabbitMQ!";
var body = Encoding.UTF8.GetBytes(message);

// gửi message
await channel.BasicPublishAsync(
    exchange: "",
    routingKey: "hello",
    body: body);

Console.WriteLine("Message sent: " + message);

Console.ReadLine();