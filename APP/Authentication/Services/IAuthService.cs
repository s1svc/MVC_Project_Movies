using APP.Authentication.Models;
using CORE.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APP.Authentication.Services
{
    public interface IAuthService
    {
        public Task<CommandResponse> Login(LoginRequest request);

        public Task Logout();

        public CommandResponse Register(RegisterRequest request);
    }
}
