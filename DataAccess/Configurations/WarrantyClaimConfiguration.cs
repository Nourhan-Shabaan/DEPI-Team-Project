namespace DataAccess.Configurations;
public class WarrantyClaimConfiguration : BaseEntityConfiguration<WarrantyClaim>
{
    public override void Configure(EntityTypeBuilder<WarrantyClaim> builder)
    {
        base.Configure(builder);

        builder.Property(c => c.ProblemDescription).IsRequired().HasMaxLength(2000);
        builder.Property(c => c.RejectionReason).HasMaxLength(1000);

        builder.Property(c => c.ClaimStatus).HasConversion<string>().HasMaxLength(30);
        builder.Property(c => c.Priority).HasConversion<string>().HasMaxLength(30);

        builder.HasOne(c => c.Product)
               .WithMany()
               .HasForeignKey(c => c.ProductID)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.User)
               .WithMany()
               .HasForeignKey(c => c.UserID)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.ServiceCenter)
               .WithMany()
               .HasForeignKey(c => c.ServiceCenterID)
               .IsRequired(false)
               .OnDelete(DeleteBehavior.Restrict);
    }
}