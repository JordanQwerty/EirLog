using EirLog.Application.User;
namespace EirLog.Infrastructure.Users;
// This class is a temp until login and register are done with Core Identity (next milestone) 
public class TempUser : ITempUser
{
    public int UserId => 1;
    public bool IsLandlord => false; // will become roles 
}