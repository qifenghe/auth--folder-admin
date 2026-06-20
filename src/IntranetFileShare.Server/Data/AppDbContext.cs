using IntranetFileShare.Server.Entities;
using Microsoft.EntityFrameworkCore;

namespace IntranetFileShare.Server.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<UserAccount> Users => Set<UserAccount>();
    public DbSet<Group> Groups => Set<Group>();
    public DbSet<UserGroup> UserGroups => Set<UserGroup>();
    public DbSet<Agent> Agents => Set<Agent>();
    public DbSet<Share> Shares => Set<Share>();
    public DbSet<AclEntry> AclEntries => Set<AclEntry>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserAccount>(e =>
        {
            e.HasIndex(x => x.Username).IsUnique();
        });

        modelBuilder.Entity<UserGroup>(e =>
        {
            e.HasKey(x => new { x.UserId, x.GroupId });
            e.HasOne(x => x.User).WithMany(x => x.UserGroups).HasForeignKey(x => x.UserId);
            e.HasOne(x => x.Group).WithMany(x => x.UserGroups).HasForeignKey(x => x.GroupId);
        });

        modelBuilder.Entity<Group>(e =>
        {
            e.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<Agent>(e =>
        {
            e.HasIndex(x => x.MachineName).IsUnique();
        });

        modelBuilder.Entity<Share>(e =>
        {
            e.HasIndex(x => new { x.AgentId, x.LogicalName }).IsUnique();
            e.HasOne(x => x.Agent).WithMany(x => x.Shares).HasForeignKey(x => x.AgentId);
            e.HasOne(x => x.Owner).WithMany(x => x.OwnedShares).HasForeignKey(x => x.OwnerUserId);
        });

        modelBuilder.Entity<AclEntry>(e =>
        {
            e.HasOne(x => x.Share).WithMany(x => x.AclEntries).HasForeignKey(x => x.ShareId);
        });
    }
}
