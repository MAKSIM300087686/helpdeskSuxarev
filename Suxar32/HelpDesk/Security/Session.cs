using HelpDesk.Models;

namespace HelpDesk.Security
{
    /// <summary>Хранит данные вошедшего пользователя. Один на всё приложение.</summary>
    public static class Session
    {
        public static UserInfo Current { get; set; }

        public static void Logout()
        {
            Current = null;
        }
    }
}
