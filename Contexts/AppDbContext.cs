using Microsoft.EntityFrameworkCore;
using SixteenClothingMAP201.Models;

namespace SixteenClothingMAP201.Contexts
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        {
            
        }
        public DbSet<Product> Products { get; set; }

    }
}
