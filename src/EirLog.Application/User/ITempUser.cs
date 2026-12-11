namespace EirLog.Application.User;

public interface ITempUser
{
    int UserId { get; }
    bool IsLandlord { get; }
}