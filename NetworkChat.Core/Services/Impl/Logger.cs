using System;

namespace NetworkChat.Core.Services.Impl
{
    public class Logger : ILogger
    {

        private readonly string Temaplate = DateTime.Now.ToString("dd.MM.yy HH:mm") + ": {0}";

        public void Log(string text)
        {
            Console.WriteLine(string.Format(Temaplate, text));
        }

    }
}