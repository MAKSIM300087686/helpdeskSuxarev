namespace HelpDesk.Models
{
    /// <summary>
    /// Данные текущего вошедшего пользователя.
    /// Сохраняются в Session.Current после успешного входа.
    /// </summary>
    public class UserInfo
    {
        public int UserId { get; set; }
        public string Login { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }  // admin / manager / specialist

        public bool IsAdmin      => Role == "admin";
        public bool IsManager    => Role == "manager";
        public bool IsSpecialist => Role == "specialist";
    }
}
