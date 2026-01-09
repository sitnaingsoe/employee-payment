using System.Data.SqlClient;
using System.Data;

namespace EmployeePaymentSystem
{

    public partial class Login : Form
    {
        SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\L E N O V O\Documents\EmployeeDb.mdf"";Integrated Security=True;Connect Timeout=30;");
        public Login()
        {
            InitializeComponent();
        }
        private void MainForm()
        {
            MainForm form2 = new MainForm();
            form2.Show();
            this.Hide();
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (loginName.Text == "" || loginPassword.Text == "")
            {
                MessageBox.Show("Please Fill All Blank Fields",
                    "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                    string query = "SELECT * FROM Admin WHERE userName = @userName AND password = @password";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@userName", loginName.Text.Trim());
                    cmd.Parameters.AddWithValue("@password", loginPassword.Text.Trim());
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count >= 1)
                    {
                        MessageBox.Show("Login Sucessfully",
                                        "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        MainForm();
                    }
                    else
                    {
                        MessageBox.Show("Incorrect UserName and Password",
                                        "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        conn.Close();
                    }

                }

            }
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void showPassword_CheckedChanged(object sender, EventArgs e)
        {
            loginPassword.PasswordChar = showPassword.Checked ? '\0': '*';
        }
    }
}
