using System.Threading;
using System.Threading.Tasks;
using HolidAI.Services.Notifications.Application.Messaging;

namespace HolidAI.Services.Notifications.Application.Interfaces;

public interface INotificationDispatchPublisher
{
    Task PublishAsync(NotificationDispatchEnvelope envelope, CancellationToken cancellationToken = default);
}
