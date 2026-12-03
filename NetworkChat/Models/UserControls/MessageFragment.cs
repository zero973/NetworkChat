using System.Windows.Forms;

namespace NetworkChat.Models.UserControls
{
    public partial class MessageFragment : UserControl
    {
        public MessageFragment(UIUserMessage message)
        {
            InitializeComponent();

            lbUserNickname.Text = message.SenderNickname;
            lbMessageTime.Text = message.SendTime.ToString("dd.MM.yy HH:mm");
            lbMessageText.Text = message.Text;

            if (message.IsMine)
                lbMessageText.TextAlign = System.Drawing.ContentAlignment.TopRight;
        }
    }
}