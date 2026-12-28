using LearnIn.Application.Interfaces.Persistence;
using LearnIn.Domain.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LearnIn.Application.Features.Users.UpdateAvatar;

public class UpdateUserAvatarCommandHandler : IRequestHandler<UpdateUserAvatarCommand, Result<string>>
{
    private readonly IDataContext _context;

    public UpdateUserAvatarCommandHandler(IDataContext context)
    {
        _context = context;
    }

    public async Task<Result<string>> Handle(UpdateUserAvatarCommand request, CancellationToken ct)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == request.UserId, ct);
        if (user == null)
            return Result<string>.Failure(Errors.UserNotFound());

        user.AvatarUrl = request.AvatarUrl;
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success(request.AvatarUrl);
    }
}