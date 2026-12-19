namespace WarrantyOS.Helpers
{
    // بيخزّن صورة المنتج كملف في wwwroot/uploads/products/{productId}.{ext}
    // من غير ما نغيّر في الداتابيز أو الـ Services (الملكية بتتأكد منها الكنترولر قبل الحفظ).
    public static class ProductImageHelper
    {
        public const long MaxBytes = 3 * 1024 * 1024; // 3 MB

        private static readonly string[] Extensions = [".jpg", ".png", ".webp"];

        private static string Folder(string webRoot) => Path.Combine(webRoot, "uploads", "products");

        public static string? GetUrl(string webRoot, int productId)
        {
            foreach (var ext in Extensions)
            {
                var path = Path.Combine(Folder(webRoot), $"{productId}{ext}");
                if (File.Exists(path))
                    return $"/uploads/products/{productId}{ext}?v={File.GetLastWriteTimeUtc(path).Ticks}";
            }
            return null;
        }

        // بترجع رسالة الخطأ أو null لو الملف سليم
        public static async Task<string?> ValidateAsync(IFormFile? file)
        {
            if (file is null || file.Length == 0) return null; // اختياري
            if (file.Length > MaxBytes) return "Image is too large. Maximum size is 3 MB.";
            var ext = await DetectExtensionAsync(file);
            return ext is null ? "Only JPG, PNG or WEBP images are allowed." : null;
        }

        public static async Task<string?> SaveAsync(string webRoot, int productId, IFormFile file)
        {
            var error = await ValidateAsync(file);
            if (error is not null) return error;
            if (file.Length == 0) return "Please choose an image.";

            var ext = (await DetectExtensionAsync(file))!;
            Directory.CreateDirectory(Folder(webRoot));
            Delete(webRoot, productId); // نمسح أي صورة قديمة بامتداد مختلف

            var path = Path.Combine(Folder(webRoot), $"{productId}{ext}");
            await using var output = File.Create(path);
            await using var input = file.OpenReadStream();
            await input.CopyToAsync(output);
            return null;
        }

        public static void Delete(string webRoot, int productId)
        {
            foreach (var ext in Extensions)
            {
                var path = Path.Combine(Folder(webRoot), $"{productId}{ext}");
                if (File.Exists(path)) File.Delete(path);
            }
        }

        // بنحدد النوع من محتوى الملف مش من اسمه
        private static async Task<string?> DetectExtensionAsync(IFormFile file)
        {
            var header = new byte[12];
            await using var stream = file.OpenReadStream();
            var read = await stream.ReadAsync(header.AsMemory(0, header.Length));
            if (read < 12) return null;

            if (header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF) return ".jpg";
            if (header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47) return ".png";
            if (header[0] == 'R' && header[1] == 'I' && header[2] == 'F' && header[3] == 'F'
                && header[8] == 'W' && header[9] == 'E' && header[10] == 'B' && header[11] == 'P') return ".webp";
            return null;
        }
    }
}
