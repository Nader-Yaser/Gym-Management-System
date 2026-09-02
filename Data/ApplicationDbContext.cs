using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using GymManagement.Entities;

namespace GymManagement.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Member> Members { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<MembershipPlan> MembershipPlans { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Member configuration
            modelBuilder.Entity<Member>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.PhoneNumber).HasMaxLength(20);
                entity.Property(e => e.Gender).HasMaxLength(10);
                entity.Property(e => e.EmergencyContact).HasMaxLength(100);

                // Identity linking — optional 1-to-1
                entity.Property(e => e.ApplicationUserId).HasMaxLength(450);
                entity.HasIndex(e => e.ApplicationUserId).IsUnique().HasFilter("[ApplicationUserId] IS NOT NULL");
                entity.HasOne(e => e.ApplicationUser)
                    .WithOne(u => u.Member)
                    .HasForeignKey<Member>(e => e.ApplicationUserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Trainer configuration
            modelBuilder.Entity<Trainer>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FullName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Specialization).HasMaxLength(100);
                entity.Property(e => e.Phone).HasMaxLength(20);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.Salary).HasPrecision(18, 2);

                // Identity linking — optional 1-to-1
                entity.Property(e => e.ApplicationUserId).HasMaxLength(450);
                entity.HasIndex(e => e.ApplicationUserId).IsUnique().HasFilter("[ApplicationUserId] IS NOT NULL");
                entity.HasOne(e => e.ApplicationUser)
                    .WithOne(u => u.Trainer)
                    .HasForeignKey<Trainer>(e => e.ApplicationUserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // MembershipPlan configuration
            modelBuilder.Entity<MembershipPlan>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Price).HasPrecision(18, 2);
                entity.Property(e => e.Description).HasMaxLength(500);
            });

            // Subscription configuration
            modelBuilder.Entity<Subscription>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.PricePaid).HasPrecision(18, 2);
                entity.Property(e => e.PaymentMethod).HasMaxLength(50);
                entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(20);

                entity.HasOne(s => s.Member)
                    .WithMany(m => m.Subscriptions)
                    .HasForeignKey(s => s.MemberId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.MembershipPlan)
                    .WithMany(p => p.Subscriptions)
                    .HasForeignKey(s => s.MembershipPlanId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.Trainer)
                    .WithMany(t => t.Subscriptions)
                    .HasForeignKey(s => s.TrainerId)
                    .OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}
