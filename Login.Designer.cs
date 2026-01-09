namespace EmployeePaymentSystem
{
    partial class Login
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
            loginName = new TextBox();
            label2 = new Label();
            label1 = new Label();
            label6 = new Label();
            showPassword = new CheckBox();
            loginPassword = new TextBox();
            btnLogin = new Button();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // loginName
            // 
            loginName.Location = new Point(267, 188);
            loginName.Margin = new Padding(3, 4, 3, 4);
            loginName.Name = "loginName";
            loginName.Size = new Size(270, 27);
            loginName.TabIndex = 14;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            label2.ForeColor = Color.WhiteSmoke;
            label2.Location = new Point(10, 271);
            label2.Name = "label2";
            label2.Size = new Size(219, 37);
            label2.TabIndex = 1;
            label2.Text = "Payment System";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold | FontStyle.Italic);
            label1.ForeColor = Color.WhiteSmoke;
            label1.Location = new Point(35, 161);
            label1.Name = "label1";
            label1.Size = new Size(174, 46);
            label1.TabIndex = 0;
            label1.Text = "Employee";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(547, 12);
            label6.Name = "label6";
            label6.Size = new Size(18, 20);
            label6.TabIndex = 17;
            label6.Text = "X";
            label6.Click += label6_Click;
            // 
            // showPassword
            // 
            showPassword.AutoSize = true;
            showPassword.Location = new Point(414, 335);
            showPassword.Margin = new Padding(3, 4, 3, 4);
            showPassword.Name = "showPassword";
            showPassword.Size = new Size(141, 24);
            showPassword.TabIndex = 16;
            showPassword.Text = "Show Passoword";
            showPassword.UseVisualStyleBackColor = true;
            showPassword.CheckedChanged += showPassword_CheckedChanged;
            // 
            // loginPassword
            // 
            loginPassword.Location = new Point(267, 287);
            loginPassword.Margin = new Padding(3, 4, 3, 4);
            loginPassword.Name = "loginPassword";
            loginPassword.PasswordChar = '*';
            loginPassword.Size = new Size(270, 27);
            loginPassword.TabIndex = 15;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.DarkSlateBlue;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 12F);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(267, 365);
            btnLogin.Margin = new Padding(3, 4, 3, 4);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(91, 47);
            btnLogin.TabIndex = 13;
            btnLogin.Text = "LOGIN";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(261, 248);
            label5.Name = "label5";
            label5.Size = new Size(93, 28);
            label5.TabIndex = 12;
            label5.Text = "Password";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(261, 149);
            label4.Name = "label4";
            label4.Size = new Size(99, 28);
            label4.TabIndex = 11;
            label4.Text = "Username";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(309, 53);
            label3.Name = "label3";
            label3.Size = new Size(216, 41);
            label3.TabIndex = 10;
            label3.Text = "Login Account";
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkSlateBlue;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(229, 533);
            panel1.TabIndex = 9;
            panel1.Paint += panel1_Paint;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(571, 533);
            Controls.Add(loginName);
            Controls.Add(label6);
            Controls.Add(showPassword);
            Controls.Add(loginPassword);
            Controls.Add(btnLogin);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox loginName;
        private Label label2;
        private Label label1;
        private Label label6;
        private CheckBox showPassword;
        private TextBox loginPassword;
        private Button btnLogin;
        private Label label5;
        private Label label4;
        private Label label3;
        private Panel panel1;
    }
}
