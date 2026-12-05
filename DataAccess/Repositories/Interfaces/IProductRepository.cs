using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Repositories.Interfaces
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        // منتجات مالك معين فقط
        Task<IEnumerable<Product>> GetAllByOwnerAsync(int ownerId);

        // منتج واحد بشرط إنه يخص المالك ده (حماية من الوصول لمنتجات غيره)
        Task<Product?> GetByIdForOwnerAsync(int id, int ownerId);

        // للتأكد من عدم تكرار الـ Serial Number
        Task<bool> SerialExistsAsync(int ownerId, string serialNumber, int? excludeId = null);
        Task<Product?> GetByPublicTokenAsync(string token);
    }
}
