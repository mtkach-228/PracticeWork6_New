using Microsoft.EntityFrameworkCore;

namespace PracticeWork6_New
{
    public class AppDbContext : DbContext
    {
        public DbSet<Plant> Plants { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=PlantCatalog_Tkach;Trusted_Connection=True;");
        }
    }
}