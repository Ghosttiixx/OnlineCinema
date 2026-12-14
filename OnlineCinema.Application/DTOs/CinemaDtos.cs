namespace OnlineCinema.Application.DTOs;

public record SubscriptionPlanDto(int Id, string Name, string Tier, decimal Price, int DurationDays, string Description);
public record UserSubscriptionDto(string PlanName, string Tier, DateTime? StartDate, DateTime? EndDate, bool IsActive);
public record SubscribeRequestDto(int PlanId);
public record MovieShortDto(int Id, string Title, string Description, string RequiredTier, bool IsAvailableForUser);
public record MovieWatchDto(int Id, string Title, string VideoUrl);