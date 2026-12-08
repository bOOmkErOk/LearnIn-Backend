using System.Security.Claims;
using LearnIn.Application.Features.Subscriptions.CreateSubscription;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stripe;
using Stripe.Checkout;

namespace LearnIn.Api.Projection.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IConfiguration _configuration;

    public PaymentsController(IMediator mediator, IConfiguration configuration)
    {
        _mediator = mediator;
        _configuration = configuration;
        StripeConfiguration.ApiKey = _configuration["Stripe:SecretKey"];
    }

    public record CreateCheckoutSessionRequest(int TeacherId, int DurationMonths = 1);

    [Authorize]
    [HttpPost("create-checkout-session")]
    public async Task<IActionResult> CreateCheckoutSession([FromBody] CreateCheckoutSessionRequest request)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (!int.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var pricePerMonth = 19.99m;
        var totalAmount = pricePerMonth * request.DurationMonths;
        var frontendUrl = "http://localhost:4200";

        var options = new SessionCreateOptions
        {
            Mode = "payment",
            SuccessUrl = $"{frontendUrl}/teachers/{request.TeacherId}?payment=success",
            CancelUrl = $"{frontendUrl}/teachers/{request.TeacherId}?payment=cancelled",
            LineItems = new List<SessionLineItemOptions>
            {
                new()
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = "usd",
                        UnitAmount = (long)(totalAmount * 100),
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = $"Creator Subscription ({request.DurationMonths} Month)",
                            Description = $"Full access to all courses by Creator #{request.TeacherId}"
                        }
                    },
                    Quantity = 1
                }
            },
            Metadata = new Dictionary<string, string>
            {
                { "userId", userId.ToString() },
                { "teacherId", request.TeacherId.ToString() },
                { "durationMonths", request.DurationMonths.ToString() },
                { "pricePaid", totalAmount.ToString(System.Globalization.CultureInfo.InvariantCulture) }
            }
        };

        var service = new SessionService();
        var session = await service.CreateAsync(options);

        return Ok(new { url = session.Url });
    }

    [AllowAnonymous]
    [HttpPost("webhook")]
    public async Task<IActionResult> StripeWebhook()
    {
        var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
        var webhookSecret = _configuration["Stripe:WebhookSecret"];

        try
        {
            var stripeEvent = EventUtility.ConstructEvent(
                json,
                Request.Headers["Stripe-Signature"],
                webhookSecret,
                throwOnApiVersionMismatch: false
            );

            if (stripeEvent.Type == EventTypes.CheckoutSessionCompleted)
            {
                var session = stripeEvent.Data.Object as Session;
                if (session?.Metadata != null &&
                    int.TryParse(session.Metadata["userId"], out var userId) &&
                    int.TryParse(session.Metadata["teacherId"], out var teacherId) &&
                    int.TryParse(session.Metadata["durationMonths"], out var durationMonths) &&
                    decimal.TryParse(session.Metadata["pricePaid"], System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var pricePaid))
                {
                    var command = new CreateSubscriptionCommand(userId, teacherId, durationMonths, pricePaid);
                    var result = await _mediator.Send(command);
                    if (!result.IsSuccess)
                    {
                        Console.WriteLine($"WEBHOOK COMMAND ERROR: {result.Error.Message}");
                        return BadRequest(result.Error);
                    }
                    if (!result.IsSuccess)
                        return BadRequest(result.Error);
                }
            }

            return Ok();
        }
        catch (StripeException ex)
        {
            Console.WriteLine($"STRIPE SIGNATURE ERROR: {ex.Message}");
            return BadRequest(new { error = ex.Message });
        }
    }
}