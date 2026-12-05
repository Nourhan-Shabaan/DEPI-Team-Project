using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Configurations
{
    public class DocumentConfiguration : BaseEntityConfiguration<Document>
    {
        public override void Configure(EntityTypeBuilder<Document> builder)
        {
            builder.Property(d => d.DocumentType)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(d => d.FileName)
                   .IsRequired()
                   .HasMaxLength(255);

            builder.Property(d => d.StoredFileName)
                   .IsRequired()
                   .HasMaxLength(100);

            // منتج واحد له مستندات كتير
            builder.HasOne(d => d.Product)
                   .WithMany(p => p.Documents)
                   .HasForeignKey(d => d.ProductId)
                   .OnDelete(DeleteBehavior.Restrict);

            base.Configure(builder);
        }
    }
}
