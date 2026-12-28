using LearnIn.Application.Features.Subscriptions.CreateSubscription;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace LearnIn.Api.Projection.Controllers.Subscriptions;

[Authorize]
[ApiController]
[Route("api/[controller]")]

[Authorize]
public class SubscriptionsController : BaseController
{
    private readonly IMediator _mediator;

    public SubscriptionsController(IMediator mediator) => _mediator = mediator;
    
}