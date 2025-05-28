using Microsoft.AspNetCore.Identity;

namespace NedSwiss.Core.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; } // Add this property
        public virtual Employee Employee { get; set; }
    }
}
