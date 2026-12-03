using NetworkChat.Core.Events;
using NetworkChat.Core.Models.DTO;
using NetworkChat.Core.Models.Messages;
using System;
using System.Collections.Generic;

namespace NetworkChat.Core.Services
{
    public interface IMessageService
    {

        /// <summary>
        /// Событие, которое вызываетя при получении нового сообщения текущим пользователем
        /// </summary>
        event NewUserMessageHandler OnNewMessage;

        /// <summary>
        /// Событие, которое вызываетя при измении состава активных пользователей
        /// </summary>
        event UserChangedMessageHandler OnUsersChanged;

        /// <summary>
        /// Получить диалог с заданным пользователем
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        List<Message> GetDialog(Guid userId);

        /// <summary>
        /// Получить все диалоги пользователя
        /// </summary>
        /// <returns></returns>
        List<DialogPreview> GetAllDialogs();

        /// <summary>
        /// Отправить сообщение
        /// </summary>
        void SendMessage(Message message);

    }
}