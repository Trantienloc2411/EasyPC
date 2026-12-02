using AuthorizationModule.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Shared.Domain.Common;

namespace AuthorizationModule.Domain.Entities;

public class User : IdentityUser<Guid>
{
    // IdentityUser defaults to false; without this, seeded/inserted users are never locked out.
    public User() => LockoutEnabled = true;

    public Gender Gender { get; set; }                                                                                                                                                                          
    public DateTime DateOfBirth { get; set; }                                                                                                                                                                   
    public UserRole Role { get; set; }                                                                                                                                                                          
    public bool IsActive { get; set; } = true;                                                                                                                                                                 
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;                                                                                                                                                  
    public DateTime? UpdatedAt { get; set; }                                                                                                                                                                    
    public bool IsDeleted { get; set; }                                                                                                                                                                         
    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];    

}