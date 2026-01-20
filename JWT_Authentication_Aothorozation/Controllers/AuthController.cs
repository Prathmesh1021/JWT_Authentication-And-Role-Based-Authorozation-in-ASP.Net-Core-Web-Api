using JWT_Authentication_Authorozation.Interface;
using JWT_Authentication_Authorozation.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JWT_Authentication_Authorozation.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }


        // POST: AuthController/Create
        [HttpPost("Login")]
        public string Login([FromBody] LoginRequest obj)
        {
            var result = _authService.Login(obj);
            return result;
        }
        [HttpPost("AssignRole")]
        public bool AssignRoleToUser([FromBody]AddUserRole userRole)
        {
            var adduserRole = _authService.AssignRoleToUser(userRole);
            return adduserRole;
        }
        [HttpPost("AddUser")]
        public User AddUser([FromBody] User user)
        {
            var adduser = _authService.AddUser(user);
            return adduser;
        }
        [HttpPost("AddRole")]

        public Role AddRole([FromBody] Role role)
        {
            var addrole = _authService.AddRole(role);
            return addrole;
        }


    }
}

