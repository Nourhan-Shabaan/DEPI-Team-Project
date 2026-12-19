using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using UserAdministration.DataAccess.Models;
using DataAccess.Models.Repairs;

namespace DataAccess.Contexts
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : IdentityDbContext<ApplicationUser, ApplicationRole, int>(options)
    {
        public DbSet<Brand> Brands { get; set; }
        public DbSet<ProductModel> ProductModels { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductPassport> ProductPassports { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<Warranty> Warranties { get; set; }
        public DbSet<ServiceCenter> ServiceCenters { get; set; }
        public DbSet<Repair> Repairs { get; set; }
        public DbSet<WarrantyClaim> WarrantyClaims { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ApplicationUser>(entity =>
            {
                entity.Property(user => user.FullName).HasMaxLength(120).IsRequired();
                entity.Property(user => user.IsActive).HasDefaultValue(true);
                entity.Property(user => user.ProfileImagePath).HasMaxLength(300);
                entity.HasIndex(user => user.NormalizedEmail).IsUnique();

            });
            modelBuilder.Entity<ApplicationRole>(entity => entity.Property(role => role.Description).HasMaxLength(250));
            modelBuilder.Entity<IdentityUserRole<int>>().ToTable("UserRoles");
            modelBuilder.Entity<ApplicationUser>().ToTable("Users");
            modelBuilder.Entity<ApplicationRole>().ToTable("Roles");

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            modelBuilder.Entity<Repair>()
                .Property(r => r.RepairCost)
                .HasColumnType("decimal(18,2)");
        }
    }
}

   