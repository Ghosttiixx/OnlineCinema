using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineCinema.Application.DTOs;
using OnlineCinema.Application.Features.Movies.Queries;
using OnlineCinema.Application.Interfaces;
using OnlineCinema.Domain.Enums;

namespace OnlineCinema.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MoviesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IAppDbContext _context;

    public MoviesController(IMediator mediator, IAppDbContext context)
    {
        _mediator = mediator;
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<MovieShortDto>>> GetMovies(CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var movies = await _mediator.Send(new GetAvailableMoviesQuery(userId), ct);
        return Ok(movies);
    }

    [Authorize]
    [HttpGet("{id:int}/watch")]
    public async Task<ActionResult<MovieWatchDto>> WatchMovie(int id, CancellationToken ct)
    {
        var movie = await _context.Movies.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id, ct)
            ?? throw new KeyNotFoundException("Фільм не знайдено.");

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var sub = await _context.UserSubscriptions
            .Include(s => s.SubscriptionPlan)
            .FirstOrDefaultAsync(s => s.UserId == userId, ct);

        var userTier = (sub != null && sub.IsActive) ? sub.SubscriptionPlan.Tier : SubscriptionTier.Free;

        if (movie.RequiredTier > userTier)
            throw new UnauthorizedAccessException($"Потрібна підписка рівня {movie.RequiredTier} або вище.");

        return Ok(new MovieWatchDto(movie.Id, movie.Title, movie.VideoUrl));
    }
}