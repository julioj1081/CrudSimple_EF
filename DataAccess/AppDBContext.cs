using BlazorApp.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp.DataAccess
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Empleado> Empleados { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //Genera datos fake OPCIONAL
            modelBuilder.GenerateFakeData();
        }
    }
}
