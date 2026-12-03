using System;
using System.Windows.Forms;

namespace NetworkChat.Forms
{
    public partial class AuthForm : Form
    {

        public string Nickname { get; private set; }

        public AuthForm()
        {
            InitializeComponent();

            DialogResult = DialogResult.Cancel;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (!IsValidate())
            {
                MessageBox.Show("Никнейм должен быть больше чем 0 символов и не должен состоять из пробелов. Введите корректный никнейм.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Nickname = tbNickname.Text;
            DialogResult = DialogResult.OK;
        }

        private bool IsValidate()
        {
            if (tbNickname.Text.Length == 0 || string.IsNullOrWhiteSpace(tbNickname.Text))
            {
                return false;
            }
            return true;
        }

    }
}