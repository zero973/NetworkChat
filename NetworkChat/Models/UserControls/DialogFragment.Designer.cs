namespace NetworkChat.Models.UserControls
{
    partial class DialogFragment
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
            this.lbUserNickname = new System.Windows.Forms.Label();
            this.lbLastMessageText = new System.Windows.Forms.Label();
            this.lbLastMessageTime = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbUserNickname
            // 
            this.lbUserNickname.Location = new System.Drawing.Point(3, 0);
            this.lbUserNickname.Name = "lbUserNickname";
            this.lbUserNickname.Size = new System.Drawing.Size(105, 13);
            this.lbUserNickname.TabIndex = 0;
            this.lbUserNickname.Text = "Ник пользователя";
            // 
            // lbLastMessageText
            // 
            this.lbLastMessageText.Location = new System.Drawing.Point(3, 20);
            this.lbLastMessageText.Name = "lbLastMessageText";
            this.lbLastMessageText.Size = new System.Drawing.Size(144, 41);
            this.lbLastMessageText.TabIndex = 1;
            this.lbLastMessageText.Text = "Текст последнего сообщения";
            // 
            // lbLastMessageTime
            // 
            this.lbLastMessageTime.Location = new System.Drawing.Point(114, 0);
            this.lbLastMessageTime.Name = "lbLastMessageTime";
            this.lbLastMessageTime.Size = new System.Drawing.Size(35, 13);
            this.lbLastMessageTime.TabIndex = 2;
            this.lbLastMessageTime.Text = "00:00";
            this.lbLastMessageTime.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // Dialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lbLastMessageTime);
            this.Controls.Add(this.lbLastMessageText);
            this.Controls.Add(this.lbUserNickname);
            this.Name = "Dialog";
            this.Size = new System.Drawing.Size(150, 70);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbUserNickname;
        private System.Windows.Forms.Label lbLastMessageText;
        private System.Windows.Forms.Label lbLastMessageTime;
    }
}
