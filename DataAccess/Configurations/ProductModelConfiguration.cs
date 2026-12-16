namespace DataAccess.Configurations
{
    public class ProductModelConfiguration : BaseEntityConfiguration<ProductModel>
    {
        public override void Configure(EntityTypeBuilder<ProductModel> builder)
        {
            base.Configure(builder);
            builder.Property(m => m.ModelName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(m => m.Category)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(m => m.Description)
                   .HasMaxLength(500);

            #region Brand -> ProductModel [Relation]
            builder.HasOne(m => m.Brand)
                   .WithMany(b => b.ProductModels)
                   .HasForeignKey(m => m.BrandID)
                   .OnDelete(DeleteBehavior.Restrict);
            #endregion
        }
    }
}
