using Microsoft.EntityFrameworkCore;
using PlantasPeru.Models;   // 👈 muy importante

namespace PlantasPeru.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Planta> Plantas { get; set; }
    }
}
