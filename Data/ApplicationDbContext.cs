using Microsoft.EntityFrameworkCore;
using ConstructionWebsite.Models;

namespace ConstructionWebsite.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Gallery> Gallery { get; set; }
        public DbSet<Contact> Contacts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurações adicionais do modelo podem ser adicionadas aqui
            modelBuilder.Entity<Gallery>()
                .HasOne(g => g.Service)
                .WithMany()
                .HasForeignKey(g => g.ServiceID);
        }
    }
}
