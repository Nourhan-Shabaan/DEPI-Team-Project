using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Configurations
{
    public class ProductConfiguration : BaseEntityConfiguration<Product>
    {
        public override void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(p => p.Name)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(p => p.SerialNumber)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(p => p.PurchaseDate)
                   .IsRequired();

            builder.Property(p => p.CurrentOwnerId)
                   .IsRequired();

            // ProductModel -> Products (واحد لمتعدد)
            builder.HasOne(p => p.ProductModel)
                   .WithMany()
                   .HasForeignKey(p => p.ProductModelId)
                   .OnDelete(DeleteBehavior.Restrict);

            // سياسة مؤقتة: السيريال فريد لكل مالك، ويتجاهل المحذوف (Soft Delete)
            builder.HasIndex(p => new { p.CurrentOwnerId, p.SerialNumber })
                   .IsUnique()
                   .HasFilter("[IsDeleted] = 0");

            base.Configure(builder);
        }
    }
}