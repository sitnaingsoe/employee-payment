using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace EmployeePaymentSystem
{
    public partial class Employee : UserControl
    {
        SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\L E N O V O\Documents\EmployeeDb.mdf"";Integrated Security=True;Connect Timeout=30;");

        public Employee()
        {
            InitializeComponent();
            DisplayEmployeeData();  // Renamed method
            Clear();
        }

        private void DisplayEmployeeData()  // Renamed from showEmployee()
        {
            string str = "Select * from Employees";
            SqlDataAdapter sqlData = new SqlDataAdapter(str, conn);
            DataSet ds = new DataSet();
            sqlData.Fill(ds);
            dgvEmployee.DataSource = ds.Tables[0];
        }

        private void Clear()
        {
            empId.Text = "";
            empName.Text = "";
            dtpEmpDob.Text = "";
            comEmpGender.Text = "";
            dtpEmpJoinDate.Text = "";
            comEmpEducation.Text = "";
            empPosition.Text = "";
            comEmpDepartment.Text = "";
            empBaseSalary.Text = "";
            empContact.Text = "";
            empAddress.Text = "";
        }

        private void btn_EmpSave_Click(object sender, EventArgs e)
        {
            if (empId.Text == "" || empName.Text == "" || comEmpGender.SelectedIndex == -1 || comEmpEducation.SelectedIndex == -1 || empPosition.Text == ""
                || comEmpDepartment.SelectedIndex == -1 || empBaseSalary.Text == "" || empContact.Text == "" || empAddress.Text == "")
            {
                MessageBox.Show("Please Fill All Blank Fields",
                    "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                conn.Open();
                string query = "Insert into Employees(empId,empName,empDob,empGender,empJoinDate,empEducation,empPosition,empDepartment,empBaseSalary,empContact,empAddress)"
                                + "values(@empId,@empName,@empDob,@empGender,@empJoinDate,@empEducation,@empPosition,@empDepartment,@empBaseSalary,@empContact,@empAddress)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@empId", int.Parse(empId.Text));
                cmd.Parameters.AddWithValue("@empName", empName.Text);
                cmd.Parameters.AddWithValue("@empDob", dtpEmpDob.Value.Date);
                cmd.Parameters.AddWithValue("@empGender", comEmpGender.Text);
                cmd.Parameters.AddWithValue("@empJoinDate", dtpEmpJoinDate.Value.Date);
                cmd.Parameters.AddWithValue("@empEducation", comEmpEducation.Text);
                cmd.Parameters.AddWithValue("@empPosition", empPosition.Text);
                cmd.Parameters.AddWithValue("@empDepartment", comEmpDepartment.Text);
                cmd.Parameters.AddWithValue("@empBaseSalary", int.Parse(empBaseSalary.Text));
                cmd.Parameters.AddWithValue("@empContact", empContact.Text);
                cmd.Parameters.AddWithValue("@empAddress", empAddress.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Inserted information");
                conn.Close();
                DisplayEmployeeData();  // Refresh the data grid after inserting
                Clear();
            }
        }

        int Key = 0;
        private void dgvEmployee_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvEmployee.Rows[e.RowIndex];
                empId.Text = row.Cells[0].Value.ToString();
                empName.Text = row.Cells[1].Value.ToString();
                dtpEmpDob.Text = row.Cells[2].Value.ToString();
                comEmpGender.Text = row.Cells[3].Value.ToString();
                dtpEmpJoinDate.Text = row.Cells[4].Value.ToString();
                comEmpEducation.Text = row.Cells[5].Value.ToString();
                empPosition.Text = row.Cells[6].Value.ToString();
                comEmpDepartment.Text = row.Cells[7].Value.ToString();
                empBaseSalary.Text = row.Cells[8].Value.ToString();
                empContact.Text = row.Cells[9].Value.ToString();
                empAddress.Text = row.Cells[10].Value.ToString();

                if (empId.Text == "")
                {
                    Key = 0;
                }
                else
                {
                    Key = Convert.ToInt32(row.Cells[0].Value.ToString());
                }
            }
        }

        private void btn_EmpEdit_Click(object sender, EventArgs e)
        {
            if (empId.Text == "" || empName.Text == "" || comEmpGender.SelectedIndex == -1 || comEmpEducation.SelectedIndex == -1 || empPosition.Text == ""
                || comEmpDepartment.SelectedIndex == -1 || empBaseSalary.Text == "" || empContact.Text == "" || empAddress.Text == "")
            {
                MessageBox.Show("Please Fill All Blank Fields",
                    "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                conn.Open();
                string query = "Update Employees set empId=@empId,empName=@empName,empDob=@empDob,empGender=@empGender,empJoinDate=@empJoinDate,empEducation=@empEducation," +
                    "empPosition=@empPosition,empDepartment=@empDepartment,empBaseSalary=@empBaseSalary,empContact=@empContact,empAddress=@empAddress where empId=@empKey";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@empId", int.Parse(empId.Text));
                cmd.Parameters.AddWithValue("@empName", empName.Text);
                cmd.Parameters.AddWithValue("@empDob", dtpEmpDob.Value.Date);
                cmd.Parameters.AddWithValue("@empGender", comEmpGender.Text);
                cmd.Parameters.AddWithValue("@empJoinDate", dtpEmpJoinDate.Value.Date);
                cmd.Parameters.AddWithValue("@empEducation", comEmpEducation.Text);
                cmd.Parameters.AddWithValue("@empPosition", empPosition.Text);
                cmd.Parameters.AddWithValue("@empDepartment", comEmpDepartment.Text);
                cmd.Parameters.AddWithValue("@empBaseSalary", int.Parse(empBaseSalary.Text));
                cmd.Parameters.AddWithValue("@empContact", empContact.Text);
                cmd.Parameters.AddWithValue("@empAddress", empAddress.Text);
                cmd.Parameters.AddWithValue("@empKey", Key);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Updated information");
                conn.Close();
                DisplayEmployeeData();  // Refresh the data grid after updating
                Clear();
            }
        }

        private void btn_EmpDelete_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("Delete from Employees Where empId = @empKey", conn);
            cmd.Parameters.AddWithValue("@empKey", Key);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Deleted information");
            conn.Close();
            DisplayEmployeeData();  // Refresh the data grid after deleting
            Clear();
        }

        private void Employee_Load(object sender, EventArgs e)
        {
            DisplayEmployeeData();  // Load employee data when the form loads
        }
    }
}
