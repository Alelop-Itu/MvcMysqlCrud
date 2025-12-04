using Microsoft.EntityFrameworkCore;
using MvcMysqlCrud.Models;

namespace MvcMysqlCrud.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Esto creará la tabla 'Productos' en MySQL
        public DbSet<Producto> Productos { get; set; }
    }
}
