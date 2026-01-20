using JWT_Authentication_Authorozation.Models;

namespace JWT_Authentication_Authorozation.Interface
{
    public interface IAuthService
    {
        User AddUser(User user);
        string Login(LoginRequest loginRequest);

        Role AddRole(Role role);

        bool AssignRoleToUser(AddUserRole obj);
    }
}
