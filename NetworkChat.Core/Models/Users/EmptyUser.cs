namespace NetworkChat.Core.Models.Users
{
    /// <summary>
    /// Пользователь, который вышел из системы и данные о нём утеряны
    /// </summary>
    public class EmptyUser : User
    {

        public EmptyUser()
        {
            Id = System.Guid.Empty;
            NickName = "Unknown";
            RegistrationDate = null;
        }

    }
}