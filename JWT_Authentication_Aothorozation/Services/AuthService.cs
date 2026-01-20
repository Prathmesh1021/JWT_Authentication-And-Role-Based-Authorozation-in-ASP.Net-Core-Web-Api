using JWT_Authentication_Authorozation.Context;
using JWT_Authentication_Authorozation.Interface;
using JWT_Authentication_Authorozation.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace JWT_Authentication_Authorozation.Services
{
    public class AuthService : IAuthService
    {
        private readonly JwtContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(JwtContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public Role AddRole(Role role)
        {
            var result = _context.Roles.Add(role);
            _context.SaveChanges();
            return result.Entity;
        }

        public User AddUser(User user)
        {
            var result = _context.Users.Add(user);
            _context.SaveChanges();
            return result.Entity;
        }

        public bool AssignRoleToUser(AddUserRole obj)
        {
            try
            {
                var user = _context.Users.SingleOrDefault(u => u.Id == obj.UserId);
                if (user == null)
                    throw new Exception("User not found");

                var userRoles = new List<UserRole>();

                foreach (var roleId in obj.RoleIds)
                {
                    userRoles.Add(new UserRole
                    {
                        UserId = user.Id,
                        RoleId = roleId
                    });
                }

                _context.UserRoles.AddRange(userRoles);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public string Login(LoginRequest loginRequest)
        {
            if (string.IsNullOrEmpty(loginRequest.UserName) ||
                string.IsNullOrEmpty(loginRequest.Password))
            {
                throw new Exception("Username or Password is required");
            }

            var user = _context.Users.SingleOrDefault(u =>
                u.UserName == loginRequest.UserName &&
                u.Password == loginRequest.Password);

            if (user == null)
                throw new Exception("Invalid username or password");

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, _configuration["Jwt:Subject"]),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("UserId", user.Id.ToString()),
                new Claim("UserName", user.UserName)
            };

            var roles = (from ur in _context.UserRoles
                         join r in _context.Roles on ur.RoleId equals r.Id
                         where ur.UserId == user.Id
                         select r.Name).ToList();

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"])
            );

            var credentials = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256
            );

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(10),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
