using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public interface IUserRepository
    {
        public Task<User?> GetUserById(int id);
        public Task<int> CreateUser(User user);
        public Task<int> UpdateUser(User user);
        public Task<int> DeleteUser(User user);
        public Task<bool> UserPasswordIsValid(string username, string password_hash);
        public Task<User?> GetUserByUsername(string username);
        public Task<List<User>> GetAllUsers();
    }
}
