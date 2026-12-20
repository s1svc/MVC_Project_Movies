using APP.Authentication.Models;
using APP.Domain;
using CORE.Authentication.Services;
using CORE.Models;
using CORE.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APP.Authentication.Services
{
    public class AuthService : DbService<User>, IAuthService
    {
        private readonly ICookieAuthService _cookieAuthService;

        public AuthService(DbContext db,
            ICookieAuthService cookieAuthService) : base(db)
        {
            _cookieAuthService = cookieAuthService;
        }

        protected override IQueryable<User> DbQuery()
        {
            return base.DbQuery()
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role);
        }

        public async Task<CommandResponse> Login(LoginRequest request)
        {
            var userEntity = DbSingle(u => u.UserName == request.UserName
                && u.Password == request.Password);

            if (userEntity is null)
                return Error("Invalid user name or password!");

            userEntity.IsOnline = true;
            DbUpdate(userEntity);

            await _cookieAuthService.SignIn(
                userEntity.Id,
                userEntity.UserName,
                userEntity.UserRoles.Select(ur => ur.Role.Name));

            return Success(userEntity.Id, "User logged in successfully.");
        }

        public async Task Logout()
        {
            var userEntity = DbSingle(_cookieAuthService.UserId);
            if (userEntity is not null)
            {
                userEntity.IsOnline = false;
                DbUpdate(userEntity);
            }

            await _cookieAuthService.SignOut();
        }

        public CommandResponse Register(RegisterRequest request)
        {
            if (DbQuery().Any(u => u.UserName == request.UserName.Trim()))
                return Error("User with the same user name exists!");

            var userEntity = new User
            {
                UserName = request.UserName.Trim(),
                Password = request.Password.Trim(),
                RoleIds = [2] 
            };
            DbAdd(userEntity);
            return Success(userEntity.Id, "User registered successfully.");
        }
    }
}
