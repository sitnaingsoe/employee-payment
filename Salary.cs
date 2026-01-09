using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeePaymentSystem
{
    public partial class Salary : UserControl
    {
        SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\L E N O V O\Documents\EmployeeDb.mdf"";Integrated Security=True;Connect Timeout=30;");
        public Salary()
        {
            InitializeComponent();
            showSalaryList();
            GetEmployee();
            GetBonus();
        }
        private void showSalaryList()
        {

            string str = "Select * from Salary";
            SqlDataAdapter sqlData = new SqlDataAdapter(str, conn);
            DataSet ds = new DataSet();
            sqlData.Fill(ds);
            salaryGridView.DataSource = ds.Tables[0];

        }
        private void Clear()
        {
            empName.Text = "";
            empBaseSalary.Text = "";
            empBonus.Text = "";
            empOVTH.Text = "";
            empPre.Text = "";
            empAb.Text = "";
            empEx.Text = "";
            dateTimePicker1.Text = "";
            empBalance.Text = "";
        }

        public class Employee
        {
            public int EmpId { get; set; }
            public string Name { get; set; }
            // Add other properties as needed
        }

        private void GetEmployee()
        {

            conn.Open();
            SqlCommand cmd = new SqlCommand("select * from Employees", conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("EmpId", typeof(int));
            dt.Clear();
            dt.Load(rdr);
            EmpId.ValueMember = "EmpId";
            EmpId.DataSource = dt;
            conn.Close();
        }

        private void GetBonus()
        {

            conn.Open();
            // Select the relevant columns 
            SqlCommand cmd = new SqlCommand("SELECT * FROM BonusTbl", conn);
            SqlDataReader rdr = cmd.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(rdr);

            // Assign the ValueMember and DisplayMember to the ComboBox
            empBonus.ValueMember = "BonusId";  // This will be the value associated with each item
            empBonus.DisplayMember = "bonusName";  // This will be the text displayed in the ComboBox
            empBonus.DataSource = dt;
            conn.Close();
        }
        String HRR;
        private void EmployeeDetail()
        {

            conn.Open();
            string query = @"SELECT * FROM Employees INNER JOIN Attendance ON Employees.EmpId = Attendance.EmpId WHERE Employees.EmpId = @EmpId";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@EmpId", EmpId.SelectedValue.ToString());
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                empName.Text = dr["EmpName"].ToString();
                empBaseSalary.Text = dr["EmpBaseSalary"].ToString();
                dateTimePicker1.Text = dr["Period"].ToString();
                empOVTH.Text = dr["OverTime"].ToString();
                empPre.Text = dr["Present"].ToString();
                empAb.Text = dr["Absence"].ToString();
                empEx.Text = dr["Excused"].ToString();
                HRR = dr["HourlyRate"].ToString();
            }
            conn.Close();
        }
        String Bouns;
        double GrdTot = 0;
        int DailyBase = 0, Total = 0, Pres = 0, Abs = 0, Exc = 0;

        private void BonusAmount()
        {

            conn.Open();

            SqlCommand cmd = new SqlCommand("SELECT * FROM BonusTbl where BonusId =@BonusId", conn);
            cmd.Parameters.AddWithValue("@BonusId", empBonus.SelectedValue.ToString());
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                Bouns = dr["bonusAmount"].ToString();

            }
            conn.Close();
        }

        private void Salary_Load(object sender, EventArgs e)
        {
            showSalaryList();
        }

        private void EmpId_SelectionChangeCommitted(object sender, EventArgs e)
        {   
            this.Refresh();
            EmployeeDetail();
        }

        private void Compute_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(empBaseSalary.Text) || empBonus.SelectedValue == null)
            {
                MessageBox.Show("Select the Employee and Bonus.");
                return;
            }

            // Call BonusAmount to set the Bouns value
            BonusAmount();

            if (string.IsNullOrWhiteSpace(Bouns))
            {
                MessageBox.Show("Failed to retrieve the bonus amount. Please try again.");
                return;
            }

            // Trim the text inputs to remove any leading or trailing spaces
            string baseSalaryText = empBaseSalary.Text.Trim();
            string bonusText = Bouns.Trim();

            // Validate that the inputs are numeric
            if (int.TryParse(baseSalaryText, out int baseSalary) && int.TryParse(bonusText, out int bonus))
            {
                Pres = Convert.ToInt32(empPre.Text);
                Abs = Convert.ToInt32(empAb.Text);
                Exc = Convert.ToInt32(empEx.Text);
                int OVTH = Convert.ToInt32(empOVTH.Text);
                // Calculate the daily base salary
                DailyBase = baseSalary / 28;

                // Calculate the total
                Total = (DailyBase * Pres) + ((DailyBase / 2) * Exc) + (OVTH * Convert.ToInt32(HRR));

                // Calculate the tax
              //  double Tax = Total * 0.16;
                //TotTax = Tax;

                // Calculate the final amount
                GrdTot = Total  + bonus;

                // Display the result
                empBalance.Text = "$" + GrdTot.ToString();
            }
            else
            {
                MessageBox.Show("Please enter valid numeric values for Salary and Bonus.");
            }
        }
        private void btn_EmpSave_Click(object sender, EventArgs e)
        {
            conn.Open();
            if (empBonus.SelectedIndex == -1 || empName.Text == "" || empAb.Text == ""
                 || empBonus.Text == "" || empOVTH.Text == "" || empPre.Text == "" || empEx.Text == "" || empBalance.Text == "")
            {
                MessageBox.Show("Please Fill All Blank Fields",
                    "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {

                string query = "INSERT INTO Salary(EmpId, EmpName, BaseSalary, Bonus,Period, Balance)" +
                               "VALUES (@EmpId, @EmpName, @BaseSalary, @Bonus,@Period, @Balance)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@EmpId", (int)EmpId.SelectedValue); // Assuming EmpId is a numeric value
                cmd.Parameters.AddWithValue("@EmpName", empName.Text); // Assuming EmpName is a string
                cmd.Parameters.AddWithValue("@BaseSalary", int.Parse(empBaseSalary.Text)); // Assuming BaseSalary is an integer
                cmd.Parameters.AddWithValue("@Bonus", int.Parse(Bouns)); // Assuming Bonus is an integer
                cmd.Parameters.AddWithValue("@Period", dateTimePicker1.Value); // Assuming Period is a DateTime type
                cmd.Parameters.AddWithValue("@Balance", GrdTot); // Assuming Balance is a string
                cmd.ExecuteNonQuery();
                MessageBox.Show("Inserted information successfully");
                showSalaryList();
                Clear();

            }
            conn.Close();
        }

        private void salaryGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ensure the row is selected when a cell is clicked
            if (e.RowIndex >= 0) // Make sure the row index is valid
            {
                salaryGridView.Rows[e.RowIndex].Selected = true;
            }

            printDocument1.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("pprnm", 500, 800);
            if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            // Check if any row is selected
            if (salaryGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row before printing.", "No Row Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            e.Graphics.DrawString("Third Year CS", new Font("Averia", 12, FontStyle.Bold), Brushes.Red, new Point(160, 25));
            e.Graphics.DrawString("Employee Payment system", new Font("Averia", 10, FontStyle.Bold), Brushes.Blue, new Point(125, 45));

            string salNum = salaryGridView.SelectedRows[0].Cells[0].Value.ToString();
            string empid = salaryGridView.SelectedRows[0].Cells[1].Value.ToString();
            string empName = salaryGridView.SelectedRows[0].Cells[2].Value.ToString();
            string basSal = salaryGridView.SelectedRows[0].Cells[3].Value.ToString();
            string bonous = salaryGridView.SelectedRows[0].Cells[4].Value.ToString();
            string period = salaryGridView.SelectedRows[0].Cells[5].Value.ToString();
            string balance = salaryGridView.SelectedRows[0].Cells[6].Value.ToString();

            e.Graphics.DrawString("Salary Number: " + salNum, new Font("Bellota", 10, FontStyle.Bold), Brushes.Blue, new Point(50, 100));
            e.Graphics.DrawString("Employee Id: " + empid, new Font("Bellota", 10, FontStyle.Bold), Brushes.Blue, new Point(50, 150));
            e.Graphics.DrawString("Employee Name: " + empName, new Font("Bellota", 10, FontStyle.Bold), Brushes.Blue, new Point(250, 150));
            e.Graphics.DrawString("Basic Salary: " + basSal, new Font("Bellota", 10, FontStyle.Bold), Brushes.Blue, new Point(50, 180));
            e.Graphics.DrawString("Bonous: " + bonous, new Font("Bellota", 10, FontStyle.Bold), Brushes.Blue, new Point(50, 210));
            e.Graphics.DrawString("Period: " + period, new Font("Bellota", 10, FontStyle.Bold), Brushes.Blue, new Point(50, 240));
            e.Graphics.DrawString("Balance: " + balance, new Font("Bellota", 10, FontStyle.Bold), Brushes.Blue, new Point(50, 270));

            e.Graphics.DrawString("PowerBy Group-I", new Font("Bellota", 12, FontStyle.Bold), Brushes.Crimson, new Point(150, 420));
            e.Graphics.DrawString("============ Version 1.0 ===========", new Font("Bellota", 12, FontStyle.Bold), Brushes.Crimson, new Point(100, 435));
        }

    }
}
