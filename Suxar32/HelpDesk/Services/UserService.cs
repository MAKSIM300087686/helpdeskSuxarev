using System.Data;
using HelpDesk.Database;
using HelpDesk.Models;
using HelpDesk.Security;
using MySql.Data.MySqlClient;

namespace HelpDesk.Services
{
    /// <summary>
    /// Регистрация и аутентификация пользователей.
    /// При регистрации генерируется уникальная соль и SHA-256 хэш.
    /// </summary>
    public class UserService
    {
        /// <summary>
        /// Регистрирует нового пользователя. Возвращает user_id.
        /// </summary>
        public int Register(string login, string password, string fullName,
                            string email, int roleId)
        {
            string salt = PasswordHasher.GenerateSalt();
            string hash = PasswordHasher.ComputeHash(salt, password);

            using (var conn = Db.GetConnection())
            using (var cmd = new MySqlCommand(
                "INSERT INTO users (login, password_salt, password_hash, " +
                "                   full_name, email, role_id, is_active, created_at) " +
                "VALUES (@login, @salt, @hash, @fullName, @email, @roleId, 1, NOW())", conn))
            {
                cmd.Parameters.AddWithValue("@login",    login);
                cmd.Parameters.AddWithValue("@salt",     salt);
                cmd.Parameters.AddWithValue("@hash",     hash);
                cmd.Parameters.AddWithValue("@fullName", fullName);
                cmd.Parameters.AddWithValue("@email",    email);
                cmd.Parameters.AddWithValue("@roleId",   roleId);

                conn.Open();
                cmd.ExecuteNonQuery();
                return (int)cmd.LastInsertedId;
            }
        }

        /// <summary>
        /// Проверяет логин/пароль. Возвращает UserInfo или null.
        /// </summary>
        public UserInfo Login(string login, string password)
        {
            using (var conn = Db.GetConnection())
            using (var cmd = new MySqlCommand(
                "SELECT u.user_id, u.login, u.password_salt, u.password_hash, " +
                "       u.full_name, u.is_active, r.role_name " +
                "FROM users u " +
                "JOIN roles r ON r.role_id = u.role_id " +
                "WHERE u.login = @login", conn))
            {
                cmd.Parameters.AddWithValue("@login", login);
                conn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) return null;

                    bool isActive = rd.GetBoolean("is_active");
                    if (!isActive) return null;

                    string salt = rd.GetString("password_salt");
                    string expectedHash = rd.GetString("password_hash");

                    if (!PasswordHasher.Verify(password, salt, expectedHash))
                        return null;

                    return new UserInfo
                    {
                        UserId   = rd.GetInt32("user_id"),
                        Login    = rd.GetString("login"),
                        FullName = rd.GetString("full_name"),
                        Role     = rd.GetString("role_name")
                    };
                }
            }
        }
    }
}
