using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeePaymentSystem
{
    public partial class MainForm : Form 
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            ReloadMainForm();
            home1.BringToFront();
            
        }

        private void btnEmployee_Click(object sender, EventArgs e)
        {
            ReloadMainForm();
            employee1.BringToFront();
        }

        private void btnAttendance_Click(object sender, EventArgs e)
        {
            ReloadMainForm();
            attendance1.Update();
            attendance1.BringToFront();
        }

        private void btnBonus_Click(object sender, EventArgs e)
        {
            ReloadMainForm();
            bonous1.BringToFront();
        }

        private void btnSalary_Click(object sender, EventArgs e)
        {
            ReloadMainForm();
            salary1.BringToFront();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            DialogResult check = MessageBox.Show("Are you sure, you want to logout?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (check == DialogResult.Yes)
            {
                Login loginForm = new Login();
                loginForm.Show();
                this.Hide();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        // Method to reload or refresh the main form
        private void ReloadMainForm()
        {
            // Refresh the form to update any visual elements
            this.Refresh();
        }
    }
}
