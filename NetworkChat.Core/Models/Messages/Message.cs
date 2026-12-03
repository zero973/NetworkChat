using System;
using NetworkChat.Core.Enums;

namespace NetworkChat.Core.Models.Messages
{
    public class Message
    {

        public Guid Id { get; set; } = Guid.NewGuid();

        public virtual MessageTypes MessageType { get; set; }

        public Guid SenderUserId { get; set; }

        public Guid? ReceiverUserId { get; set; }

        /// <summary>
        /// Тело сообщения
        /// </summary>
        public object Body { get; set; }

        public DateTime SendTime { get; set; } = DateTime.Now;

        public override bool Equals(object obj)
        {
            return Id.Equals((obj as Message).Id);
        }

        public override string ToString()
        {
            return $"MessageType: {MessageType} Sender: {SenderUserId} Receiver:{ReceiverUserId} Time: {SendTime} Id: {Id}";
        }

    }
}