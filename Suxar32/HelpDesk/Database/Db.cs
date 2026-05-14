using System.Configuration;
using MySql.Data.MySqlClient;

namespace HelpDesk.Database
{
    /// <summary>
    /// Хелпер для получения строки подключения из App.config.
    /// Все сервисы используют GetConnection() для работы с БД.
    /// </summary>
    public static class Db
    {
        public static string ConnectionString =>
            ConfigurationManager.ConnectionStrings["HelpDeskDb"].ConnectionString;

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }
    }
}
