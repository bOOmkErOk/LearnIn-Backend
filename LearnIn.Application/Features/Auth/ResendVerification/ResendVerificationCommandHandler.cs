using LearnIn.Application.Interfaces.Persistence;
using LearnIn.Application.Interfaces.SMTP;
using LearnIn.Domain.Entities.Auth;
using LearnIn.Domain.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LearnIn.Application.Features.Auth.ResendVerification;

public sealed class ResendVerificationCommandHandler : IRequestHandler<ResendVerificationCommand, Result<bool>>
{
    private readonly IDataContext _context;
    private readonly IEmailService _emailService;

    public ResendVerificationCommandHandler(IDataContext context, IEmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    public async Task<Result<bool>> Handle(ResendVerificationCommand command, CancellationToken ct)
    {
        var user = await _context.Users
            .Include(u => u.EmailVerification)
            .FirstOrDefaultAsync(u => u.Email == command.Email, ct);

        if (user == null)
            return Result<bool>.Failure(Errors.UserNotFound());

        if (user.IsEmailVerified)
            return Result<bool>.Success(true);

        var newVerification = EmailVerification.Create();
        if (user.EmailVerification != null)
        {
            user.EmailVerification.Code = newVerification.Code;
            user.EmailVerification.ExpiresAt = DateTime.UtcNow.AddMinutes(15);
            user.EmailVerification.IsVerified = false;
        }
        else
        {
            newVerification.SetUserId(user.Id);
            user.EmailVerification = newVerification;
        }

        await _context.SaveChangesAsync(ct);

        await _emailService.SendEmailAsync(
            "Verify your email",
            $"Your code is: {user.EmailVerification.Code}",
            user.Email
        );

        return Result<bool>.Success(true);
    }
}