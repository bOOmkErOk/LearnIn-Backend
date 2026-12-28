using LearnIn.Domain.Results;
using MediatR;

namespace LearnIn.Application.Features.Users.UpdateAvatar;

public record UpdateUserAvatarCommand(int UserId, string AvatarUrl) : IRequest<Result<string>>;