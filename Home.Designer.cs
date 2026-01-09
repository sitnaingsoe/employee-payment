namespace EmployeePaymentSystem
{
    partial class Home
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel6 = new Panel();
            panel7 = new Panel();
            empBonus1 = new Label();
            empBonus = new Label();
            panel4 = new Panel();
            panel8 = new Panel();
            label1 = new Label();
            empCount = new Label();
            panel5 = new Panel();
            empSalary1 = new Label();
            empSalary = new Label();
            panel6.SuspendLayout();
            panel7.SuspendLayout();
            panel4.SuspendLayout();
            panel8.SuspendLayout();
            panel5.SuspendLayout();
            SuspendLayout();
            // 
            // panel6
            // 
            panel6.BackColor = Color.LightGray;
            panel6.BorderStyle = BorderStyle.FixedSingle;
            panel6.Controls.Add(panel7);
            panel6.Location = new Point(16, 320);
            panel6.Margin = new Padding(3, 4, 3, 4);
            panel6.Name = "panel6";
            panel6.Size = new Size(711, 279);
            panel6.TabIndex = 8;
            // 
            // panel7
            // 
            panel7.BackColor = Color.DarkSlateBlue;
            panel7.BorderStyle = BorderStyle.FixedSingle;
            panel7.Controls.Add(empBonus1);
            panel7.Controls.Add(empBonus);
            panel7.Location = new Point(81, 63);
            panel7.Margin = new Padding(3, 4, 3, 4);
            panel7.Name = "panel7";
            panel7.Size = new Size(228, 133);
            panel7.TabIndex = 3;
            // 
            // empBonus1
            // 
            empBonus1.AutoSize = true;
            empBonus1.Font = new Font("Segoe UI", 10F);
            empBonus1.ForeColor = Color.WhiteSmoke;
            empBonus1.Location = new Point(133, 0);
            empBonus1.Name = "empBonus1";
            empBonus1.Size = new Size(94, 23);
            empBonus1.TabIndex = 3;
            empBonus1.Text = "Bonus Paid";
            // 
            // empBonus
            // 
            empBonus.AutoSize = true;
            empBonus.Font = new Font("Segoe UI", 12F);
            empBonus.ForeColor = Color.WhiteSmoke;
            empBonus.Location = new Point(64, 54);
            empBonus.Name = "empBonus";
            empBonus.Size = new Size(107, 28);
            empBonus.TabIndex = 2;
            empBonus.Text = "Bonus Paid";
            // 
            // panel4
            // 
            panel4.BackColor = Color.LightGray;
            panel4.BorderStyle = BorderStyle.FixedSingle;
            panel4.Controls.Add(panel8);
            panel4.Controls.Add(panel5);
            panel4.Location = new Point(16, 13);
            panel4.Margin = new Padding(3, 4, 3, 4);
            panel4.Name = "panel4";
            panel4.Size = new Size(711, 279);
            panel4.TabIndex = 7;
            // 
            // panel8
            // 
            panel8.BackColor = Color.DarkSlateBlue;
            panel8.BorderStyle = BorderStyle.FixedSingle;
            panel8.Controls.Add(label1);
            panel8.Controls.Add(empCount);
            panel8.Location = new Point(81, 63);
            panel8.Margin = new Padding(3, 4, 3, 4);
            panel8.Name = "panel8";
            panel8.Size = new Size(228, 133);
            panel8.TabIndex = 3;
            panel8.Paint += panel8_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.ForeColor = Color.WhiteSmoke;
            label1.Location = new Point(95, 0);
            label1.Name = "label1";
            label1.Size = new Size(132, 23);
            label1.TabIndex = 1;
            label1.Text = "Total Employees";
            // 
            // empCount
            // 
            empCount.AutoSize = true;
            empCount.Font = new Font("Segoe UI", 12F);
            empCount.ForeColor = Color.WhiteSmoke;
            empCount.Location = new Point(50, 56);
            empCount.Name = "empCount";
            empCount.Size = new Size(145, 28);
            empCount.TabIndex = 0;
            empCount.Text = "Total Employee";
            // 
            // panel5
            // 
            panel5.BackColor = Color.DarkSlateBlue;
            panel5.BorderStyle = BorderStyle.FixedSingle;
            panel5.Controls.Add(empSalary1);
            panel5.Controls.Add(empSalary);
            panel5.Location = new Point(403, 63);
            panel5.Margin = new Padding(3, 4, 3, 4);
            panel5.Name = "panel5";
            panel5.Size = new Size(228, 133);
            panel5.TabIndex = 3;
            // 
            // empSalary1
            // 
            empSalary1.AutoSize = true;
            empSalary1.Font = new Font("Segoe UI", 10F);
            empSalary1.ForeColor = Color.WhiteSmoke;
            empSalary1.Location = new Point(131, 0);
            empSalary1.Name = "empSalary1";
            empSalary1.Size = new Size(92, 23);
            empSalary1.TabIndex = 2;
            empSalary1.Text = "Salary Paid";
            // 
            // empSalary
            // 
            empSalary.AutoSize = true;
            empSalary.Font = new Font("Segoe UI", 12F);
            empSalary.ForeColor = Color.WhiteSmoke;
            empSalary.Location = new Point(63, 56);
            empSalary.Name = "empSalary";
            empSalary.Size = new Size(107, 28);
            empSalary.TabIndex = 1;
            empSalary.Text = "Salary Paid";
            // 
            // Home
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel6);
            Controls.Add(panel4);
            Name = "Home";
            Size = new Size(743, 613);
            Load += Home_Load;
            panel6.ResumeLayout(false);
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel4.ResumeLayout(false);
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel6;
        private Panel panel7;
        private Label empBonus1;
        private Label empBonus;
        private Panel panel4;
        private Panel panel8;
        private Label label1;
        private Label empCount;
        private Panel panel5;
        private Label empSalary1;
        private Label empSalary;
    }
}
