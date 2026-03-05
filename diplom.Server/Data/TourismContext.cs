using diplom.Server.Models;
using diplomServer.Models;
using Microsoft.EntityFrameworkCore;
namespace diplom.Server.Data
{
    public class TourismContext : DbContext
    {
      
        public DbSet<Point> Points { get; set; } = null; 
        public DbSet<Edge> Edges { get; set; } = null; 
        public DbSet<Trail_point> Trail_points { get; set; } = null;
        public DbSet<Trail> Trails { get; set; } = null;
        public DbSet<User> Users { get; set; } = null;   
        public DbSet<Weight> Weights { get; set; } = null;
        public TourismContext(DbContextOptions<TourismContext> options) : base(options) { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {  
            modelBuilder.Entity<Point>()
                .HasMany(p => p.EdgesTo)
                .WithOne(e => e.ToPoint)
                .HasForeignKey(e => e.ToPointId)
                .OnDelete(DeleteBehavior.Restrict);
            
            modelBuilder.Entity<Point>()
                .HasMany(p => p.EdgesFrom)
                .WithOne(e => e.FromPoint)
                .HasForeignKey(e => e.FromPointId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
            .HasMany(u => u.Trails)
            .WithOne(r => r.User)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Trail>()
            .HasOne(r => r.User)
             .WithMany(u => u.Trails)
            .HasForeignKey(r => r.UserId)
             .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Trail_point>()
             .HasOne(tp => tp.Point)
             .WithMany(p => p.TrailPoints)
             .HasForeignKey(tp => tp.PointId);

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(@"Host=localhost;Port=5432;Database=postgres;Username=postgres;Password=12345")
              .LogTo(Console.WriteLine, LogLevel.Information);
        }
    }
}



