using NetworkChat.Core.Services;
using NetworkChat.Models;
using NetworkChat.Models.UserControls;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Windows.Forms;

namespace NetworkChat.Forms
{
    public partial class MainForm : Form
    {

        private SoundPlayer Player;

        private IMessageService _MessageService;
        private IUserService _UserService;

        /// <summary>
        /// Id текущего пользователя
        /// </summary>
        private Guid CurrentUserId;

        /// <summary>
        /// Id собеседника (человека, с которым был выбран диалог)
        /// </summary>
        private Guid CurrentInterlocutorUserId = Guid.Empty;

        [Obsolete]
        private readonly Dictionary<Guid, UserFragment> UserConrols = new Dictionary<Guid, UserFragment>();

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            Player = new SoundPlayer(Properties.Resources.OnNewMessage);

            var container = Core.ApplicationContext.Container.IocContainer;
            _MessageService = container.Resolve<IMessageService>();
            _UserService = container.Resolve<IUserService>();

            var authForm = new AuthForm();
            if (authForm.ShowDialog() != DialogResult.OK)
            {
                Close();
                return;
            }

            _UserService.OnUsersChanged += OnUsersChanged;
            _MessageService.OnNewMessage += OnNewMessage;

            CurrentUserId = _UserService.RegisterNewUser(authForm.Nickname);
        }

        private void btnSendMessage_Click(object sender, EventArgs e)
        {
            if (!IsValidate())
            {
                MessageBox.Show("Сообщение должно быть больше чем 0 символов и не должно состоять из пробелов. Введите корректное сообщение.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (CurrentInterlocutorUserId == Guid.Empty)
                return;

            var msg = CreateMessage();
            _MessageService.SendMessage(msg);
            tbMessage.Text = "";

            OnNewMessage(msg);
        }

        private bool IsValidate()
        {
            if (tbMessage.Text.Length == 0 || string.IsNullOrWhiteSpace(tbMessage.Text))
            {
                return false;
            }
            return true;
        }

        private Core.Models.Messages.Message CreateMessage()
        {
            var msg = new Core.Models.Messages.Message()
            {
                MessageType = Core.Enums.MessageTypes.User,
                SenderUserId = CurrentUserId,
                ReceiverUserId = CurrentInterlocutorUserId,
                Body = tbMessage.Text
            };

            return msg;
        }

        #region Обработка события при появлении нового пользователя

        private void OnUsersChanged()
        {
            panelUsers.BeginInvoke((MethodInvoker)(() =>
            {
                panelUsers.Controls.Clear();
                foreach (var user in _UserService.GetAllUsers())
                {
                    var control = new UserFragment(user);
                    control.Name = $"{user.Id}_UserFragment";
                    control.Click += OnUserControl_Click;
                    panelUsers.Controls.Add(control);
                }
            }));
        }

        private void OnUserControl_Click(object sender, EventArgs e)
        {
            var control = sender as UserFragment;
            CurrentInterlocutorUserId = GetIdFromControl(control);
            TryChooseDialog();
        }

        #endregion

        #region Обработка события получения нового сообщения

        private void OnNewMessage(Core.Models.Messages.Message msg)
        {
            if (msg.SenderUserId != CurrentUserId)
                Player.Play();

            panelDialogs.BeginInvoke((MethodInvoker)(() =>
            {
                panelMessages.Controls.Clear();
                panelDialogs.Controls.Clear();

                var dialogs = _MessageService.GetAllDialogs();
                foreach (var dialog in dialogs)
                {
                    var control = new DialogFragment(dialog);
                    control.Name = $"{dialog._User.Id}_DialogFragment";
                    control.Click += OnDialogControl_Click;
                    control.BackColor = Color.White;
                    panelDialogs.Controls.Add(control);
                }

                if (dialogs.Select(x => x._User.Id).Contains(CurrentInterlocutorUserId))
                {
                    TryChooseDialog();
                }
            }));
        }

        private void OnDialogControl_Click(object sender, EventArgs e)
        {
            var control = sender as DialogFragment;
            CurrentInterlocutorUserId = GetIdFromControl(control);
            TryChooseDialog();
        }

        #endregion

        private Guid GetIdFromControl(Control control)
        {
            var interlocutorId = control.Name.Split('_')[0];
            return Guid.Parse(interlocutorId);
        }

        /// <summary>
        /// Попытаться сделать диалог "Выбранным", если он уже есть в списке пользовательских диалогов
        /// </summary>
        private void TryChooseDialog()
        {
            if (CurrentInterlocutorUserId == Guid.Empty)
                return;

            foreach (Control panel in panelDialogs.Controls)
                panel.BackColor = Color.White;

            var controls = panelDialogs.Controls.Find($"{CurrentInterlocutorUserId}_DialogFragment", true);
            if (controls.Length == 0)
                return;

            controls.First().BackColor = Color.AliceBlue;
            LoadAndFillMessages();
        }

        /// <summary>
        /// Получить и заполнить панель с сообщениями
        /// </summary>
        private void LoadAndFillMessages()
        {
            panelMessages.Controls.Clear();
            var messages = _MessageService.GetDialog(CurrentInterlocutorUserId);
            messages.Reverse();
            foreach (var message in messages)
            {
                var msg = new UIUserMessage(message.Body.ToString(), message.SendTime, message.SenderUserId == CurrentUserId);
                var control = new MessageFragment(msg);
                control.Name = $"Message_{message.Id}";

                panelMessages.BeginInvoke((MethodInvoker)(() => panelMessages.Controls.Add(control)));
            }
        }
    }
}