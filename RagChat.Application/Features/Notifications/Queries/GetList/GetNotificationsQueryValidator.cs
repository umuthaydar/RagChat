using FluentValidation;

namespace RagChat.Application.Features.Notifications.Queries.GetList;

public class GetNotificationsQueryValidator : AbstractValidator<GetNotificationsQuery>
{
    public GetNotificationsQueryValidator()
    {
    }
}