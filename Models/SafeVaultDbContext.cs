using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace SafeVault.Models
{
    public class SafeVaultDbContext : IdentityDbContext<ApplicationUser>
    {
        public SafeVaultDbContext(DbContextOptions<SafeVaultDbContext> options)
            : base(options) { }


    }
}