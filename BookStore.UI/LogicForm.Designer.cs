namespace BookStore.UI
{
    partial class LogicForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelLogin = new Panel();
            linkLabelToRegister = new LinkLabel();
            buttonGuest = new Button();
            buttonLogin = new Button();
            textBoxLoginPassword = new TextBox();
            textBoxLoginPhone = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label1 = new Label();
            panelRegister = new Panel();
            linkLabelToLogin = new LinkLabel();
            buttonRegister = new Button();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            textBoxConfirmPassword = new TextBox();
            textBoxRegisterPassword = new TextBox();
            textBoxRegisterPhone = new TextBox();
            textBoxRegisterName = new TextBox();
            panelLogin.SuspendLayout();
            panelRegister.SuspendLayout();
            SuspendLayout();
            // 
            // panelLogin
            // 
            panelLogin.Controls.Add(linkLabelToRegister);
            panelLogin.Controls.Add(buttonGuest);
            panelLogin.Controls.Add(buttonLogin);
            panelLogin.Controls.Add(textBoxLoginPassword);
            panelLogin.Controls.Add(textBoxLoginPhone);
            panelLogin.Controls.Add(label2);
            panelLogin.Controls.Add(label3);
            panelLogin.Controls.Add(label1);
            panelLogin.Location = new Point(12, 12);
            panelLogin.Name = "panelLogin";
            panelLogin.Size = new Size(506, 234);
            panelLogin.TabIndex = 0;
            // 
            // linkLabelToRegister
            // 
            linkLabelToRegister.AutoSize = true;
            linkLabelToRegister.Location = new Point(50, 188);
            linkLabelToRegister.Name = "linkLabelToRegister";
            linkLabelToRegister.Size = new Size(96, 20);
            linkLabelToRegister.TabIndex = 3;
            linkLabelToRegister.TabStop = true;
            linkLabelToRegister.Text = "Регистрация";
            linkLabelToRegister.LinkClicked += linkLabelToRegister_LinkClicked;
            // 
            // buttonGuest
            // 
            buttonGuest.Location = new Point(202, 157);
            buttonGuest.Name = "buttonGuest";
            buttonGuest.Size = new Size(188, 28);
            buttonGuest.TabIndex = 2;
            buttonGuest.Text = "Продолжить как гость";
            buttonGuest.UseVisualStyleBackColor = true;
            buttonGuest.Click += buttonGuest_Click;
            // 
            // buttonLogin
            // 
            buttonLogin.Location = new Point(38, 157);
            buttonLogin.Name = "buttonLogin";
            buttonLogin.Size = new Size(120, 28);
            buttonLogin.TabIndex = 2;
            buttonLogin.Text = "Войти";
            buttonLogin.UseVisualStyleBackColor = true;
            buttonLogin.Click += buttonLogin_Click;
            // 
            // textBoxLoginPassword
            // 
            textBoxLoginPassword.Location = new Point(82, 102);
            textBoxLoginPassword.Name = "textBoxLoginPassword";
            textBoxLoginPassword.Size = new Size(324, 26);
            textBoxLoginPassword.TabIndex = 1;
            textBoxLoginPassword.UseSystemPasswordChar = true;
            // 
            // textBoxLoginPhone
            // 
            textBoxLoginPhone.Location = new Point(82, 44);
            textBoxLoginPhone.Name = "textBoxLoginPhone";
            textBoxLoginPhone.Size = new Size(324, 26);
            textBoxLoginPhone.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 105);
            label2.Name = "label2";
            label2.Size = new Size(65, 20);
            label2.TabIndex = 0;
            label2.Text = "Пароль:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(153, 9);
            label3.Name = "label3";
            label3.Size = new Size(110, 20);
            label3.TabIndex = 0;
            label3.Text = "Форма логина";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 47);
            label1.Name = "label1";
            label1.Size = new Size(55, 20);
            label1.TabIndex = 0;
            label1.Text = "Логин:";
            // 
            // panelRegister
            // 
            panelRegister.Controls.Add(linkLabelToLogin);
            panelRegister.Controls.Add(buttonRegister);
            panelRegister.Controls.Add(label8);
            panelRegister.Controls.Add(label7);
            panelRegister.Controls.Add(label6);
            panelRegister.Controls.Add(label5);
            panelRegister.Controls.Add(label4);
            panelRegister.Controls.Add(textBoxConfirmPassword);
            panelRegister.Controls.Add(textBoxRegisterPassword);
            panelRegister.Controls.Add(textBoxRegisterPhone);
            panelRegister.Controls.Add(textBoxRegisterName);
            panelRegister.Location = new Point(12, 12);
            panelRegister.Name = "panelRegister";
            panelRegister.Size = new Size(506, 234);
            panelRegister.TabIndex = 1;
            panelRegister.Visible = false;
            // 
            // linkLabelToLogin
            // 
            linkLabelToLogin.AutoSize = true;
            linkLabelToLogin.Location = new Point(177, 206);
            linkLabelToLogin.Name = "linkLabelToLogin";
            linkLabelToLogin.Size = new Size(143, 20);
            linkLabelToLogin.TabIndex = 3;
            linkLabelToLogin.TabStop = true;
            linkLabelToLogin.Text = "Вернуться ко входу";
            linkLabelToLogin.LinkClicked += linkLabelToLogin_LinkClicked;
            // 
            // buttonRegister
            // 
            buttonRegister.Location = new Point(164, 175);
            buttonRegister.Name = "buttonRegister";
            buttonRegister.Size = new Size(169, 28);
            buttonRegister.TabIndex = 2;
            buttonRegister.Text = "Зарегистрироваться";
            buttonRegister.UseVisualStyleBackColor = true;
            buttonRegister.Click += buttonRegister_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(10, 137);
            label8.Name = "label8";
            label8.Size = new Size(179, 20);
            label8.TabIndex = 1;
            label8.Text = "Подтверждение пароля:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(10, 102);
            label7.Name = "label7";
            label7.Size = new Size(65, 20);
            label7.TabIndex = 1;
            label7.Text = "Пароль:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(10, 70);
            label6.Name = "label6";
            label6.Size = new Size(72, 20);
            label6.TabIndex = 1;
            label6.Text = "Телефон:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(10, 38);
            label5.Name = "label5";
            label5.Size = new Size(42, 20);
            label5.TabIndex = 1;
            label5.Text = "Имя:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(202, 8);
            label4.Name = "label4";
            label4.Size = new Size(96, 20);
            label4.TabIndex = 1;
            label4.Text = "Регистрация";
            // 
            // textBoxConfirmPassword
            // 
            textBoxConfirmPassword.Location = new Point(202, 134);
            textBoxConfirmPassword.Name = "textBoxConfirmPassword";
            textBoxConfirmPassword.Size = new Size(293, 26);
            textBoxConfirmPassword.TabIndex = 0;
            textBoxConfirmPassword.UseSystemPasswordChar = true;
            // 
            // textBoxRegisterPassword
            // 
            textBoxRegisterPassword.Location = new Point(202, 102);
            textBoxRegisterPassword.Name = "textBoxRegisterPassword";
            textBoxRegisterPassword.Size = new Size(293, 26);
            textBoxRegisterPassword.TabIndex = 0;
            textBoxRegisterPassword.UseSystemPasswordChar = true;
            // 
            // textBoxRegisterPhone
            // 
            textBoxRegisterPhone.Location = new Point(202, 67);
            textBoxRegisterPhone.Name = "textBoxRegisterPhone";
            textBoxRegisterPhone.Size = new Size(293, 26);
            textBoxRegisterPhone.TabIndex = 0;
            // 
            // textBoxRegisterName
            // 
            textBoxRegisterName.Location = new Point(202, 35);
            textBoxRegisterName.Name = "textBoxRegisterName";
            textBoxRegisterName.Size = new Size(293, 26);
            textBoxRegisterName.TabIndex = 0;
            // 
            // LogicForm
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(529, 255);
            Controls.Add(panelRegister);
            Controls.Add(panelLogin);
            Name = "LogicForm";
            Text = "LogicForm";
            panelLogin.ResumeLayout(false);
            panelLogin.PerformLayout();
            panelRegister.ResumeLayout(false);
            panelRegister.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelLogin;
        private Label label2;
        private Label label1;
        private TextBox textBoxLoginPassword;
        private TextBox textBoxLoginPhone;
        private Label label3;
        private Button buttonLogin;
        private LinkLabel linkLabelToRegister;
        private Button buttonGuest;
        private Panel panelRegister;
        private TextBox textBoxRegisterName;
        private Label label4;
        private Label label5;
        private Label label7;
        private Label label6;
        private TextBox textBoxRegisterPassword;
        private TextBox textBoxRegisterPhone;
        private Label label8;
        private TextBox textBoxConfirmPassword;
        private Button buttonRegister;
        private LinkLabel linkLabelToLogin;
    }
}