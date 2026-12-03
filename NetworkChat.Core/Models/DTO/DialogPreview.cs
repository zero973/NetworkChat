using NetworkChat.Core.Models.Messages;
using NetworkChat.Core.Models.Users;

namespace NetworkChat.Core.Models.DTO
{
    public class DialogPreview
    {

        public User _User { get; set; }

        public Message LastMessage { get; set; }

        public DialogPreview(User user, Message lastMessage)
        {
            _User = user;
            LastMessage = lastMessage;
        }

    }
}