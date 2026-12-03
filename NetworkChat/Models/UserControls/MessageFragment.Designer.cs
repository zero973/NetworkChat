namespace NetworkChat.Models.UserControls
{
    partial class MessageFragment
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbMessageTime = new System.Windows.Forms.Label();
            this.lbUserNickname = new System.Windows.Forms.Label();
            this.lbMessageText = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbMessageTime
            // 
            this.lbMessageTime.Location = new System.Drawing.Point(307, 0);
            this.lbMessageTime.Name = "lbMessageTime";
            this.lbMessageTime.Size = new System.Drawing.Size(93, 13);
            this.lbMessageTime.TabIndex = 3;
            this.lbMessageTime.Text = "01.01.0001 00:00";
            this.lbMessageTime.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lbUserNickname
            // 
            this.lbUserNickname.Location = new System.Drawing.Point(3, 0);
            this.lbUserNickname.Name = "lbUserNickname";
            this.lbUserNickname.Size = new System.Drawing.Size(105, 13);
            this.lbUserNickname.TabIndex = 4;
            this.lbUserNickname.Text = "Ник пользователя";
            // 
            // lbMessageText
            // 
            this.lbMessageText.Location = new System.Drawing.Point(3, 22);
            this.lbMessageText.Name = "lbMessageText";
            this.lbMessageText.Size = new System.Drawing.Size(397, 39);
            this.lbMessageText.TabIndex = 5;
            this.lbMessageText.Text = "Текст сообщения";
            // 
            // MessageFragment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lbMessageText);
            this.Controls.Add(this.lbUserNickname);
            this.Controls.Add(this.lbMessageTime);
            this.Name = "MessageFragment";
            this.Size = new System.Drawing.Size(400, 64);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbMessageTime;
        private System.Windows.Forms.Label lbUserNickname;
        private System.Windows.Forms.Label lbMessageText;
    }
}
