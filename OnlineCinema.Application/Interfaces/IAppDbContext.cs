using Microsoft.EntityFrameworkCore;
using OnlineCinema.Domain.Entities;

namespace OnlineCinema.Application.Interfaces;

public interface IAppDbContext
{
    DbSet<SubscriptionPlan> SubscriptionPlans { get; }
    DbSet<UserSubscription> UserSubscriptions { get; }
    DbSet<Movie> Movies { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}