using FinCore.AuthService.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FinCore.AuthService.Controllers.Data
{
    public class AuthDbContext:IdentityDbContext<ApplicationUsers>
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options)
            : base(options)
        {
            
        }
    }
}
