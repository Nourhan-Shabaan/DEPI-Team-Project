namespace DataAccess.Configurations
{
    public class BrandConfiguration : BaseEntityConfiguration<Brand> 
    {
        public override void Configure(EntityTypeBuilder<Brand> builder)
        {

            builder.Property(b => b.BrandName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(b => b.Description)
                   .HasMaxLength(500);
            #region Note
            //HasIndex(): Creates an index to improve query performance.
            //IsUnique(): Prevents duplicate values in the indexed column.
            //Prevents duplicate names among active records(IsDeleted = 0).
            //Allows duplicates in soft - deleted records(IsDeleted = 1).
            #endregion

            builder.HasIndex(b => b.BrandName)
              .IsUnique()
              .HasFilter("[IsDeleted] = 0");
            base.Configure(builder);  //To applay base config
        }
    }
}
