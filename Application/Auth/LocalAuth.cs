using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Auth
{
    public class LocalAuth : IAuthService
    {
        private IUserRepository _userRepository = null!;
        private UserContext _userContext = null!;

        public LocalAuth(IUserRepository userRepository, UserContext context)
        {
            _userRepository = userRepository;
            _userContext = context;
        }

        public async Task<bool> AuthorizeUser(string username, string password)
        {
            _userContext.isAuthorized = false;
            _userContext.Id = 0;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password)) return false;

            Domain.User? user = await _userRepository.GetUserByUsername(username);
            if (user == null) return false;
            if (!PasswordHasher.Verify(password, user.password_hash)) return false;

            _userContext.Id = user.user_id;
            _userContext.isAuthorized = true;

            return true;
        }

        public async Task<bool> LogoutUser()
        {
            _userContext.Id = 0;
            _userContext.isAuthorized = false;
            return true;
        }
    }
}
