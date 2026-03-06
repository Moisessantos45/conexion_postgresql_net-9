using Microsoft.EntityFrameworkCore;

using Postgresql_E1.Models;

public class AppDbContext : DbContext
{
    public DbSet<Producto> Productos { get; set; } = null!;

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
}
