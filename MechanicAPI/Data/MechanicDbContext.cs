using MechanicAPI.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace MechanicAPI.Data;

public class MechanicDbContext(DbContextOptions<MechanicDbContext> options) : DbContext(options)
{
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Work> Works => Set<Work>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Work>()
            .HasOne(w => w.Client)
            .WithMany(c => c.Works)
            .HasForeignKey(w => w.ClientId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}