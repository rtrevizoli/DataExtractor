using Microsoft.EntityFrameworkCore;
using DataExtractor.Models;

namespace DataExtractor.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

    }
}
