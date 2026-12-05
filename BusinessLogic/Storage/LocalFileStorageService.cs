namespace BusinessLogic.Storage
{
    public class LocalFileStorageService : IFileStorageService
    {
        private readonly string _root;

        public LocalFileStorageService(string root)
        {
            _root = root;
            Directory.CreateDirectory(_root);
        }

        // Path.GetFileName بتمنع أي محاولة للخروج من الفولدر (../)
        private string PathOf(string name) => Path.Combine(_root, Path.GetFileName(name));

        public async Task SaveAsync(string storedFileName, Stream content)
        {
            await using var fs = new FileStream(PathOf(storedFileName), FileMode.CreateNew);
            await content.CopyToAsync(fs);
        }

        public Stream? Open(string storedFileName)
        {
            var path = PathOf(storedFileName);
            return File.Exists(path) ? new FileStream(path, FileMode.Open, FileAccess.Read) : null;
        }

        public void Delete(string storedFileName)
        {
            var path = PathOf(storedFileName);
            if (File.Exists(path)) File.Delete(path);
        }
    }
}