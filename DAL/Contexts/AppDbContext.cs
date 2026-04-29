using EF_Core.Models;
using EF_Core.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EF_Core.DAL.Contexts
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Slider> Sliders { get; set; }
    }
}