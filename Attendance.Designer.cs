namespace EmployeePaymentSystem
{
    partial class Attendance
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
            btn_AttDelete = new Button();
            btn_AttEdit = new Button();
            btn_AttSave = new Button();
            dtpAttPeriod = new DateTimePicker();
            comAttId = new ComboBox();
            attExcused = new TextBox();
            attAbsence = new TextBox();
            attName = new TextBox();
            attPresent = new TextBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label2 = new Label();
            label1 = new Label();
            label12 = new Label();
            attGridView = new DataGridView();
            panel2 = new Panel();
            panel1 = new Panel();
            label5 = new Label();
            attHourlyRate = new TextBox();
            label4 = new Label();
            attOvertime = new TextBox();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)attGridView).BeginInit();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btn_AttDelete
            // 
            btn_AttDelete.BackColor = Color.DarkSlateBlue;
            btn_AttDelete.FlatAppearance.BorderSize = 0;
            btn_AttDelete.FlatStyle = FlatStyle.Flat;
            btn_AttDelete.Font = new Font("Segoe UI", 10.5F);
            btn_AttDelete.ForeColor = Color.WhiteSmoke;
            btn_AttDelete.Location = new Point(451, 211);
            btn_AttDelete.Margin = new Padding(3, 4, 3, 4);
            btn_AttDelete.Name = "btn_AttDelete";
            btn_AttDelete.Size = new Size(91, 40);
            btn_AttDelete.TabIndex = 28;
            btn_AttDelete.Text = "Delete";
            btn_AttDelete.UseVisualStyleBackColor = false;
            btn_AttDelete.Click += btn_AttDelete_Click;
            // 
            // btn_AttEdit
            // 
            btn_AttEdit.BackColor = Color.DarkSlateBlue;
            btn_AttEdit.FlatAppearance.BorderSize = 0;
            btn_AttEdit.FlatStyle = FlatStyle.Flat;
            btn_AttEdit.Font = new Font("Segoe UI", 10.5F);
            btn_AttEdit.ForeColor = Color.WhiteSmoke;
            btn_AttEdit.Location = new Point(319, 211);
            btn_AttEdit.Margin = new Padding(3, 4, 3, 4);
            btn_AttEdit.Name = "btn_AttEdit";
            btn_AttEdit.Size = new Size(91, 40);
            btn_AttEdit.TabIndex = 27;
            btn_AttEdit.Text = "Edit";
            btn_AttEdit.UseVisualStyleBackColor = false;
            btn_AttEdit.Click += btn_AttEdit_Click;
            // 
            // btn_AttSave
            // 
            btn_AttSave.BackColor = Color.DarkSlateBlue;
            btn_AttSave.FlatAppearance.BorderSize = 0;
            btn_AttSave.FlatStyle = FlatStyle.Flat;
            btn_AttSave.Font = new Font("Segoe UI", 10.5F);
            btn_AttSave.ForeColor = Color.WhiteSmoke;
            btn_AttSave.Location = new Point(183, 211);
            btn_AttSave.Margin = new Padding(3, 4, 3, 4);
            btn_AttSave.Name = "btn_AttSave";
            btn_AttSave.Size = new Size(91, 40);
            btn_AttSave.TabIndex = 26;
            btn_AttSave.Text = "Save";
            btn_AttSave.UseVisualStyleBackColor = false;
            btn_AttSave.Click += btn_AttSave_Click;
            // 
            // dtpAttPeriod
            // 
            dtpAttPeriod.Location = new Point(454, 141);
            dtpAttPeriod.Margin = new Padding(3, 4, 3, 4);
            dtpAttPeriod.Name = "dtpAttPeriod";
            dtpAttPeriod.Size = new Size(231, 27);
            dtpAttPeriod.TabIndex = 19;
            // 
            // comAttId
            // 
            comAttId.FormattingEnabled = true;
            comAttId.Location = new Point(88, 35);
            comAttId.Margin = new Padding(3, 4, 3, 4);
            comAttId.Name = "comAttId";
            comAttId.Size = new Size(231, 28);
            comAttId.TabIndex = 18;
            comAttId.SelectionChangeCommitted += comAttId_SelectionChangeCommitted;
            // 
            // attExcused
            // 
            attExcused.Location = new Point(451, 88);
            attExcused.Margin = new Padding(3, 4, 3, 4);
            attExcused.Name = "attExcused";
            attExcused.Size = new Size(231, 27);
            attExcused.TabIndex = 13;
            // 
            // attAbsence
            // 
            attAbsence.Location = new Point(451, 35);
            attAbsence.Margin = new Padding(3, 4, 3, 4);
            attAbsence.Name = "attAbsence";
            attAbsence.Size = new Size(231, 27);
            attAbsence.TabIndex = 12;
            // 
            // attName
            // 
            attName.Location = new Point(88, 85);
            attName.Margin = new Padding(3, 4, 3, 4);
            attName.Name = "attName";
            attName.Size = new Size(231, 27);
            attName.TabIndex = 11;
            // 
            // attPresent
            // 
            attPresent.Location = new Point(88, 130);
            attPresent.Margin = new Padding(3, 4, 3, 4);
            attPresent.Name = "attPresent";
            attPresent.Size = new Size(231, 27);
            attPresent.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(352, 36);
            label6.Name = "label6";
            label6.Size = new Size(74, 23);
            label6.TabIndex = 9;
            label6.Text = "Absence";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(352, 89);
            label7.Name = "label7";
            label7.Size = new Size(71, 23);
            label7.TabIndex = 8;
            label7.Text = "Excused";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10F);
            label8.ForeColor = Color.Black;
            label8.Location = new Point(352, 143);
            label8.Name = "label8";
            label8.Size = new Size(58, 23);
            label8.TabIndex = 7;
            label8.Text = "Period";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(14, 85);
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
            label1.Location = new Point(14, 36);
            label1.Name = "label1";
            label1.Size = new Size(30, 23);
            label1.TabIndex = 0;
            label1.Text = "Id ";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 11F);
            label12.ForeColor = Color.Black;
            label12.Location = new Point(6, 9);
            label12.Name = "label12";
            label12.Size = new Size(212, 25);
            label12.TabIndex = 1;
            label12.Text = "Attendance Information";
            // 
            // attGridView
            // 
            attGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            attGridView.Location = new Point(11, 45);
            attGridView.Margin = new Padding(3, 4, 3, 4);
            attGridView.Name = "attGridView";
            attGridView.RowHeadersWidth = 51;
            attGridView.Size = new Size(698, 240);
            attGridView.TabIndex = 0;
            attGridView.CellContentClick += attGridView_CellContentClick;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Gainsboro;
            panel2.Controls.Add(label12);
            panel2.Controls.Add(attGridView);
            panel2.Location = new Point(11, 298);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(720, 300);
            panel2.TabIndex = 5;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Gainsboro;
            panel1.Controls.Add(label5);
            panel1.Controls.Add(attHourlyRate);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(attOvertime);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(btn_AttDelete);
            panel1.Controls.Add(btn_AttEdit);
            panel1.Controls.Add(btn_AttSave);
            panel1.Controls.Add(dtpAttPeriod);
            panel1.Controls.Add(comAttId);
            panel1.Controls.Add(attExcused);
            panel1.Controls.Add(attAbsence);
            panel1.Controls.Add(attName);
            panel1.Controls.Add(attPresent);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(11, 14);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(720, 265);
            panel1.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(351, 180);
            label5.Name = "label5";
            label5.Size = new Size(94, 23);
            label5.TabIndex = 33;
            label5.Text = "HourlyRate";
            // 
            // attHourlyRate
            // 
            attHourlyRate.Location = new Point(451, 176);
            attHourlyRate.Margin = new Padding(3, 4, 3, 4);
            attHourlyRate.Name = "attHourlyRate";
            attHourlyRate.Size = new Size(231, 27);
            attHourlyRate.TabIndex = 32;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(6, 176);
            label4.Name = "label4";
            label4.Size = new Size(80, 23);
            label4.TabIndex = 31;
            label4.Text = "Overtime";
            // 
            // attOvertime
            // 
            attOvertime.Location = new Point(88, 176);
            attOvertime.Margin = new Padding(3, 4, 3, 4);
            attOvertime.Name = "attOvertime";
            attOvertime.Size = new Size(231, 27);
            attOvertime.TabIndex = 30;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(11, 130);
            label3.Name = "label3";
            label3.Size = new Size(67, 23);
            label3.TabIndex = 29;
            label3.Text = "Present";
            // 
            // Attendance
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Attendance";
            Size = new Size(743, 613);
            Load += Attendance_Load;
            ((System.ComponentModel.ISupportInitialize)attGridView).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button btn_AttDelete;
        private Button btn_AttEdit;
        private Button btn_AttSave;
        private DateTimePicker dtpAttPeriod;
        private ComboBox comAttId;
        private TextBox attExcused;
        private TextBox attAbsence;
        private TextBox attName;
        private TextBox attPresent;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label2;
        private Label label1;
        private Label label12;
        private DataGridView attGridView;
        private Panel panel2;
        private Panel panel1;
        private TextBox attOvertime;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox attHourlyRate;
    }
}
