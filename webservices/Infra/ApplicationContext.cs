using Microsoft.EntityFrameworkCore;
using webservices.Models;

namespace webservices.Infra
{
    public class ApplicationContext: DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
    }
}
