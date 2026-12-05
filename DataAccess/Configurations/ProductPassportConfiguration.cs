using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Configurations
{
    public class ProductPassportConfiguration : BaseEntityConfiguration<ProductPassport>
    {
        public override void Configure(EntityTypeBuilder<ProductPassport> builder)
        {
            builder.Property(pp => pp.PublicToken)
                   .IsRequired()
                   .HasMaxLength(64);

            builder.HasIndex(pp => pp.PublicToken)
                   .IsUnique();

            // واحد لواحد: كل منتج له Passport واحد
            builder.HasOne(pp => pp.Product)
                   .WithOne(p => p.Passport)
                   .HasForeignKey<ProductPassport>(pp => pp.ProductId)
                   .OnDelete(DeleteBehavior.Restrict);

            base.Configure(builder);
        }
    }
}
