namespace OOPlab29
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            userNameLabel = new Label();
            userNameTextBox = new TextBox();
            loginButton = new Button();
            logoutButton = new Button();
            hostLabel = new Label();
            hostTextBox = new TextBox();
            portLabel = new Label();
            portTextBox = new TextBox();
            chatTextBox = new TextBox();
            messageTextBox = new TextBox();
            sendButton = new Button();
            fontButton = new Button();
            saveLogButton = new Button();
            fontDialog1 = new FontDialog();
            saveFileDialog1 = new SaveFileDialog();
            SuspendLayout();
            // 
            // userNameLabel
            // 
            userNameLabel.AutoSize = true;
            userNameLabel.Location = new Point(12, 15);
            userNameLabel.Name = "userNameLabel";
            userNameLabel.Size = new Size(76, 15);
            userNameLabel.TabIndex = 0;
            userNameLabel.Text = "Введіть ім'я";
            // 
            // userNameTextBox
            // 
            userNameTextBox.Location = new Point(94, 12);
            userNameTextBox.Name = "userNameTextBox";
            userNameTextBox.Size = new Size(150, 23);
            userNameTextBox.TabIndex = 1;
            // 
            // loginButton
            // 
            loginButton.Location = new Point(340, 11);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(90, 25);
            loginButton.TabIndex = 2;
            loginButton.Text = "Вхід";
            loginButton.UseVisualStyleBackColor = true;
            loginButton.Click += loginButton_Click;
            // 
            // logoutButton
            // 
            logoutButton.Location = new Point(340, 42);
            logoutButton.Name = "logoutButton";
            logoutButton.Size = new Size(90, 25);
            logoutButton.TabIndex = 3;
            logoutButton.Text = "Вихід";
            logoutButton.UseVisualStyleBackColor = true;
            logoutButton.Click += logoutButton_Click;
            // 
            // hostLabel
            // 
            hostLabel.AutoSize = true;
            hostLabel.Location = new Point(12, 46);
            hostLabel.Name = "hostLabel";
            hostLabel.Size = new Size(48, 15);
            hostLabel.TabIndex = 4;
            hostLabel.Text = "Адреса:";
            // 
            // hostTextBox
            // 
            hostTextBox.Location = new Point(94, 43);
            hostTextBox.Name = "hostTextBox";
            hostTextBox.Size = new Size(100, 23);
            hostTextBox.TabIndex = 5;
            hostTextBox.Text = "235.5.5.1";
            // 
            // portLabel
            // 
            portLabel.AutoSize = true;
            portLabel.Location = new Point(200, 46);
            portLabel.Name = "portLabel";
            portLabel.Size = new Size(35, 15);
            portLabel.TabIndex = 6;
            portLabel.Text = "Порт:";
            // 
            // portTextBox
            // 
            portTextBox.Location = new Point(241, 43);
            portTextBox.Name = "portTextBox";
            portTextBox.Size = new Size(60, 23);
            portTextBox.TabIndex = 7;
            portTextBox.Text = "8001";
            // 
            // chatTextBox
            // 
            chatTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            chatTextBox.Location = new Point(12, 75);
            chatTextBox.Multiline = true;
            chatTextBox.Name = "chatTextBox";
            chatTextBox.ReadOnly = true;
            chatTextBox.ScrollBars = ScrollBars.Vertical;
            chatTextBox.Size = new Size(418, 230);
            chatTextBox.TabIndex = 8;
            // 
            // messageTextBox
            // 
            messageTextBox.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            messageTextBox.Location = new Point(12, 315);
            messageTextBox.Name = "messageTextBox";
            messageTextBox.Size = new Size(318, 23);
            messageTextBox.TabIndex = 9;
            // 
            // sendButton
            // 
            sendButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            sendButton.Location = new Point(340, 314);
            sendButton.Name = "sendButton";
            sendButton.Size = new Size(90, 25);
            sendButton.TabIndex = 10;
            sendButton.Text = "Відправити";
            sendButton.UseVisualStyleBackColor = true;
            sendButton.Click += sendButton_Click;
            // 
            // fontButton
            // 
            fontButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            fontButton.Location = new Point(12, 348);
            fontButton.Name = "fontButton";
            fontButton.Size = new Size(90, 25);
            fontButton.TabIndex = 11;
            fontButton.Text = "Шрифт";
            fontButton.UseVisualStyleBackColor = true;
            fontButton.Click += fontButton_Click;
            // 
            // saveLogButton
            // 
            saveLogButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            saveLogButton.Location = new Point(340, 348);
            saveLogButton.Name = "saveLogButton";
            saveLogButton.Size = new Size(90, 25);
            saveLogButton.TabIndex = 12;
            saveLogButton.Text = "Зберегти лог";
            saveLogButton.UseVisualStyleBackColor = true;
            saveLogButton.Click += saveLogButton_Click;
            // 
            // saveFileDialog1
            // 
            saveFileDialog1.DefaultExt = "txt";
            saveFileDialog1.Filter = "Текстові файли (*.txt)|*.txt|Усі файли (*.*)|*.*";
            saveFileDialog1.Title = "Зберегти лог чату";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(444, 385);
            Controls.Add(saveLogButton);
            Controls.Add(fontButton);
            Controls.Add(sendButton);
            Controls.Add(messageTextBox);
            Controls.Add(chatTextBox);
            Controls.Add(portTextBox);
            Controls.Add(portLabel);
            Controls.Add(hostTextBox);
            Controls.Add(hostLabel);
            Controls.Add(logoutButton);
            Controls.Add(loginButton);
            Controls.Add(userNameTextBox);
            Controls.Add(userNameLabel);
            Name = "Form1";
            Text = "UDP Chat";
            FormClosing += Form1_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label userNameLabel;
        private TextBox userNameTextBox;
        private Button loginButton;
        private Button logoutButton;
        private Label hostLabel;
        private TextBox hostTextBox;
        private Label portLabel;
        private TextBox portTextBox;
        private TextBox chatTextBox;
        private TextBox messageTextBox;
        private Button sendButton;
        private Button fontButton;
        private Button saveLogButton;
        private FontDialog fontDialog1;
        private SaveFileDialog saveFileDialog1;
    }
}
