namespace NetworkChat.Models.UserControls
{
    partial class UserFragment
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
            this.lbRegistrationDate = new System.Windows.Forms.Label();
            this.lbUserId = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbUserNickname
            // 
            this.lbUserNickname.Location = new System.Drawing.Point(3, 0);
            this.lbUserNickname.Name = "lbUserNickname";
            this.lbUserNickname.Size = new System.Drawing.Size(144, 16);
            this.lbUserNickname.TabIndex = 0;
            this.lbUserNickname.Text = "Никнейм";
            this.lbUserNickname.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbRegistrationDate
            // 
            this.lbRegistrationDate.Location = new System.Drawing.Point(3, 20);
            this.lbRegistrationDate.Name = "lbRegistrationDate";
            this.lbRegistrationDate.Size = new System.Drawing.Size(144, 16);
            this.lbRegistrationDate.TabIndex = 1;
            this.lbRegistrationDate.Text = "Дата регистрации";
            this.lbRegistrationDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbUserId
            // 
            this.lbUserId.Location = new System.Drawing.Point(3, 41);
            this.lbUserId.Name = "lbUserId";
            this.lbUserId.Size = new System.Drawing.Size(144, 16);
            this.lbUserId.TabIndex = 2;
            this.lbUserId.Text = "Id";
            this.lbUserId.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // User
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lbUserId);
            this.Controls.Add(this.lbRegistrationDate);
            this.Controls.Add(this.lbUserNickname);
            this.Name = "User";
            this.Size = new System.Drawing.Size(150, 60);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbUserNickname;
        private System.Windows.Forms.Label lbRegistrationDate;
        private System.Windows.Forms.Label lbUserId;
    }
}
