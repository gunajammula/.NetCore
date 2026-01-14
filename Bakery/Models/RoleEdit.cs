using Microsoft.AspNetCore.Identity;

namespace Bakery.Models
{
    public class RoleEdit
    {

        public IdentityRole Role { get; set; }
        public IEnumerable<AppUser> Members { get; set; }
        public IEnumerable<AppUser> NonMembers { get; set; } = Enumerable.Empty<AppUser>();
    }
}
