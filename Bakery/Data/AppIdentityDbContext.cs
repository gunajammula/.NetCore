using Bakery.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Bakery.Data
{
    public class AppIdentityDbContext:IdentityDbContext<AppUser> 
    {
        public AppIdentityDbContext(DbContextOptions<AppIdentityDbContext> options) : base(options)
        {

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite(@"Data source=BakeryAppUsers.db");
        }
        public DbSet<Bakery.Models.User> User { get; set; } = default!;
    }
}
