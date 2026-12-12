using Application.Auth;
using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.User
{
    public class UserService : IUserService
    {
        IUserRepository _userRepository = null!;
        public UserService(IUserRepository repository) {
            _userRepository = repository;
        }
        public async Task<UserDto?> GetUserById(int id)
        {
            Domain.User? user = await _userRepository.GetUserById(id);
            if(user == null) return null;
            UserDto userDto = new UserDto(user.user_id, user.username, user.is_admin);
            return userDto;

        }

        public async Task<List<UserDto>> GetUsers()
        {
            List<Domain.User> users = await _userRepository.GetAllUsers();
            return users.Select(u => new UserDto(u.user_id, u.username, u.is_admin)).ToList();
        }

        public async Task<bool> CreateUser(string username, string password, bool isAdmin)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password)) return false;

            Domain.User user = new Domain.User(0, username, PasswordHasher.Hash(password), isAdmin);
            return await _userRepository.CreateUser(user) > 0;
        }

        public async Task<bool> UpdateUser(int id, string username, string? password, bool isAdmin)
        {
            if (string.IsNullOrWhiteSpace(username)) return false;

            Domain.User? user = await _userRepository.GetUserById(id);
            if (user == null) return false;

            string passwordHash = string.IsNullOrEmpty(password) ? user.password_hash : PasswordHasher.Hash(password);
            Domain.User updated = user with { username = username, password_hash = passwordHash, is_admin = isAdmin };
            return await _userRepository.UpdateUser(updated) > 0;
        }

        public async Task<bool> DeleteUser(int id)
        {
            Domain.User? user = await _userRepository.GetUserById(id);
            if (user == null) return false;

            return await _userRepository.DeleteUser(user) > 0;
        }
    }
}
