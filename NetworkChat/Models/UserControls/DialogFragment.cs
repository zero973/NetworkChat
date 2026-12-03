using NetworkChat.Core.Models.DTO;
using System.Windows.Forms;

namespace NetworkChat.Models.UserControls
{
    public partial class DialogFragment : UserControl
    {
        public DialogFragment(DialogPreview dialog)
        {
            InitializeComponent();

            lbUserNickname.Text = dialog._User.NickName;
            lbLastMessageTime.Text = dialog.LastMessage.SendTime.ToShortTimeString();
            lbLastMessageText.Text = dialog.LastMessage.Body.ToString();

            lbUserNickname.Click += OnAnyElementClicked;
            lbLastMessageTime.Click += OnAnyElementClicked;
            lbLastMessageText.Click += OnAnyElementClicked;
        }

        private void OnAnyElementClicked(object sender, System.EventArgs e)
        {
            OnClick(null);
        }
    }
}
