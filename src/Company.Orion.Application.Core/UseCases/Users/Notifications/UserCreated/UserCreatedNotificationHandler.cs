using Company.Orion.Domain.Core.Authentication;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Company.Orion.Application.Core.UseCases.Users.Notifications.UserCreated
{
    public class UserCreatedNotificationHandler(
        ILogger<UserCreatedNotificationHandler> logger,
        ICurrentUser currentUser)
        : INotificationHandler<UserCreatedNotification>
    {
        public async Task Handle(UserCreatedNotification notification, CancellationToken cancellationToken)
        {
            //Only the id: the entity carries the password hash, which must never reach the logs.
            logger.LogInformation("A notification {NotificationType} has been received. User: {UserId}. Action performed by: {CurrentUserName}",
                nameof(UserCreatedNotification),
                notification.Entity.PublicId,
                currentUser.ToString());

            await Task.CompletedTask;
        }
    }
}
