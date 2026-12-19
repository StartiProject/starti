using StartTI.Application.Abstractions;
using StartTI.Application.Auth;
using StartTI.Application.Messaging;
using StartTI.Domain.Common;

namespace StartTI.Application.Users;

public sealed record GetCurrentUser(Guid UserId) : IRequest<Result<AuthenticatedUser>>;

internal sealed class GetCurrentUserHandler(IUserRepository users) : IRequestHandler<GetCurrentUser, Result<AuthenticatedUser>>
{
    public async Task<Result<AuthenticatedUser>> Handle(GetCurrentUser request, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(request.UserId, cancellationToken).ConfigureAwait(false);
        return user is null
            ? AuthErrors.InvalidSession
            : new AuthenticatedUser(user.Id, user.Name, user.Email.Value);
    }
}
