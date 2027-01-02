using Microsoft.EntityFrameworkCore;
using RepairFlow.Domain;

namespace RepairFlow.Infrastructure;

public class RepairFlowDbContext(DbContextOptions<RepairFlowDbContext> options) : DbContext(options)
{
    public DbSet<OrdenReparacion> OrdenesDeReparacion => Set<OrdenReparacion>();
}