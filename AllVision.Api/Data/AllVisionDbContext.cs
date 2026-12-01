using Microsoft.EntityFrameworkCore;
using AllVision.Api.Models;

namespace AllVision.Api.Data;

public class AllVisionDbContext : DbContext
{
    public AllVisionDbContext(DbContextOptions<AllVisionDbContext> options) : base(options)
    {
    }

    public DbSet<SystemUser> SystemUsers { get; set; }
    public DbSet<SystemRoles> SystemRoles { get; set; }
    public DbSet<SystemUserRoles> SystemUserRoles { get; set; }
    public DbSet<SystemObject> SystemObjects { get; set; }
    public DbSet<SystemPermission> SystemPermissions { get; set; }
    public DbSet<SystemUserMenu> SystemUserMenus { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // SystemUser configuration
        modelBuilder.Entity<SystemUser>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.UserId).IsRequired().HasMaxLength(20);
            entity.Property(e => e.UserName).HasMaxLength(100);
            entity.Property(e => e.UserPassword).IsRequired();
            entity.Property(e => e.EMailAddress).HasMaxLength(255);
            entity.HasMany(e => e.UserRoles).WithOne(ur => ur.User).HasForeignKey(ur => ur.UserId).HasPrincipalKey(e => e.UserId);
        });

        // SystemRoles configuration
        modelBuilder.Entity<SystemRoles>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.RoleId).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Descriptions).HasMaxLength(255);
            entity.HasMany(e => e.UserRoles).WithOne(ur => ur.Role).HasForeignKey(ur => ur.RoleId).HasPrincipalKey(e => e.RoleId);
            entity.HasMany(e => e.Permissions).WithOne(p => p.Role).HasForeignKey(p => p.RoleId).HasPrincipalKey(e => e.RoleId);
            entity.HasMany(e => e.MenuItems).WithOne(m => m.Role).HasForeignKey(m => m.RoleId).HasPrincipalKey(e => e.RoleId);
        });

        // SystemUserRoles configuration
        modelBuilder.Entity<SystemUserRoles>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.UserId).IsRequired().HasMaxLength(20);
            entity.Property(e => e.RoleId).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => new { e.UserId, e.RoleId }).IsUnique();
        });

        // SystemObject configuration
        modelBuilder.Entity<SystemObject>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ObjectId).IsRequired().HasMaxLength(100);
            entity.Property(e => e.ObjectType).HasMaxLength(50);
            entity.Property(e => e.ObjectDesc).HasMaxLength(255);
            entity.Property(e => e.ObjectIcon).HasMaxLength(50);
            entity.Property(e => e.ObjectSystemName).HasMaxLength(255);
            entity.Property(e => e.UrlObjectName).HasMaxLength(255);
            entity.HasMany(e => e.Permissions).WithOne(p => p.Object).HasForeignKey(p => p.ObjectId).HasPrincipalKey(e => e.ObjectId);
        });

        // SystemPermission configuration
        modelBuilder.Entity<SystemPermission>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.RoleId).IsRequired().HasMaxLength(50);
            entity.Property(e => e.ObjectId).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => new { e.RoleId, e.ObjectId }).IsUnique();
        });

        // SystemUserMenu configuration
        modelBuilder.Entity<SystemUserMenu>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.RoleId).IsRequired().HasMaxLength(50);
            entity.Property(e => e.ParentId).HasMaxLength(100);
            entity.Property(e => e.ChildId).HasMaxLength(100);
        });
    }
}
