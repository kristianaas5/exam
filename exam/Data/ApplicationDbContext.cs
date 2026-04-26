using exam.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace exam.Data
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Equipment> Equipments { get; set; } = null!;
        public DbSet<RentalRequest> RentalRequests { get; set; } = null!;
        public DbSet<RentalRequestItem> RentalRequestItems { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Store EquipmentCondition as string for readability in the DB
            modelBuilder
                .Entity<Equipment>()
                .Property(e => e.Condition)
                .HasConversion<string>()
                .HasMaxLength(32);

            // RentalRequest: default status and date constraint
            modelBuilder
                .Entity<RentalRequest>(b =>
                {
                    b.Property(r => r.Status)
                     .HasDefaultValue(RentalRequestStatus.Pending);

                    // optional: enforce EndDate >= StartDate at DB level
                    b.HasCheckConstraint("CK_RentalRequests_EndDate_After_StartDate", "[EndDate] >= [StartDate]");

                    // relationship: User (Identity) -> RentalRequests (many)
                    b.HasOne(r => r.User)
                     .WithMany(u => u.RentalRequests)
                     .HasForeignKey(r => r.UserId)
                     .OnDelete(DeleteBehavior.Cascade);
                });

            // RentalRequestItem relationships and uniqueness
            modelBuilder
                .Entity<RentalRequestItem>(b =>
                {
                    b.HasOne(i => i.RentalRequest)
                     .WithMany(r => r.Items)
                     .HasForeignKey(i => i.RentalRequestId)
                     .OnDelete(DeleteBehavior.Cascade);

                    b.HasOne(i => i.Equipment)
                     .WithMany() // Equipment does not currently expose a navigation collection
                     .HasForeignKey(i => i.EquipmentId)
                     .OnDelete(DeleteBehavior.Restrict);

                    // Prevent duplicate equipment rows per request
                    b.HasIndex(i => new { i.RentalRequestId, i.EquipmentId }).IsUnique();
                });

            // Optional: table naming clarity
            modelBuilder.Entity<Equipment>().ToTable("Equipments");
            modelBuilder.Entity<RentalRequest>().ToTable("RentalRequests");
            modelBuilder.Entity<RentalRequestItem>().ToTable("RentalRequestItems");
        }
    }
}
