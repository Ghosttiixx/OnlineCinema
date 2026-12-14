using AutoMapper;
using OnlineCinema.Application.DTOs;
using OnlineCinema.Domain.Entities;

namespace OnlineCinema.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<SubscriptionPlan, SubscriptionPlanDto>()
            .ForMember(d => d.Tier, opt => opt.MapFrom(s => s.Tier.ToString()));

        CreateMap<UserSubscription, UserSubscriptionDto>()
            .ForMember(d => d.PlanName, opt => opt.MapFrom(s => s.SubscriptionPlan.Name))
            .ForMember(d => d.Tier, opt => opt.MapFrom(s => s.SubscriptionPlan.Tier.ToString()));
    }
}