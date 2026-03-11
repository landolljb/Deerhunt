using Microsoft.EntityFrameworkCore;

namespace Deerhunt.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Deerhunt.User> Users { get; set; } = null!;
    }
}
