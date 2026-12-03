using NetworkChat.Core.ApplicationContext;
using NetworkChat.Core.Events;
using NetworkChat.Core.Models.DTO;
using NetworkChat.Core.Models.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text;
using NetworkChat.Core.Models.MessageBodies;

namespace NetworkChat.Core.Services.Impl
{
    public class MessageService : IMessageService
    {

        /// <summary>
        /// Полученные сообщения всех пользователей адресованные текущему пользователю или отправленные текущим пользователем
        /// </summary>
        private static readonly Dictionary<Guid, Stack<Message>> _AllMessages = new Dictionary<Guid, Stack<Message>>();

        private static Guid? CurrentUserId = null;

        public event NewUserMessageHandler OnNewMessage;
        public event UserChangedMessageHandler OnUsersChanged;

        private readonly IBroadcastServer _BroadcastServer;

        public MessageService(IBroadcastServer broadcastServer)
        {
            _BroadcastServer = broadcastServer;
            _BroadcastServer.OnNewMessage += OnNewMessageHandler;
        }

        public List<Message> GetDialog(Guid userId)
        {
            _AllMessages.TryGetValue(userId, out var dialog);
            return dialog == null ? new List<Message>() : dialog.ToList();
        }

        public List<DialogPreview> GetAllDialogs()
        {
            var result = new List<DialogPreview>();

            var userService = Container.IocContainer.Resolve<IUserService>();
            var users = userService.GetAllUsers().ToDictionary(x => x.Id, x => x);
            foreach (var pair in _AllMessages)
            {
                users.TryGetValue(pair.Key, out var user);
                if (user == null)
                {
                    user = new Models.Users.EmptyUser();
                }

                result.Add(new DialogPreview(user, pair.Value.Last()));
            }

            return result;
        }

        public void SendMessage(Message message)
        {
            if (message.MessageType == Enums.MessageTypes.User)
            {
                AddUserMessageToCollection(message, message.ReceiverUserId.Value);
            }

            _BroadcastServer.SendMessage(message);
        }

        private void OnNewMessageHandler(Message msg)
        {
            // кэшируем Id текущего пользователя
            if (CurrentUserId == null)
            {
                var userService = Container.IocContainer.Resolve<IUserService>();
                CurrentUserId = userService.GetCurrentUser().Id;
            }
            
            // если сообщение не предназначено для нашего пользователя, то выходим
            if (msg.ReceiverUserId != null && msg.ReceiverUserId != CurrentUserId)
            {
                return;
            }

            if (msg.MessageType == Enums.MessageTypes.User)
            {
                msg.Body = msg.Body.ToString();
                AddUserMessageToCollection(msg, msg.SenderUserId);
                OnNewMessage.Invoke(msg);
            }
            else if (msg.MessageType == Enums.MessageTypes.Service)
            {
                msg.Body = JsonSerializer.Deserialize<ServiceMessageBody>(msg.Body.ToString());
                OnUsersChanged.Invoke(msg);
            }
        }

        /// <summary>
        /// Добавить сообщение в коллекцию диалогов
        /// </summary>
        /// <param name="message">Сообщение</param>
        /// <param name="key">К какому пользователю будет относиться это сообщение</param>
        private void AddUserMessageToCollection(Message message, Guid key)
        {
            if (_AllMessages.ContainsKey(key))
            {
                _AllMessages[key].Push(message);
            }
            else
            {
                var messages = new Stack<Message>();
                messages.Push(message);
                _AllMessages.Add(key, messages);
            }
        }

    }
}