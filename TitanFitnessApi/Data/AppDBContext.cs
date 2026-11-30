using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace TitanFitnessApi.Data
{
    public class AppDBContext:IdentityDbContext
    {
        protected AppDBContext(DbContextOptions options) : base(options)
        {
        }
    }
}
