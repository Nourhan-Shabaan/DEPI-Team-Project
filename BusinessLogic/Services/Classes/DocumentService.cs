using BusinessLogic.DTOS;
using BusinessLogic.DTOS.DocumentDtos;
using BusinessLogic.Services.Interfaces;
using BusinessLogic.Storage;
using DataAccess.Models;
using DataAccess.Repositories.Interfaces;

namespace BusinessLogic.Services.Classes
{
    public class DocumentService(IUnitOfWork unitOfWork, IFileStorageService storage) : IDocumentService
    {
        private static readonly string[] AllowedTypes = ["Invoice", "WarrantyCertificate"];

        private static readonly Dictionary<string, string> ContentTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            [".pdf"] = "application/pdf",
            [".jpg"] = "image/jpeg",
            [".jpeg"] = "image/jpeg",
            [".png"] = "image/png"
        };

        private const long MaxSizeBytes = 5 * 1024 * 1024; // 5 MB

        public async Task<IEnumerable<DocumentDto>?> GetByProductAsync(int productId, int ownerId)
        {
            var product = await unitOfWork.Products.GetByIdAsync(productId);
            if (product is null || product.CurrentOwnerId != ownerId) return null;

            var docs = await unitOfWork.Documents.GetAllByProductAsync(productId);
            return docs.Select(d => new DocumentDto
            {
                Id = d.Id,
                ProductId = d.ProductId,
                DocumentType = d.DocumentType,
                FileName = d.FileName,
                UploadedOn = d.CreatedOn
            });
        }

        public async Task<ServiceResult> UploadAsync(UploadDocumentDto dto, int ownerId)
        {
            var product = await unitOfWork.Products.GetByIdAsync(dto.ProductId);
            if (product is null || product.CurrentOwnerId != ownerId)
                return ServiceResult.Fail("Product not found.");

            if (!AllowedTypes.Contains(dto.DocumentType))
                return ServiceResult.Fail("Invalid document type.");

            if (dto.Length <= 0)
                return ServiceResult.Fail("Please choose a file.");

            if (dto.Length > MaxSizeBytes)
                return ServiceResult.Fail("File is too large. Maximum size is 5 MB.");

            var ext = Path.GetExtension(dto.FileName).ToLowerInvariant();
            if (!ContentTypes.ContainsKey(ext))
                return ServiceResult.Fail("Only PDF, JPG and PNG files are allowed.");

            // نتأكد إن محتوى الملف فعلًا من نوعه (مش مجرد امتداد متغير)
            if (!HasValidSignature(dto.Content, ext))
                return ServiceResult.Fail("The file content does not match its type.");

            var storedName = $"{Guid.NewGuid():N}{ext}";
            await storage.SaveAsync(storedName, dto.Content);

            try
            {
                var originalName = Path.GetFileName(dto.FileName);
                if (originalName.Length > 255) originalName = originalName[..255];

                await unitOfWork.Documents.AddAsync(new Document
                {
                    ProductId = dto.ProductId,
                    DocumentType = dto.DocumentType,
                    FileName = originalName,
                    StoredFileName = storedName,
                    CreatedBy = ownerId
                });
                await unitOfWork.SaveChangesAsync();
            }
            catch
            {
                // لو الحفظ في الداتابيز فشل نمسح الملف عشان ميفضلش يتيم
                storage.Delete(storedName);
                throw;
            }

            return ServiceResult.Success("Document uploaded successfully.");
        }

        public async Task<DocumentFileDto?> DownloadAsync(int id, int ownerId)
        {
            var doc = await unitOfWork.Documents.GetByIdForOwnerAsync(id, ownerId);
            if (doc is null) return null;

            var stream = storage.Open(doc.StoredFileName);
            if (stream is null) return null;

            var ext = Path.GetExtension(doc.StoredFileName);
            return new DocumentFileDto
            {
                Content = stream,
                FileName = doc.FileName,
                ContentType = ContentTypes.GetValueOrDefault(ext, "application/octet-stream")
            };
        }

        public async Task<ServiceResult> DeleteAsync(int id, int ownerId)
        {
            var doc = await unitOfWork.Documents.GetByIdForOwnerAsync(id, ownerId);
            if (doc is null) return ServiceResult.Fail("Document not found.");

            // Soft Delete زي باقي المشروع (الملف نفسه بيفضل على القرص)
            unitOfWork.Documents.Delete(doc);
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success("Document deleted successfully.");
        }

        private static bool HasValidSignature(Stream stream, string ext)
        {
            var h = new byte[4];
            var read = stream.Read(h, 0, 4);
            stream.Position = 0;
            if (read < 4) return false;

            return ext switch
            {
                ".pdf" => h[0] == 0x25 && h[1] == 0x50 && h[2] == 0x44 && h[3] == 0x46,
                ".png" => h[0] == 0x89 && h[1] == 0x50 && h[2] == 0x4E && h[3] == 0x47,
                ".jpg" or ".jpeg" => h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF,
                _ => false
            };
        }
    }
}