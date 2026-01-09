using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace EmployeePaymentSystem
{
    public partial class Home : UserControl
    {
        SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\L E N O V O\Documents\EmployeeDb.mdf"";Integrated Security=True;Connect Timeout=30;");
        public Home()
        {
            InitializeComponent();
            refresh_dashboard();
        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Home_Load(object sender, EventArgs e)
        {
            conn.Open();
            try
            {
                String query1 = @"SELECT SUM(CAST(Balance AS DECIMAL(18, 2))) FROM Salary";
                String query2 = @"SELECT SUM(CAST(Bonus AS DECIMAL(18, 2))) FROM Salary";
                String query3 = @"SELECT COUNT(EmpId)FROM Employees";
                SqlCommand cmd = new SqlCommand(query1, conn);
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    int latestId = Convert.ToInt32(result);
                    empSalary.Text = latestId.ToString();
                }
                SqlCommand cmd2 = new SqlCommand(query2, conn);
                object result2 = cmd2.ExecuteScalar();
                if (result2 != null && result2 != DBNull.Value)
                {
                    int latestId = Convert.ToInt32(result2);
                    empBonus.Text = latestId.ToString();
                }
                SqlCommand cmd3 = new SqlCommand(query3, conn);
                object result3 = cmd3.ExecuteScalar();
                if (result3 != null && result3 != DBNull.Value)
                {
                    int latestId = Convert.ToInt32(result3);
                    empCount.Text = latestId.ToString();
                }

            }
            catch (SqlException ex)
            {
                // Handle exception
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
            finally
            {
                conn.Close();
            }
        }

        private void refresh_dashboard()
        {

            
            conn.Open();
            try
            {
                String query1 = @"SELECT SUM(CAST(Balance AS DECIMAL(18, 2))) FROM Salary";
                String query2 = @"SELECT SUM(CAST(Bonus AS DECIMAL(18, 2))) FROM Salary";
                String query3 = @"SELECT COUNT(EmpId)FROM Employees";
                SqlCommand cmd = new SqlCommand(query1, conn);
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    int latestId = Convert.ToInt32(result);
                    empSalary.Text = latestId.ToString();
                }
                SqlCommand cmd2 = new SqlCommand(query2, conn);
                object result2 = cmd2.ExecuteScalar();
                if (result2 != null && result2 != DBNull.Value)
                {
                    int latestId = Convert.ToInt32(result2);
                    empBonus.Text = latestId.ToString();
                }
                SqlCommand cmd3 = new SqlCommand(query3, conn);
                object result3 = cmd3.ExecuteScalar();
                if (result3 != null && result3 != DBNull.Value)
                {
                    int latestId = Convert.ToInt32(result3);
                    empCount.Text = latestId.ToString();
                }

            }
            catch (SqlException ex)
            {
                // Handle exception
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
            finally
            {
                conn.Close();
            }
        }

    }


}
