using NetworkChat.Core.Enums;
using System.Collections.Generic;

namespace NetworkChat.Core.Models.MessageBodies
{
    public class ServiceMessageBody
    {

        public ServiceCommandTypes CommandType { get; set; }

        public Dictionary<string, string> Args { get; set; }

        public ServiceMessageBody() { }

        public ServiceMessageBody(ServiceCommandTypes commandType, Dictionary<string, string> args)
        {
            CommandType = commandType;
            Args = args;
        }

    }
}