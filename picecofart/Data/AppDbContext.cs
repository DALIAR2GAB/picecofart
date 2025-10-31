using Microsoft.EntityFrameworkCore;
using picecofart.Models;

namespace picecofart.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<customer> customers { get; set; }
        public DbSet<artpiece> artpieces { get; set; }
        public DbSet<LoyaltyCard> loyaltyCards { get; set; }
        public DbSet<Category> categories { get; set; }
    }
}
    