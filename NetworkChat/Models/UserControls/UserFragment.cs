using System.Windows.Forms;

namespace NetworkChat.Models.UserControls
{
    public partial class UserFragment : UserControl
    {
        public UserFragment(Core.Models.Users.User user)
        {
            InitializeComponent();

            lbUserNickname.Text = user.NickName;
            lbRegistrationDate.Text = user.RegistrationDate.Value.ToString("dd.MM.yy HH:mm");
            lbUserId.Text = user.Id.ToString();

            lbUserNickname.Click += OnAnyElementClicked;
            lbRegistrationDate.Click += OnAnyElementClicked;
            lbUserId.Click += OnAnyElementClicked;
        }

        private void OnAnyElementClicked(object sender, System.EventArgs e)
        {
            OnClick(null);
        }

    }
}