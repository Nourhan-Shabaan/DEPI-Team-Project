namespace DataAccess.Configurations
{
    public class WarrantyConfiguration : BaseEntityConfiguration<Warranty>
    {
        public override void Configure(EntityTypeBuilder<Warranty> builder)
        {
            base.Configure(builder);

            builder.Property(w => w.StartDate).IsRequired();
            builder.Property(w => w.EndDate).IsRequired();

            builder.Property(w => w.WarrantyType)
                   .IsRequired()
                   .HasConversion<string>()
                   .HasMaxLength(30);

            builder.Property(w => w.Terms).HasMaxLength(2000);


            #region  Product 1 ── M Warranty
            builder.HasOne(w => w.Product)
                      .WithMany(p=>p.Warranties)//////////////////////////////////
                      .HasForeignKey(w => w.ProductID)
                      .OnDelete(DeleteBehavior.Restrict); 
            #endregion

        }
    }
}
