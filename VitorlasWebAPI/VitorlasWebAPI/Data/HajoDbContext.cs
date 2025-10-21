using Microsoft.EntityFrameworkCore;
using VitorlasWebAPI.Models;

namespace VitorlasWebAPI.Data
{
    public class HajoDbContext : DbContext
    {
        public HajoDbContext(DbContextOptions<HajoDbContext> options) : base(options)
        {

        }
        public DbSet<Hajo> Hajok { get; set; }
        public DbSet<Tura> Turak { get; set; }
    }
}
