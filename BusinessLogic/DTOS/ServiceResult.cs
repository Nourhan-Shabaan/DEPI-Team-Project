namespace BusinessLogic.DTOS
{
    public class ServiceResult
    {
        public bool Succeeded { get; set; }
        public string? Message { get; set; }
        public static ServiceResult Success(string? message = null)
            => new() { Succeeded = true, Message = message };
        public static ServiceResult Fail(string message)
            => new() { Succeeded = false, Message = message };
    }
}
