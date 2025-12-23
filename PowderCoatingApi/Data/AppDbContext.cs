using Microsoft.EntityFrameworkCore;
using PowderCoatingApi.Models;

namespace PowderCoatingApi.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Job> Jobs { get; set; }
        public DbSet<Quote> Quotes { get; set; }

    }
}
