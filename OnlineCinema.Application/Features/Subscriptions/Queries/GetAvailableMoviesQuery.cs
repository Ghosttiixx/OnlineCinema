using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineCinema.Application.DTOs;
using OnlineCinema.Application.Interfaces;
using OnlineCinema.Domain.Enums;

namespace OnlineCinema.Application.Features.Movies.Queries;

public record GetAvailableMoviesQuery(string? UserId) : IRequest<List<MovieShortDto>>;

public class GetAvailableMoviesQueryHandler : IRequestHandler<GetAvailableMoviesQuery, List<MovieShortDto>>
{
    private readonly IAppDbContext _context;

    public GetAvailableMoviesQueryHandler(IAppDbContext context) => _context = context;

    public async Task<List<MovieShortDto>> Handle(GetAvailableMoviesQuery request, CancellationToken cancellationToken)
    {
        var currentTier = SubscriptionTier.Free;

        if (!string.IsNullOrEmpty(request.UserId))
        {
            var sub = await _context.UserSubscriptions
                .Include(s => s.SubscriptionPlan)
                .FirstOrDefaultAsync(s => s.UserId == request.UserId, cancellationToken);

            if (sub != null && sub.EndDate > DateTime.UtcNow)
                currentTier = sub.SubscriptionPlan.Tier;
        }

        var movies = await _context.Movies.AsNoTracking().ToListAsync(cancellationToken);

        return movies.Select(m => new MovieShortDto(
            m.Id,
            m.Title,
            m.Description,
            m.RequiredTier.ToString(),
            m.RequiredTier <= currentTier
        )).ToList();
    }
}