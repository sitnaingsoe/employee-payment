namespace EmployeePaymentSystem
{
    partial class Bonous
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
            dgvBon = new DataGridView();
            panel1 = new Panel();
            label3 = new Label();
            btn_BonDelete = new Button();
            bonAmount = new TextBox();
            btn_BonEdit = new Button();
            label1 = new Label();
            bonName = new TextBox();
            label2 = new Label();
            btn_BonSave = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvBon).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvBon
            // 
            dgvBon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBon.Location = new Point(17, 272);
            dgvBon.Margin = new Padding(3, 4, 3, 4);
            dgvBon.Name = "dgvBon";
            dgvBon.RowHeadersWidth = 51;
            dgvBon.Size = new Size(679, 303);
            dgvBon.TabIndex = 33;
            dgvBon.CellContentClick += dgvBon_CellContentClick;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Gainsboro;
            panel1.Controls.Add(dgvBon);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(btn_BonDelete);
            panel1.Controls.Add(bonAmount);
            panel1.Controls.Add(btn_BonEdit);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(bonName);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(btn_BonSave);
            panel1.Location = new Point(16, 11);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(711, 591);
            panel1.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(259, 33);
            label3.Name = "label3";
            label3.Size = new Size(183, 32);
            label3.TabIndex = 32;
            label3.Text = "Bonus Payment";
            // 
            // btn_BonDelete
            // 
            btn_BonDelete.BackColor = Color.DarkSlateBlue;
            btn_BonDelete.FlatAppearance.BorderSize = 0;
            btn_BonDelete.FlatStyle = FlatStyle.Flat;
            btn_BonDelete.Font = new Font("Segoe UI", 10.5F);
            btn_BonDelete.ForeColor = Color.WhiteSmoke;
            btn_BonDelete.Location = new Point(469, 200);
            btn_BonDelete.Margin = new Padding(3, 4, 3, 4);
            btn_BonDelete.Name = "btn_BonDelete";
            btn_BonDelete.Size = new Size(91, 40);
            btn_BonDelete.TabIndex = 31;
            btn_BonDelete.Text = "Delete";
            btn_BonDelete.UseVisualStyleBackColor = false;
            btn_BonDelete.Click += btn_BonDelete_Click;
            // 
            // bonAmount
            // 
            bonAmount.Location = new Point(449, 125);
            bonAmount.Margin = new Padding(3, 4, 3, 4);
            bonAmount.Name = "bonAmount";
            bonAmount.Size = new Size(231, 27);
            bonAmount.TabIndex = 31;
            // 
            // btn_BonEdit
            // 
            btn_BonEdit.BackColor = Color.DarkSlateBlue;
            btn_BonEdit.FlatAppearance.BorderSize = 0;
            btn_BonEdit.FlatStyle = FlatStyle.Flat;
            btn_BonEdit.Font = new Font("Segoe UI", 10.5F);
            btn_BonEdit.ForeColor = Color.WhiteSmoke;
            btn_BonEdit.Location = new Point(320, 200);
            btn_BonEdit.Margin = new Padding(3, 4, 3, 4);
            btn_BonEdit.Name = "btn_BonEdit";
            btn_BonEdit.Size = new Size(91, 40);
            btn_BonEdit.TabIndex = 30;
            btn_BonEdit.Text = "Edit";
            btn_BonEdit.UseVisualStyleBackColor = false;
            btn_BonEdit.Click += btn_BonEdit_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(368, 128);
            label1.Name = "label1";
            label1.Size = new Size(72, 23);
            label1.TabIndex = 30;
            label1.Text = "Amount";
            // 
            // bonName
            // 
            bonName.Location = new Point(106, 125);
            bonName.Margin = new Padding(3, 4, 3, 4);
            bonName.Name = "bonName";
            bonName.Size = new Size(231, 27);
            bonName.TabIndex = 13;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(30, 128);
            label2.Name = "label2";
            label2.Size = new Size(56, 23);
            label2.TabIndex = 12;
            label2.Text = "Name";
            // 
            // btn_BonSave
            // 
            btn_BonSave.BackColor = Color.DarkSlateBlue;
            btn_BonSave.FlatAppearance.BorderSize = 0;
            btn_BonSave.FlatStyle = FlatStyle.Flat;
            btn_BonSave.Font = new Font("Segoe UI", 10.5F);
            btn_BonSave.ForeColor = Color.WhiteSmoke;
            btn_BonSave.Location = new Point(171, 200);
            btn_BonSave.Margin = new Padding(3, 4, 3, 4);
            btn_BonSave.Name = "btn_BonSave";
            btn_BonSave.Size = new Size(91, 40);
            btn_BonSave.TabIndex = 29;
            btn_BonSave.Text = "Save";
            btn_BonSave.UseVisualStyleBackColor = false;
            btn_BonSave.Click += btn_BonSave_Click;
            // 
            // Bonous
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "Bonous";
            Size = new Size(743, 613);
            ((System.ComponentModel.ISupportInitialize)dgvBon).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvBon;
        private Panel panel1;
        private Label label3;
        private Button btn_BonDelete;
        private TextBox bonAmount;
        private Button btn_BonEdit;
        private Label label1;
        private TextBox bonName;
        private Label label2;
        private Button btn_BonSave;
    }
}
