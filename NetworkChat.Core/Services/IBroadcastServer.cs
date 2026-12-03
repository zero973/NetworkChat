using NetworkChat.Core.Events;
using NetworkChat.Core.Models.Messages;

namespace NetworkChat.Core.Services
{
    public interface IBroadcastServer
    {

        event NewMessageHandler OnNewMessage;

        void SendMessage(Message message);

    }
}