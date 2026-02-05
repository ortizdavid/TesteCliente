using Microsoft.EntityFrameworkCore;

namespace Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
    public DbSet<Cliente> Clientes => Set<Cliente>();
}