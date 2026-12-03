using NetworkChat.Core.Events;
using NetworkChat.Core.Models.Messages;
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace NetworkChat.Core.Services.Impl
{
    public class BroadcastServer : IBroadcastServer, IDisposable
    {

        private readonly string IP = "192.168.0.255";
        private readonly int Port = 8001;

        public event NewMessageHandler OnNewMessage;

        public ILogger Logger { get; set; }

        private Task ReceiveMessageTask;

        private UdpClient Client;

        public BroadcastServer()
        {
            Client = new UdpClient();
            Client.EnableBroadcast = true;
            Client.Client.Bind(new IPEndPoint(IPAddress.Any.Address, Port));
            ReceiveMessageTask = Task.Run(() => ReceiveMessageAsync());
        }

        public void SendMessage(Message message)
        {
            Logger.Log($"Отправка сообщения с Id {message.Id}. Отправитель: {message.SenderUserId}...");
            var data = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));
            Client.Send(data, data.Length, IP, Port);
            Logger.Log($"Сообщение с Id {message.Id} отправлено !");
        }

        private async Task ReceiveMessageAsync()
        {
            var from = new IPEndPoint(0, 0);
            while (true)
            {
                var result = Client.Receive(ref from);
                var message = JsonSerializer.Deserialize<Message>(Encoding.UTF8.GetString(result));
                Logger.Log($"Получено сообщение из {from} с Id {message.Id}. Отправитель: {message.SenderUserId}");
                OnNewMessage.Invoke(message);
            }
        }

        public void Dispose()
        {
            ReceiveMessageTask.Dispose();
            Client.Dispose();
        }
    }
}