using NetworkChat.Core.Events;
using NetworkChat.Core.Models.Users;
using System;
using System.Collections.Generic;

namespace NetworkChat.Core.Services
{
    public interface IUserService
    {

        /// <summary>
        /// Событие, которое вызываетя при измении состава активных пользователей
        /// </summary>
        event UserChangedHandler OnUsersChanged;

        /// <summary>
        /// Получить всех текущих активных пользователей
        /// </summary>
        /// <returns></returns>
        List<User> GetAllUsers();

        /// <summary>
        /// Зарегистрироваться в качестве нового пользователя с заданным <paramref name="nickname"/>
        /// </summary>
        /// <param name="nickname"></param>
        /// <returns>Id нового пользователя</returns>
        Guid RegisterNewUser(string nickname);

        /// <summary>
        /// Получить текущего пользователя
        /// </summary>
        /// <returns></returns>
        User GetCurrentUser();

    }
}