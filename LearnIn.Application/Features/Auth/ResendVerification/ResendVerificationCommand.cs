using LearnIn.Domain.Results;
using MediatR;

namespace LearnIn.Application.Features.Auth.ResendVerification;

public record ResendVerificationCommand(string Email) : IRequest<Result<bool>>;