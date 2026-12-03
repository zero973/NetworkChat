using System;

namespace NetworkChat.Models
{
    public class UIUserMessage
    {

        public string SenderNickname { get; set; }

        public string Text { get; set; }

        public DateTime SendTime { get; set; }

        public bool IsMine { get; set; }

        public UIUserMessage(string text, DateTime sendTime, bool isMine)
        {
            Text = text;
            SendTime = sendTime;
            IsMine = isMine;
        }

    }
}