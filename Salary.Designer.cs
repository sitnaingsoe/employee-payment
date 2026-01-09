namespace EmployeePaymentSystem
{
    partial class Salary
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Salary));
            label12 = new Label();
            dateTimePicker1 = new DateTimePicker();
            empEx = new TextBox();
            label4 = new Label();
            EmpId = new ComboBox();
            empBaseSalary = new TextBox();
            Compute = new Button();
            btn_EmpSave = new Button();
            empOVTH = new TextBox();
            OverTime = new Label();
            empBonus = new ComboBox();
            empBalance = new TextBox();
            salaryGridView = new DataGridView();
            empAb = new TextBox();
            empName = new TextBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel2 = new Panel();
            empPre = new TextBox();
            panel1 = new Panel();
            printPreviewDialog1 = new PrintPreviewDialog();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            ((System.ComponentModel.ISupportInitialize)salaryGridView).BeginInit();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 11F);
            label12.ForeColor = Color.Black;
            label12.Location = new Point(6, 9);
            label12.Name = "label12";
            label12.Size = new Size(150, 25);
            label12.TabIndex = 1;
            label12.Text = "Employee's Data";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(463, 179);
            dateTimePicker1.Margin = new Padding(3, 4, 3, 4);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(231, 27);
            dateTimePicker1.TabIndex = 30;
            // 
            // empEx
            // 
            empEx.Location = new Point(463, 127);
            empEx.Margin = new Padding(3, 4, 3, 4);
            empEx.Name = "empEx";
            empEx.Size = new Size(231, 27);
            empEx.TabIndex = 29;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(13, 179);
            label4.Name = "label4";
            label4.Size = new Size(57, 23);
            label4.TabIndex = 28;
            label4.Text = "Bonus";
            // 
            // EmpId
            // 
            EmpId.FormattingEnabled = true;
            EmpId.Location = new Point(112, 19);
            EmpId.Margin = new Padding(3, 4, 3, 4);
            EmpId.Name = "EmpId";
            EmpId.Size = new Size(231, 28);
            EmpId.TabIndex = 27;
            EmpId.SelectionChangeCommitted += EmpId_SelectionChangeCommitted;
            // 
            // empBaseSalary
            // 
            empBaseSalary.Location = new Point(112, 128);
            empBaseSalary.Margin = new Padding(3, 4, 3, 4);
            empBaseSalary.Name = "empBaseSalary";
            empBaseSalary.Size = new Size(231, 27);
            empBaseSalary.TabIndex = 26;
            // 
            // Compute
            // 
            Compute.BackColor = Color.DarkSlateBlue;
            Compute.FlatAppearance.BorderSize = 0;
            Compute.FlatStyle = FlatStyle.Flat;
            Compute.Font = new Font("Segoe UI", 10.5F);
            Compute.ForeColor = Color.WhiteSmoke;
            Compute.Location = new Point(482, 288);
            Compute.Margin = new Padding(3, 4, 3, 4);
            Compute.Name = "Compute";
            Compute.Size = new Size(115, 40);
            Compute.TabIndex = 25;
            Compute.Text = "Compute";
            Compute.UseVisualStyleBackColor = false;
            Compute.Click += Compute_Click_1;
            // 
            // btn_EmpSave
            // 
            btn_EmpSave.BackColor = Color.DarkSlateBlue;
            btn_EmpSave.FlatAppearance.BorderSize = 0;
            btn_EmpSave.FlatStyle = FlatStyle.Flat;
            btn_EmpSave.Font = new Font("Segoe UI", 10.5F);
            btn_EmpSave.ForeColor = Color.WhiteSmoke;
            btn_EmpSave.Location = new Point(231, 288);
            btn_EmpSave.Margin = new Padding(3, 4, 3, 4);
            btn_EmpSave.Name = "btn_EmpSave";
            btn_EmpSave.Size = new Size(91, 40);
            btn_EmpSave.TabIndex = 23;
            btn_EmpSave.Text = "Save";
            btn_EmpSave.UseVisualStyleBackColor = false;
            btn_EmpSave.Click += btn_EmpSave_Click;
            // 
            // empOVTH
            // 
            empOVTH.Location = new Point(112, 233);
            empOVTH.Margin = new Padding(3, 4, 3, 4);
            empOVTH.Name = "empOVTH";
            empOVTH.Size = new Size(231, 27);
            empOVTH.TabIndex = 22;
            // 
            // OverTime
            // 
            OverTime.AutoSize = true;
            OverTime.Font = new Font("Segoe UI", 10F);
            OverTime.ForeColor = Color.Black;
            OverTime.Location = new Point(14, 237);
            OverTime.Name = "OverTime";
            OverTime.Size = new Size(83, 23);
            OverTime.TabIndex = 21;
            OverTime.Text = "OverTime";
            // 
            // empBonus
            // 
            empBonus.FormattingEnabled = true;
            empBonus.Location = new Point(112, 177);
            empBonus.Margin = new Padding(3, 4, 3, 4);
            empBonus.Name = "empBonus";
            empBonus.Size = new Size(231, 28);
            empBonus.TabIndex = 18;
            // 
            // empBalance
            // 
            empBalance.Location = new Point(463, 233);
            empBalance.Margin = new Padding(3, 4, 3, 4);
            empBalance.Name = "empBalance";
            empBalance.Size = new Size(231, 27);
            empBalance.TabIndex = 17;
            // 
            // salaryGridView
            // 
            salaryGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            salaryGridView.Location = new Point(11, 45);
            salaryGridView.Margin = new Padding(3, 4, 3, 4);
            salaryGridView.Name = "salaryGridView";
            salaryGridView.RowHeadersWidth = 51;
            salaryGridView.Size = new Size(698, 168);
            salaryGridView.TabIndex = 0;
            salaryGridView.CellContentClick += salaryGridView_CellContentClick;
            // 
            // empAb
            // 
            empAb.Location = new Point(463, 73);
            empAb.Margin = new Padding(3, 4, 3, 4);
            empAb.Name = "empAb";
            empAb.Size = new Size(231, 27);
            empAb.TabIndex = 13;
            // 
            // empName
            // 
            empName.Location = new Point(112, 73);
            empName.Margin = new Padding(3, 4, 3, 4);
            empName.Name = "empName";
            empName.Size = new Size(231, 27);
            empName.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(369, 24);
            label6.Name = "label6";
            label6.Size = new Size(67, 23);
            label6.TabIndex = 9;
            label6.Text = "Present";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(369, 75);
            label7.Name = "label7";
            label7.Size = new Size(74, 23);
            label7.TabIndex = 8;
            label7.Text = "Absence";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10F);
            label8.ForeColor = Color.Black;
            label8.Location = new Point(369, 132);
            label8.Name = "label8";
            label8.Size = new Size(71, 23);
            label8.TabIndex = 7;
            label8.Text = "Excused";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10F);
            label9.ForeColor = Color.Black;
            label9.Location = new Point(369, 180);
            label9.Name = "label9";
            label9.Size = new Size(58, 23);
            label9.TabIndex = 6;
            label9.Text = "Period";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10F);
            label10.ForeColor = Color.Black;
            label10.Location = new Point(369, 235);
            label10.Name = "label10";
            label10.Size = new Size(69, 23);
            label10.TabIndex = 5;
            label10.Text = "Balance";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(14, 129);
            label3.Name = "label3";
            label3.Size = new Size(95, 23);
            label3.TabIndex = 2;
            label3.Text = "Base Salary";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(14, 77);
            label2.Name = "label2";
            label2.Size = new Size(56, 23);
            label2.TabIndex = 1;
            label2.Text = "Name";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(14, 24);
            label1.Name = "label1";
            label1.Size = new Size(30, 23);
            label1.TabIndex = 0;
            label1.Text = "Id ";
            // 
            // panel2
            // 
            panel2.BackColor = Color.Gainsboro;
            panel2.Controls.Add(label12);
            panel2.Controls.Add(salaryGridView);
            panel2.Location = new Point(11, 374);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(720, 227);
            panel2.TabIndex = 5;
            // 
            // empPre
            // 
            empPre.Location = new Point(463, 20);
            empPre.Margin = new Padding(3, 4, 3, 4);
            empPre.Name = "empPre";
            empPre.Size = new Size(231, 27);
            empPre.TabIndex = 12;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Gainsboro;
            panel1.Controls.Add(dateTimePicker1);
            panel1.Controls.Add(empEx);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(EmpId);
            panel1.Controls.Add(empBaseSalary);
            panel1.Controls.Add(Compute);
            panel1.Controls.Add(btn_EmpSave);
            panel1.Controls.Add(empOVTH);
            panel1.Controls.Add(OverTime);
            panel1.Controls.Add(empBonus);
            panel1.Controls.Add(empBalance);
            panel1.Controls.Add(empAb);
            panel1.Controls.Add(empPre);
            panel1.Controls.Add(empName);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(11, 12);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(720, 347);
            panel1.TabIndex = 4;
            // 
            // printPreviewDialog1
            // 
            printPreviewDialog1.AutoScrollMargin = new Size(0, 0);
            printPreviewDialog1.AutoScrollMinSize = new Size(0, 0);
            printPreviewDialog1.ClientSize = new Size(400, 300);
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.Enabled = true;
            printPreviewDialog1.Icon = (Icon)resources.GetObject("printPreviewDialog1.Icon");
            printPreviewDialog1.Name = "printPreviewDialog1";
            printPreviewDialog1.Visible = false;
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // Salary
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Salary";
            Size = new Size(743, 674);
            Load += Salary_Load;
            ((System.ComponentModel.ISupportInitialize)salaryGridView).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label12;
        private DateTimePicker dateTimePicker1;
        private TextBox empEx;
        private Label label4;
        private ComboBox EmpId;
        private TextBox empBaseSalary;
        private Button Compute;
        private Button btn_EmpSave;
        private TextBox empOVTH;
        private Label OverTime;
        private ComboBox empBonus;
        private TextBox empBalance;
        private DataGridView salaryGridView;
        private TextBox empAb;
        private TextBox empName;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label3;
        private Label label2;
        private Label label1;
        private Panel panel2;
        private TextBox empPre;
        private Panel panel1;
        private PrintPreviewDialog printPreviewDialog1;
        private System.Drawing.Printing.PrintDocument printDocument1;
    }
}
