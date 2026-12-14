using System.Security.Claims;
using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineCinema.Application.DTOs;
using OnlineCinema.Application.Features.Subscriptions.Commands;
using OnlineCinema.Application.Interfaces;

namespace OnlineCinema.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubscriptionsController : ControllerBase
{
    private readonly IAppDbContext _context;
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;
    private readonly IValidator<SubscribeRequestDto> _validator;

    public SubscriptionsController(IAppDbContext context, IMediator mediator, IMapper mapper, IValidator<SubscribeRequestDto> validator)
    {
        _context = context;
        _mediator = mediator;
        _mapper = mapper;
        _validator = validator;
    }

    [HttpGet("plans")]
    public async Task<ActionResult<List<SubscriptionPlanDto>>> GetPlans(CancellationToken ct)
    {
        var plans = await _context.SubscriptionPlans.AsNoTracking().ToListAsync(ct);
        return Ok(_mapper.Map<List<SubscriptionPlanDto>>(plans));
    }

    [Authorize]
    [HttpGet("my")]
    public async Task<ActionResult<UserSubscriptionDto>> GetMySubscription(CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var sub = await _context.UserSubscriptions
            .Include(s => s.SubscriptionPlan)
            .FirstOrDefaultAsync(s => s.UserId == userId, ct);

        if (sub == null || !sub.IsActive)
            return Ok(new UserSubscriptionDto("Free", "Free", null, null, false));

        return Ok(_mapper.Map<UserSubscriptionDto>(sub));
    }

    [Authorize]
    [HttpPost("subscribe")]
    public async Task<IActionResult> Subscribe([FromBody] SubscribeRequestDto dto, CancellationToken ct)
    {
        var validation = await _validator.ValidateAsync(dto, ct);
        if (!validation.IsValid) return BadRequest(validation.Errors);

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var endDate = await _mediator.Send(new SubscribeCommand(userId, dto.PlanId), ct);

        return Ok(new { message = "Підписку оформлено/продовжено", validUntil = endDate });
    }
}