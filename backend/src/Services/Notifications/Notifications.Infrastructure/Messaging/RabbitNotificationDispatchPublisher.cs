using System.Text;
using System.Text.Json;
using HolidAI.Services.Notifications.Application.Interfaces;
using HolidAI.Services.Notifications.Application.Messaging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace HolidAI.Services.Notifications.Infrastructure.Messaging;

public sealed class RabbitNotificationDispatchPublisher : INotificationDispatchPublisher, IDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    private readonly IConnection _connection;
    private readonly RabbitMqOptions _options;

    public RabbitNotificationDispatchPublisher(IOptions<RabbitMqOptions> options)
    {
        _options = options.Value;
        var factory = new ConnectionFactory
        {
            HostName = _options.HostName,
            Port = _options.Port,
            UserName = _options.UserName,
            Password = _options.Password,
            VirtualHost = _options.VirtualHost,
        };
        _connection = factory.CreateConnection("holidai-notifications-api");
    }

    public Task PublishAsync(NotificationDispatchEnvelope envelope, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        using var channel = _connection.CreateModel();
        channel.QueueDeclare(
            queue: _options.DispatchQueueName,
            durable: true,
            exclusive: false,
            autoDelete: false);

        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(envelope, JsonOptions));
        var props = channel.CreateBasicProperties();
        props.Persistent = true;
        props.ContentType = "application/json";

        channel.BasicPublish(
            exchange: string.Empty,
            routingKey: _options.DispatchQueueName,
            mandatory: false,
            basicProperties: props,
            body: body);

        return Task.CompletedTask;
    }

    public void Dispose() => _connection.Dispose();
}
