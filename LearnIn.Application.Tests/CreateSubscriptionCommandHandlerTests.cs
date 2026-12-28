using LearnIn.Application.Features.Subscriptions.CreateSubscription;
using LearnIn.Domain.Entities.Subscriptions;
using LearnIn.Domain.Entities.Users;
using LearnIn.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LearnIn.Application.Tests;

public class CreateSubscriptionCommandHandlerTests
{
    [Fact]
    public async Task Handle_ValidPayment_CreatesSubscriptionAndCreditsTeacher85Percent()
    {
        // 1. ARRANGE: Create an empty in-memory DataContext and seed 1 teacher
        var options = new DbContextOptionsBuilder<DataContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        await using var context = new DataContext(options);

        var teacher = new User { Id = 1, Email = "teacher@test.com", FirstName = "Sandro", Balance = 0m };
        context.Users.Add(teacher);
        await context.SaveChangesAsync();

        var handler = new CreateSubscriptionCommandHandler(context);
        var command = new CreateSubscriptionCommand(
            UserId: 4,  
            TeacherId: 1,
            DurationMonths: 1,
            PricePaid: 20.00m,
            StripeEventId: "evt_test_123"
        );

        // 2. ACT: Run your real MediatR handler
        var result = await handler.Handle(command, CancellationToken.None);

        // 3. ASSERT: Verify success, 85% teacher payout ($17.00), and 1 subscription saved
        Assert.True(result.IsSuccess);
        Assert.Equal(17.00m, teacher.Balance);
        Assert.Equal(1, await context.Subscriptions.CountAsync());
    }


    [Fact]
    public async Task Handle_DuplicateStripeEvent_ReturnsSuccessWithoutDoubleCreditingTeacher()
    {
        var options = new DbContextOptionsBuilder<DataContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        await using var context = new DataContext(options);

        var teacher = new User { Id = 2, Email = "teacher2@test.com", FirstName = "Gela", Balance = 0m };
        context.Users.Add(teacher);
        
        var processedWebhookEvent = new ProcessedWebhookEvent {EventId = "evt_duplicate_999"};
        
        context.ProcessedWebhookEvents.Add(processedWebhookEvent);
        
        await context.SaveChangesAsync();
        
        var handler = new CreateSubscriptionCommandHandler(context);
        var command = new CreateSubscriptionCommand(
            UserId: 3,
            TeacherId: 2,
            DurationMonths: 1,
            PricePaid: 20.00m,
            StripeEventId: "evt_duplicate_999");
         
        var result = await handler.Handle(command, CancellationToken.None);
        
        Assert.True(result.IsSuccess);
        Assert.Equal(0, teacher.Balance);
        Assert.Equal(0, await context.Subscriptions.CountAsync());
        
    }

    [Fact]
    public async Task Handle_TeacherNotFound_ReturnsFailureAndSavesNothing()
    {
        var options = new DbContextOptionsBuilder<DataContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        await using var context = new DataContext(options);
        
        var handler = new CreateSubscriptionCommandHandler(context);
        var command = new CreateSubscriptionCommand(
            UserId: 2,
            TeacherId: 999,
            DurationMonths: 1,
            PricePaid: 20.00m,
            StripeEventId: "evt_duplicate_9999");
        
        var result = await handler.Handle(command, CancellationToken.None);
        
        Assert.False(result.IsSuccess);
        Assert.Equal(0, await context.Subscriptions.CountAsync());


    }
    
    
}
