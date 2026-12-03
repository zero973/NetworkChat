using NetworkChat.Core.Models.Messages;

namespace NetworkChat.Core.Events
{

    /// <summary>
    /// Делегат нового сообщения любого типа
    /// </summary>
    /// <param name="msg"></param>
    public delegate void NewMessageHandler(Message msg);

    /// <summary>
    /// Делегат сообщения о смене статуса пользовтеля
    /// </summary>
    public delegate void UserChangedMessageHandler(Message msg);

    /// <summary>
    /// Делегат нового пользовательского сообщения
    /// </summary>
    /// <param name="msg"></param>
    public delegate void NewUserMessageHandler(Message msg);

    /// <summary>
    /// Делегат смены статуса пользовтеля
    /// </summary>
    public delegate void UserChangedHandler();

}