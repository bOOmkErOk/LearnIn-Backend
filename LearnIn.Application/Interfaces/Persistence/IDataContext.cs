using LearnIn.Domain.Entities.Auth;
using LearnIn.Domain.Entities.Courses;
using LearnIn.Domain.Entities.Subscriptions;
using LearnIn.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;

namespace LearnIn.Application.Interfaces.Persistence;

public interface IDataContext
{
    DbSet<User> Users { get; }
    
    DbSet<Course> Courses { get; }
    
    DbSet<Subscription> Subscriptions { get; }
    
    DbSet<Lesson> Lessons { get; }
    
    DbSet<EmailVerification>  EmailVerifications { get; }
    
    DbSet<ProcessedWebhookEvent> ProcessedWebhookEvents { get; }
    
    Task<int> SaveChangesAsync(CancellationToken ct);
}