using Microsoft.EntityFrameworkCore;
using Simuloation.Models;

namespace Simuloation.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }


    }


}
