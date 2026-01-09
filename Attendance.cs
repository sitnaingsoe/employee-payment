using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EmployeePaymentSystem
{
    public partial class Attendance : UserControl
    {
        SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\L E N O V O\Documents\EmployeeDb.mdf"";Integrated Security=True;Connect Timeout=30;");

        public Attendance()
        {
            InitializeComponent();
            LoadAttendanceData();
        }

        private void LoadAttendanceData()
        {
            GetEmployee();    // Loads employee data into the combo box
            EmployeeName();   // Sets the employee name based on the selected ID
            showAttendance(); // Displays the latest attendance data in the grid
        }

        private void showAttendance()
        {
            conn.Open();
            string str = "Select * from Attendance";
            SqlDataAdapter sqlData = new SqlDataAdapter(str, conn);
            DataSet ds = new DataSet();
            sqlData.Fill(ds);
            attGridView.DataSource = ds.Tables[0];
            conn.Close();
        }

        private void Clear()
        {
            attExcused.Text = "";
            attAbsence.Text = "";
            attPresent.Text = "";
            attName.Text = "";
        }
        public class Employee
        {
            public int EmpId { get; set; }
            public string Name { get; set; }
            // Add other properties as needed
        }

        private void GetEmployee()
        {
            List<Employee> employees = new List<Employee>();

            conn.Open();
            SqlCommand cmd = new SqlCommand("SELECT EmpId, EmpName FROM Employees", conn); // Select only required columns
            SqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                Employee emp = new Employee
                {
                    EmpId = rdr.GetInt32(rdr.GetOrdinal("EmpId")),
                    Name = rdr.GetString(rdr.GetOrdinal("EmpName"))
                    // Read other properties as needed
                };
                employees.Add(emp);
            }

            // Assuming EmpId is a ComboBox
            comAttId.DataSource = employees;
            comAttId.DisplayMember = "EmpId"; // Or any property you want to display
            comAttId.ValueMember = "EmpId";

            conn.Close();
        }

        /*  private void GetEmployee()
          {

              SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\L E N O V O\Documents\EmployeeDb.mdf"";Integrated Security=True;Connect Timeout=30;");
              conn.Open();
              SqlCommand cmd = new SqlCommand("SELECT EmpId FROM Employees", conn);
              SqlDataReader rdr = cmd.ExecuteReader();
              DataTable dt = new DataTable();
              dt.Columns.Add("EmpId", typeof(int));
              dt.Load(rdr);
              comAttId.ValueMember = "EmpId";
              comAttId.DataSource = dt;
              conn.Close();
          } */


        private void EmployeeName()
        {
            if (comAttId.SelectedValue != null)
            {
                conn.Open();
                string query = "select * from Employees where EmpId =" + comAttId.SelectedValue.ToString() + "";
                SqlCommand cmd = new SqlCommand(query, conn);
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    attName.Text = dr["EmpName"].ToString();
                }
                conn.Close();
            }
        }

        private void btn_AttSave_Click(object sender, EventArgs e)
        {
            conn.Open();
            if (comAttId.SelectedIndex == -1 || attName.Text == "" || attPresent.Text == ""
                 || attAbsence.Text == "" || attExcused.Text == "")
            {
                MessageBox.Show("Please Fill All Blank Fields",
                "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                string query = "Insert into Attendance(EmpName,Present,Absence,Excused,Period,OverTime,HourlyRate,EmpId)"
                                + "values(@EmpName,@Present,@Absence,@Excused,@Period,@OverTime,@HourlyRate,@EmpId)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EmpName", attName.Text);
                cmd.Parameters.AddWithValue("@Present", int.Parse(attPresent.Text));
                cmd.Parameters.AddWithValue("@Absence", int.Parse(attAbsence.Text)); // Assuming Absence is an integer
                cmd.Parameters.AddWithValue("@Excused", int.Parse(attExcused.Text)); // Assuming Excused is an integer
                cmd.Parameters.AddWithValue("@Period", dtpAttPeriod.Value.Date);
                cmd.Parameters.AddWithValue("@OverTime", int.Parse(attOvertime.Text));
                cmd.Parameters.AddWithValue("@HourlyRate", int.Parse(attHourlyRate.Text)); // Assuming HourlyRate is an integer
                cmd.Parameters.AddWithValue("@EmpId", (int)comAttId.SelectedValue);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Inserted information");
                conn.Close();
                showAttendance(); // Refresh the data grid after inserting
                Clear();
            }
        }

        int Key = 0;
        private void attGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = attGridView.Rows[e.RowIndex];

                attName.Text = row.Cells[1].Value.ToString();
                attPresent.Text = row.Cells[2].Value.ToString();
                attAbsence.Text = row.Cells[3].Value.ToString();
                attExcused.Text = row.Cells[4].Value.ToString();
                dtpAttPeriod.Text = row.Cells[5].Value.ToString();
                attOvertime.Text = row.Cells[6].Value.ToString();
                attHourlyRate.Text = row.Cells[7].Value.ToString();
                if (attName.Text == "")
                {
                    Key = 0;
                }
                else
                {
                    Key = Convert.ToInt32(row.Cells[0].Value.ToString());
                }
            }
        }

        private void btn_AttEdit_Click(object sender, EventArgs e)
        {
            if (comAttId.SelectedIndex == -1 || attName.Text == "" || attPresent.Text == ""
                 || attAbsence.Text == "" || attExcused.Text == "")
            {
                MessageBox.Show("Please Fill All Blank Fields",
                    "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("Update Attendance set EmpName=@EmpName,Present=@Present,Absence=@Absence,Excused=@Excused,Period=@Period,OverTime=@OverTime,HourlyRate=@HourlyRate where AttId=@AttKey", conn);
                cmd.Parameters.AddWithValue("@EmpName", attName.Text);
                cmd.Parameters.AddWithValue("@Present", int.Parse(attPresent.Text));
                cmd.Parameters.AddWithValue("@Absence", int.Parse(attAbsence.Text)); // Assuming Absence is an integer
                cmd.Parameters.AddWithValue("@Excused", int.Parse(attExcused.Text)); // Assuming Excused is an integer
                cmd.Parameters.AddWithValue("@Period", dtpAttPeriod.Value.Date);
                cmd.Parameters.AddWithValue("@OverTime", int.Parse(attOvertime.Text));
                cmd.Parameters.AddWithValue("@HourlyRate", int.Parse(attHourlyRate.Text));
                cmd.Parameters.AddWithValue("@EmpId", (int)comAttId.SelectedValue);
                cmd.Parameters.AddWithValue("@AttKey", Key);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Updated information");
                conn.Close();
                showAttendance(); // Refresh the data grid after updating
                Clear();
            }
        }

        private void btn_AttDelete_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("Delete from Attendance Where AttId = @AttKey", conn);
            cmd.Parameters.AddWithValue("@AttKey", Key);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Deleted information");
            conn.Close();
            showAttendance(); // Refresh the data grid after deleting
            Clear();
        }

        private void comAttId_SelectionChangeCommitted(object sender, EventArgs e)
        {
            EmployeeName(); // Update the employee name when a new ID is selected
        }

        private void Attendance_Load(object sender, EventArgs e)
        {
            LoadAttendanceData();
            GetEmployee();// Ensure the latest data is loaded when the form loads
        }
    }
}
