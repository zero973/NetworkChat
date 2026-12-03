namespace NetworkChat.Core.Enums
{
    public enum ServiceCommandTypes
    {

        /// <summary>
        /// 
        /// </summary>
        None = 0,

        /// <summary>
        /// Команда для "знакомства" со всеми пользователями в системе
        /// </summary>
        Hello = 1,

        /// <summary>
        /// Команда для оповещения, что пользователь ещё подключен к системе
        /// </summary>
        Alive = 2,

        /// <summary>
        /// Команда для оповещения других пользователей об уходе пользователя
        /// </summary>
        Bye = 3

    }
}