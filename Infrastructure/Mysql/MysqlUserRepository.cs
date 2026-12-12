using Domain;
using MySql;
using MySql.Data.MySqlClient;
using System.Data.Common;
namespace Infrastructure.Mysql
{
    public class MysqlUserRepository : IUserRepository
    {
        MySqlConnectionStringBuilder _builder = new MySqlConnectionStringBuilder();
        readonly string _connectionString;
        public MysqlUserRepository(string server, string database, string user, string password) {

            _builder.Server = server;
            _builder.Database = database;
            _builder.UserID = user;
            _builder.Password = password;
            _connectionString = _builder.ToString();
        }

        public async Task<int> CreateUser(User user)
        {
            using MySqlConnection mySqlConnection = new MySqlConnection(_connectionString);
            await mySqlConnection.OpenAsync();

            using MySqlCommand command = mySqlConnection.CreateCommand();

            command.CommandText = "INSERT INTO users (login, password, is_admin) VALUES (@login, @password, @is_admin);";
            command.Parameters.AddWithValue("@login", user.username);
            command.Parameters.AddWithValue("@password", user.password_hash);
            command.Parameters.AddWithValue("@is_admin", user.is_admin);

            int result = await command.ExecuteNonQueryAsync();
            return result;
        }

        public async Task<int> DeleteUser(User user)
        {
            using MySqlConnection mySqlConnection = new MySqlConnection(_connectionString);
            await mySqlConnection.OpenAsync();

            using MySqlCommand command = mySqlConnection.CreateCommand();

            command.CommandText = "DELETE FROM users WHERE user_id = @user_id;";
            command.Parameters.AddWithValue("@user_id", user.user_id);

            int result = await command.ExecuteNonQueryAsync();
            return result;
        }

        public async Task<User?> GetUserById(int id)
        {
            using MySqlConnection mySqlConnection = new MySqlConnection(_connectionString);
            await mySqlConnection.OpenAsync();

            using MySqlCommand command = mySqlConnection.CreateCommand();

            command.CommandText = "SELECT * FROM users WHERE user_id = @user_id;";
            command.Parameters.AddWithValue("@user_id", id);

            using DbDataReader reader = await command.ExecuteReaderAsync();

            while (reader.Read()) {
                return ReadUser(reader);
            }

            return null;
        }

        public async Task<User?> GetUserByUsername(string username)
        {
            using MySqlConnection mySqlConnection = new MySqlConnection(_connectionString);
            await mySqlConnection.OpenAsync();

            using MySqlCommand command = mySqlConnection.CreateCommand();

            command.CommandText = "SELECT * FROM users WHERE login = @login;";
            command.Parameters.AddWithValue("@login", username);

            using DbDataReader reader = await command.ExecuteReaderAsync();

            while (reader.Read())
            {
                return ReadUser(reader);
            }

            return null;
        }

        public async Task<List<User>> GetAllUsers()
        {
            List<User> users = new List<User>();
            using MySqlConnection mySqlConnection = new MySqlConnection(_connectionString);
            await mySqlConnection.OpenAsync();

            using MySqlCommand command = mySqlConnection.CreateCommand();

            command.CommandText = "SELECT * FROM users;";

            using DbDataReader reader = await command.ExecuteReaderAsync();

            while (reader.Read())
            {
                users.Add(ReadUser(reader));
            }

            return users;
        }

        public async Task<bool> UserPasswordIsValid(string username, string password_hash)
        {
            using MySqlConnection mySqlConnection = new MySqlConnection(_connectionString);
            await mySqlConnection.OpenAsync();

            using MySqlCommand command = mySqlConnection.CreateCommand();

            command.CommandText = "SELECT COUNT(*) FROM users WHERE login = @login AND password = @password";
            command.Parameters.AddWithValue("@login", username);
            command.Parameters.AddWithValue("@password", password_hash);

            object? result = await command.ExecuteScalarAsync();
            bool valid = (result != null && result != DBNull.Value && (long)result != 0) ? true : false; 

            return valid;
        }

        public async Task<int> UpdateUser(User user)
        {
            using MySqlConnection mySqlConnection = new MySqlConnection(_connectionString);
            await mySqlConnection.OpenAsync();

            using MySqlCommand command = mySqlConnection.CreateCommand();

            command.CommandText = "UPDATE users SET login = @login, password = @password, is_admin = @is_admin WHERE user_id = @user_id;";
            command.Parameters.AddWithValue("@user_id", user.user_id);
            command.Parameters.AddWithValue("@login", user.username);
            command.Parameters.AddWithValue("@password", user.password_hash);
            command.Parameters.AddWithValue("@is_admin", user.is_admin);

            int result = await command.ExecuteNonQueryAsync();

           
            return result;
        }

        private static User ReadUser(DbDataReader reader)
        {
            return new User(
                Convert.ToInt32(reader["user_id"]),
                reader["login"].ToString()!,
                reader["password"].ToString()!,
                Convert.ToBoolean(reader["is_admin"])
                );
        }
    }
}
