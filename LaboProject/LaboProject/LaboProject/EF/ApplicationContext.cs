using Microsoft.EntityFrameworkCore;
using LaboProject.Models;

namespace LaboProject.EF
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options)
            : base(options)
        {
        }

        public DbSet<Laboratoire> Laboratoires { get; set; }
        public DbSet<Equipe> Equipes { get; set; }
    }
}
