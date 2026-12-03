using NetworkChat.Core.Enums;
using NetworkChat.Core.Events;
using NetworkChat.Core.Models.MessageBodies;
using NetworkChat.Core.Models.Messages;
using NetworkChat.Core.Models.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace NetworkChat.Core.Services.Impl
{
    public class UserService : IUserService
    {

        public event UserChangedHandler OnUsersChanged;

        private static readonly List<User> Users = new List<User>();

        private static User CurrentUser;

        private readonly IMessageService _MessageService;

        public UserService(IMessageService messageService)
        {
            _MessageService = messageService;
            _MessageService.OnUsersChanged += OnUsersChangedHandler;
        }

        public List<User> GetAllUsers()
        {
            return Users;
        }

        public Guid RegisterNewUser(string nickname)
        {
            CurrentUser = new User(nickname);

            var message = CreateHelloMessage(CurrentUser);
            _MessageService.SendMessage(message);

            return CurrentUser.Id;
        }

        public User GetCurrentUser()
        {
            return CurrentUser;
        }

        private void OnUsersChangedHandler(Message msg)
        {
            var body = msg.Body as ServiceMessageBody;
            var user = JsonSerializer.Deserialize<User>(body.Args["User"]);

            if (user.Id == CurrentUser.Id)
                return;

            switch (body.CommandType)
            {
                case ServiceCommandTypes.Hello:
                    var isAddedUser = TryAddUserToList(user);
                    // если пользователь новый, то "знакомимся" с ним
                    if (isAddedUser)
                    {
                        var message = CreateHelloMessage(CurrentUser, msg.SenderUserId);
                        _MessageService.SendMessage(message);
                    }
                    break;
                case ServiceCommandTypes.Alive:
                    TryAddUserToList(user);
                    break;
                case ServiceCommandTypes.Bye:
                    Users.Remove(user);
                    break;
            }

            OnUsersChanged.Invoke();
        }

        private Message CreateHelloMessage(User user, Guid? receiverUserId = null)
        {
            var args = new Dictionary<string, string>
            {
                { "User", JsonSerializer.Serialize(user) }
            };

            var message = new Message()
            {
                MessageType = MessageTypes.Service,
                SenderUserId = user.Id,
                ReceiverUserId = receiverUserId,
                Body = new ServiceMessageBody(ServiceCommandTypes.Hello, args)
            };

            return message;
        }

        /// <summary>
        /// Добавляет пользователя в список пользователей
        /// </summary>
        /// <param name="user"></param>
        /// <returns>true - если удалось добавить пользователя в список; false - если пользователя не удалось добавить по какой-то причине</returns>
        private bool TryAddUserToList(User user)
        {
            if (!Users.Contains(user))
            {
                Users.Add(user);
                return true;
            }
            return false;
        }
    }
}