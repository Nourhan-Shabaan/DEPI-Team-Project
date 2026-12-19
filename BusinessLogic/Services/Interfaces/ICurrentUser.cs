namespace BusinessLogic.Services.Interfaces;
public interface ICurrentUser
{
    int? UserId { get; }
    bool IsAdmin { get; }
}