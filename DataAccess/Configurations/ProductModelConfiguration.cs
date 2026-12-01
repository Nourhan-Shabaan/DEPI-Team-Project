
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

            #region Note
            //OnDelete(DeleteBehavior.Restrict):
            //Defines what happens when deleting the Parent Entity(Brand).
            //-Prevents deleting the Brand if it has related ProductModels.
            //- Deleting a ProductModel does not affect its Brand.
            #endregion

            #region Brand -> ProductModel [Relation]

            builder.HasOne(m => m.Brand)
                   .WithMany(b => b.ProductModels)
                   .HasForeignKey(m => m.BrandID)
                   .OnDelete(DeleteBehavior.Restrict);
            #endregion

            #region ProductModal->Product
            builder.HasMany(m => m.Products)
                   .WithOne(p => p.ProductModel)
                   .HasForeignKey(p => p.ProductModelID)
                   .OnDelete(DeleteBehavior.Restrict);

            #endregion
        }
    }
}
