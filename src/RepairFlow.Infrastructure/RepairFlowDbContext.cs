using Microsoft.EntityFrameworkCore;
using RepairFlow.Domain;

namespace RepairFlow.Infrastructure;

public class RepairFlowDbContext(DbContextOptions<RepairFlowDbContext> options) : DbContext(options)
{
    public DbSet<OrdenReparacion> OrdenesDeReparacion => Set<OrdenReparacion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LineaPresupuesto>()
            .Property(l => l.Tipo)
            .HasConversion<string>();

        modelBuilder.Entity<OrdenReparacion>()
            .Property(o => o.Estado)
            .HasConversion<string>();
    }
}