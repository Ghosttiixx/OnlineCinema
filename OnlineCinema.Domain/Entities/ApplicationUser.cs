using Microsoft.AspNetCore.Identity;

namespace OnlineCinema.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public UserSubscription? ActiveSubscription { get; set; }
}