using Isopoh.Cryptography.Argon2;
using Microsoft.EntityFrameworkCore;

namespace Radical.Models;

public class AppDBContext : DbContext
{
    public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        _ = modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                UserName = "admin",
                HashedPassword = Argon2.Hash("password"),
                Role = "Admin",
                IsVerified = true
            }
        );
    }

    public DbSet<Playlist> Playlists { get; set; }
    public DbSet<Song> Songs { get; set; }
    public DbSet<User> Users { get; set; }
}