namespace BusinessLogic.Storage
{
    public interface IFileStorageService
    {
        Task SaveAsync(string storedFileName, Stream content);
        Stream? Open(string storedFileName);
        void Delete(string storedFileName);
    }
}