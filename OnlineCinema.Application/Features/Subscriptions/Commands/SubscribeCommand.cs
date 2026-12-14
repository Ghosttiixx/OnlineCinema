using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OnlineCinema.Application.Interfaces;
using OnlineCinema.Domain.Entities;

namespace OnlineCinema.Application.Features.Subscriptions.Commands;

public record SubscribeCommand(string UserId, int PlanId) : IRequest<DateTime>;

public class SubscribeCommandHandler : IRequestHandler<SubscribeCommand, DateTime>
{
    private readonly IAppDbContext _context;
    private readonly ILogger<SubscribeCommandHandler> _logger;

    public SubscribeCommandHandler(IAppDbContext context, ILogger<SubscribeCommandHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<DateTime> Handle(SubscribeCommand request, CancellationToken cancellationToken)
    {
        var plan = await _context.SubscriptionPlans
            .FirstOrDefaultAsync(p => p.Id == request.PlanId, cancellationToken)
            ?? throw new KeyNotFoundException("Тарифний план не знайдено.");

        if (plan.Price <= 0)
            throw new InvalidOperationException("Неможливо оформити платну підписку на безкоштовний тариф.");

        var now = DateTime.UtcNow;
        var existingSub = await _context.UserSubscriptions
            .FirstOrDefaultAsync(s => s.UserId == request.UserId, cancellationToken);

        if (existingSub == null)
        {
            existingSub = new UserSubscription
            {
                UserId = request.UserId,
                SubscriptionPlanId = plan.Id,
                StartDate = now,
                EndDate = now.AddDays(plan.DurationDays)
            };
            _context.UserSubscriptions.Add(existingSub);
        }
        else
        {
            var baseDate = existingSub.EndDate > now ? existingSub.EndDate : now;
            existingSub.SubscriptionPlanId = plan.Id;
            existingSub.StartDate = now;
            existingSub.EndDate = baseDate.AddDays(plan.DurationDays);
        }

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Підписка {PlanName} активована/продовжена для користувача {UserId}. Діє до {EndDate}",
            plan.Name, request.UserId, existingSub.EndDate);

        return existingSub.EndDate;
    }
}