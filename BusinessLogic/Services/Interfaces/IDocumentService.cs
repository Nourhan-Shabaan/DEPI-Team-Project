using BusinessLogic.DTOS;
using BusinessLogic.DTOS.DocumentDtos;

namespace BusinessLogic.Services.Interfaces
{
    public interface IDocumentService
    {
        // بترجع null لو المنتج مش بتاع المستخدم
        Task<IEnumerable<DocumentDto>?> GetByProductAsync(int productId, int ownerId);
        Task<ServiceResult> UploadAsync(UploadDocumentDto dto, int ownerId);
        Task<DocumentFileDto?> DownloadAsync(int id, int ownerId);
        Task<ServiceResult> DeleteAsync(int id, int ownerId);
    }
}