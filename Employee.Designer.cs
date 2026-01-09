namespace EmployeePaymentSystem
{
    partial class Employee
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
            panel2 = new Panel();
            label12 = new Label();
            dgvEmployee = new DataGridView();
            comEmpEducation = new ComboBox();
            comEmpGender = new ComboBox();
            btn_EmpDelete = new Button();
            btn_EmpEdit = new Button();
            btn_EmpSave = new Button();
            empAddress = new TextBox();
            label11 = new Label();
            dtpEmpJoinDate = new DateTimePicker();
            dtpEmpDob = new DateTimePicker();
            comEmpDepartment = new ComboBox();
            empContact = new TextBox();
            empBaseSalary = new TextBox();
            empPosition = new TextBox();
            panel1 = new Panel();
            empName = new TextBox();
            empId = new TextBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmployee).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BackColor = Color.Gainsboro;
            panel2.Controls.Add(label12);
            panel2.Controls.Add(dgvEmployee);
            panel2.Location = new Point(11, 374);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(720, 227);
            panel2.TabIndex = 3;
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
            // dgvEmployee
            // 
            dgvEmployee.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmployee.Location = new Point(11, 45);
            dgvEmployee.Margin = new Padding(3, 4, 3, 4);
            dgvEmployee.Name = "dgvEmployee";
            dgvEmployee.RowHeadersWidth = 51;
            dgvEmployee.Size = new Size(698, 168);
            dgvEmployee.TabIndex = 0;
            dgvEmployee.CellContentClick += dgvEmployee_CellContentClick;
            // 
            // comEmpEducation
            // 
            comEmpEducation.FormattingEnabled = true;
            comEmpEducation.Items.AddRange(new object[] { "BA English", "BA.Physics", "BA.Tech", "B.C.Sc", "B.C.Tech" });
            comEmpEducation.Location = new Point(469, 20);
            comEmpEducation.Margin = new Padding(3, 4, 3, 4);
            comEmpEducation.Name = "comEmpEducation";
            comEmpEducation.Size = new Size(231, 28);
            comEmpEducation.TabIndex = 27;
            // 
            // comEmpGender
            // 
            comEmpGender.FormattingEnabled = true;
            comEmpGender.Items.AddRange(new object[] { "Male", "Female" });
            comEmpGender.Location = new Point(112, 175);
            comEmpGender.Margin = new Padding(3, 4, 3, 4);
            comEmpGender.Name = "comEmpGender";
            comEmpGender.Size = new Size(231, 28);
            comEmpGender.TabIndex = 26;
            // 
            // btn_EmpDelete
            // 
            btn_EmpDelete.BackColor = Color.DarkSlateBlue;
            btn_EmpDelete.FlatAppearance.BorderSize = 0;
            btn_EmpDelete.FlatStyle = FlatStyle.Flat;
            btn_EmpDelete.Font = new Font("Segoe UI", 10.5F);
            btn_EmpDelete.ForeColor = Color.WhiteSmoke;
            btn_EmpDelete.Location = new Point(621, 287);
            btn_EmpDelete.Margin = new Padding(3, 4, 3, 4);
            btn_EmpDelete.Name = "btn_EmpDelete";
            btn_EmpDelete.Size = new Size(91, 40);
            btn_EmpDelete.TabIndex = 25;
            btn_EmpDelete.Text = "Delete";
            btn_EmpDelete.UseVisualStyleBackColor = false;
            btn_EmpDelete.Click += btn_EmpDelete_Click;
            // 
            // btn_EmpEdit
            // 
            btn_EmpEdit.BackColor = Color.DarkSlateBlue;
            btn_EmpEdit.FlatAppearance.BorderSize = 0;
            btn_EmpEdit.FlatStyle = FlatStyle.Flat;
            btn_EmpEdit.Font = new Font("Segoe UI", 10.5F);
            btn_EmpEdit.ForeColor = Color.WhiteSmoke;
            btn_EmpEdit.Location = new Point(495, 287);
            btn_EmpEdit.Margin = new Padding(3, 4, 3, 4);
            btn_EmpEdit.Name = "btn_EmpEdit";
            btn_EmpEdit.Size = new Size(91, 40);
            btn_EmpEdit.TabIndex = 24;
            btn_EmpEdit.Text = "Edit";
            btn_EmpEdit.UseVisualStyleBackColor = false;
            btn_EmpEdit.Click += btn_EmpEdit_Click;
            // 
            // btn_EmpSave
            // 
            btn_EmpSave.BackColor = Color.DarkSlateBlue;
            btn_EmpSave.FlatAppearance.BorderSize = 0;
            btn_EmpSave.FlatStyle = FlatStyle.Flat;
            btn_EmpSave.Font = new Font("Segoe UI", 10.5F);
            btn_EmpSave.ForeColor = Color.WhiteSmoke;
            btn_EmpSave.Location = new Point(369, 287);
            btn_EmpSave.Margin = new Padding(3, 4, 3, 4);
            btn_EmpSave.Name = "btn_EmpSave";
            btn_EmpSave.Size = new Size(91, 40);
            btn_EmpSave.TabIndex = 23;
            btn_EmpSave.Text = "Save";
            btn_EmpSave.UseVisualStyleBackColor = false;
            btn_EmpSave.Click += btn_EmpSave_Click;
            // 
            // empAddress
            // 
            empAddress.Location = new Point(112, 287);
            empAddress.Margin = new Padding(3, 4, 3, 4);
            empAddress.Name = "empAddress";
            empAddress.Size = new Size(231, 27);
            empAddress.TabIndex = 22;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10F);
            label11.ForeColor = Color.Black;
            label11.Location = new Point(14, 291);
            label11.Name = "label11";
            label11.Size = new Size(70, 23);
            label11.TabIndex = 21;
            label11.Text = "Address";
            // 
            // dtpEmpJoinDate
            // 
            dtpEmpJoinDate.Location = new Point(112, 233);
            dtpEmpJoinDate.Margin = new Padding(3, 4, 3, 4);
            dtpEmpJoinDate.Name = "dtpEmpJoinDate";
            dtpEmpJoinDate.Size = new Size(231, 27);
            dtpEmpJoinDate.TabIndex = 20;
            // 
            // dtpEmpDob
            // 
            dtpEmpDob.Location = new Point(112, 127);
            dtpEmpDob.Margin = new Padding(3, 4, 3, 4);
            dtpEmpDob.Name = "dtpEmpDob";
            dtpEmpDob.Size = new Size(231, 27);
            dtpEmpDob.TabIndex = 19;
            // 
            // comEmpDepartment
            // 
            comEmpDepartment.FormattingEnabled = true;
            comEmpDepartment.Items.AddRange(new object[] { "DTP", "Graphics", "CW", "Buzai", "" });
            comEmpDepartment.Location = new Point(469, 127);
            comEmpDepartment.Margin = new Padding(3, 4, 3, 4);
            comEmpDepartment.Name = "comEmpDepartment";
            comEmpDepartment.Size = new Size(231, 28);
            comEmpDepartment.TabIndex = 18;
            // 
            // empContact
            // 
            empContact.Location = new Point(469, 233);
            empContact.Margin = new Padding(3, 4, 3, 4);
            empContact.Name = "empContact";
            empContact.Size = new Size(231, 27);
            empContact.TabIndex = 17;
            // 
            // empBaseSalary
            // 
            empBaseSalary.Location = new Point(469, 180);
            empBaseSalary.Margin = new Padding(3, 4, 3, 4);
            empBaseSalary.Name = "empBaseSalary";
            empBaseSalary.Size = new Size(231, 27);
            empBaseSalary.TabIndex = 16;
            // 
            // empPosition
            // 
            empPosition.Location = new Point(469, 73);
            empPosition.Margin = new Padding(3, 4, 3, 4);
            empPosition.Name = "empPosition";
            empPosition.Size = new Size(231, 27);
            empPosition.TabIndex = 13;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Gainsboro;
            panel1.Controls.Add(comEmpEducation);
            panel1.Controls.Add(comEmpGender);
            panel1.Controls.Add(btn_EmpDelete);
            panel1.Controls.Add(btn_EmpEdit);
            panel1.Controls.Add(btn_EmpSave);
            panel1.Controls.Add(empAddress);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(dtpEmpJoinDate);
            panel1.Controls.Add(dtpEmpDob);
            panel1.Controls.Add(comEmpDepartment);
            panel1.Controls.Add(empContact);
            panel1.Controls.Add(empBaseSalary);
            panel1.Controls.Add(empPosition);
            panel1.Controls.Add(empName);
            panel1.Controls.Add(empId);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(11, 12);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(720, 347);
            panel1.TabIndex = 2;
            // 
            // empName
            // 
            empName.Location = new Point(112, 73);
            empName.Margin = new Padding(3, 4, 3, 4);
            empName.Name = "empName";
            empName.Size = new Size(231, 27);
            empName.TabIndex = 11;
            // 
            // empId
            // 
            empId.Location = new Point(112, 20);
            empId.Margin = new Padding(3, 4, 3, 4);
            empId.Name = "empId";
            empId.Size = new Size(231, 27);
            empId.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(369, 24);
            label6.Name = "label6";
            label6.Size = new Size(86, 23);
            label6.TabIndex = 9;
            label6.Text = "Education";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(369, 75);
            label7.Name = "label7";
            label7.Size = new Size(70, 23);
            label7.TabIndex = 8;
            label7.Text = "Position";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10F);
            label8.ForeColor = Color.Black;
            label8.Location = new Point(369, 132);
            label8.Name = "label8";
            label8.Size = new Size(102, 23);
            label8.TabIndex = 7;
            label8.Text = "Department";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10F);
            label9.ForeColor = Color.Black;
            label9.Location = new Point(369, 180);
            label9.Name = "label9";
            label9.Size = new Size(95, 23);
            label9.TabIndex = 6;
            label9.Text = "Base Salary";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10F);
            label10.ForeColor = Color.Black;
            label10.Location = new Point(369, 235);
            label10.Name = "label10";
            label10.Size = new Size(70, 23);
            label10.TabIndex = 5;
            label10.Text = "Contact";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(14, 235);
            label5.Name = "label5";
            label5.Size = new Size(81, 23);
            label5.TabIndex = 4;
            label5.Text = "Join Date";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(14, 180);
            label4.Name = "label4";
            label4.Size = new Size(66, 23);
            label4.TabIndex = 3;
            label4.Text = "Gender";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(14, 129);
            label3.Name = "label3";
            label3.Size = new Size(100, 23);
            label3.TabIndex = 2;
            label3.Text = "DateOfBirth";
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
            // Employee
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Employee";
            Size = new Size(743, 613);
            Load += Employee_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmployee).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel2;
        private Label label12;
        private DataGridView dgvEmployee;
        private ComboBox comEmpEducation;
        private ComboBox comEmpGender;
        private Button btn_EmpDelete;
        private Button btn_EmpEdit;
        private Button btn_EmpSave;
        private TextBox empAddress;
        private Label label11;
        private DateTimePicker dtpEmpJoinDate;
        private DateTimePicker dtpEmpDob;
        private ComboBox comEmpDepartment;
        private TextBox empContact;
        private TextBox empBaseSalary;
        private TextBox empPosition;
        private Panel panel1;
        private TextBox empName;
        private TextBox empId;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}
