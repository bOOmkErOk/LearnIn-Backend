namespace LearnIn.Domain.Entities.Subscriptions;

public class ProcessedWebhookEvent : Entity<int>
{
     public string EventId { get; set; } = string.Empty;
    
     public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
}