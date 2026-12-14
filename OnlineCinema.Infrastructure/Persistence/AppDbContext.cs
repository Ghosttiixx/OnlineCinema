using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OnlineCinema.Application.Interfaces;
using OnlineCinema.Domain.Entities;
using OnlineCinema.Domain.Enums;

namespace OnlineCinema.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext<ApplicationUser>, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<SubscriptionPlan> SubscriptionPlans => Set<SubscriptionPlan>();
    public DbSet<UserSubscription> UserSubscriptions => Set<UserSubscription>();
    public DbSet<Movie> Movies => Set<Movie>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>()
            .HasOne(u => u.ActiveSubscription)
            .WithOne(s => s.User)
            .HasForeignKey<UserSubscription>(s => s.UserId);

        builder.Entity<SubscriptionPlan>().HasData(
            new SubscriptionPlan { Id = 1, Name = "Free", Tier = SubscriptionTier.Free, Price = 0m, DurationDays = 0, Description = "Доступ до безкоштовного контенту" },
            new SubscriptionPlan { Id = 2, Name = "Standard", Tier = SubscriptionTier.Standard, Price = 199m, DurationDays = 30, Description = "Доступ до безкоштовного та стандартного контенту" },
            new SubscriptionPlan { Id = 3, Name = "Premium", Tier = SubscriptionTier.Premium, Price = 349m, DurationDays = 30, Description = "Доступ до всього контенту" }
        );

        builder.Entity<Movie>().HasData(
            new Movie { Id = 1, Title = "Космос: Початок", Description = "Безкоштовний документальний фільм", RequiredTier = SubscriptionTier.Free, VideoUrl = "https://cdn.cinema.ua/free/space.mp4" },
            new Movie { Id = 2, Title = "Інтерстеллар", Description = "Наукова фантастика (Standard)", RequiredTier = SubscriptionTier.Standard, VideoUrl = "https://cdn.cinema.ua/std/interstellar.mp4" },
            new Movie { Id = 3, Title = "Дюна: Частина друга", Description = "Преміум блокбастер (Premium)", RequiredTier = SubscriptionTier.Premium, VideoUrl = "https://cdn.cinema.ua/prm/dune2.mp4" }
        );
    }
}