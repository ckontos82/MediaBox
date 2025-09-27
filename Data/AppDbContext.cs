using MediaBox.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MediaBox.Data;

public class AppDbContext : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Bookmark> Bookmarks => Set<Bookmark>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<AppUser>(e =>
        {
            e.Property(u => u.DisplayName)
                .IsRequired()
                .HasMaxLength(128);
        });

        b.Entity<RefreshToken>(t =>
        {
            t.HasIndex(x => x.Token).IsUnique();
            t.HasOne(x => x.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(u => u.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<Bookmark>(b =>
        {
            b.Property(x => x.Url).IsRequired();
            b.Property(x => x.Title).HasMaxLength(256);
            b.Property(x => x.Type).HasMaxLength(50);
            b.HasOne(x => x.Owner)
                .WithMany(u => u.Bookmarks)
                .HasForeignKey(x => x.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
