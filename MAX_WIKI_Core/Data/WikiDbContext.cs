using MAX_WIKI_Core.Models;
using Microsoft.EntityFrameworkCore;

namespace MAX_WIKI_Core.Data;

public class WikiDbContext : DbContext
{
    public WikiDbContext(DbContextOptions<WikiDbContext> options) : base(options)
    {
    }

    public DbSet<Article> Articles => Set<Article>();

    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Article>(entity =>
        {
            entity.ToTable("Articles");
            entity.Property(a => a.Title).HasMaxLength(300).IsRequired();
            entity.Property(a => a.HtmlContent).HasColumnType("longtext").IsRequired();
            entity.Property(a => a.Tags).HasMaxLength(1000);
            entity.Property(a => a.ForAdmin).HasDefaultValue(false);
            entity.Property(a => a.CreatedBy).HasMaxLength(200);
            entity.HasIndex(a => a.UpdatedAt);
            entity.HasIndex(a => a.ForAdmin);
        });

        modelBuilder.Entity<AdminUser>(entity =>
        {
            entity.ToTable("AdminUsers");
            entity.Property(a => a.Login).HasMaxLength(150).IsRequired();
            entity.Property(a => a.PasswordHash).HasMaxLength(500).IsRequired();
            entity.Property(a => a.DisplayName).HasMaxLength(200);
            entity.HasIndex(a => a.Login).IsUnique();
        });
    }
}
