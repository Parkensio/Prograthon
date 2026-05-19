using Microsoft.EntityFrameworkCore;
using Prograthon_g5.Models;

namespace Prograthon_g5.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Laboratory> Laboratories { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Reservation> Reservations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Laboratory>(b =>
            {
                b.ToTable("laboratorios_G5");
                b.HasKey(x => x.Id);
            });

            modelBuilder.Entity<User>(b =>
            {
                b.ToTable("usuarios_G5");
                b.HasKey(x => x.Id);
            });

            modelBuilder.Entity<Reservation>(b =>
            {
                b.ToTable("reservas_G5");
                b.HasKey(x => x.Id);
                b.Property(x => x.Estado).HasDefaultValue("activa");
            });
        }
    }
}
