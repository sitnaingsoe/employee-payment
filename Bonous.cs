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

namespace EmployeePaymentSystem
{
    public partial class Bonous : UserControl
    {
        SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\L E N O V O\Documents\EmployeeDb.mdf"";Integrated Security=True;Connect Timeout=30;");
        public Bonous()
        {
            InitializeComponent();

            showBonus();
            Clear();
        }

        private void showBonus()
        {
            conn.Open();
            string str = "Select * from BonusTbl";
            SqlDataAdapter sqlData = new SqlDataAdapter(str, conn);
            DataSet ds = new DataSet();
            sqlData.Fill(ds);
            dgvBon.DataSource = ds.Tables[0];
            conn.Close();
        }

        private void Clear()
        {
            bonName.Text = "";
            bonAmount.Text = "";
        }

        private void btn_BonSave_Click(object sender, EventArgs e)
        {
            if (bonName.Text == "" || bonAmount.Text == "")
            {
                MessageBox.Show("Please Fill All Blank Fields",
                    "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                conn.Open();
                string query = "Insert into BonusTbl(BonusName,BonusAmount) values(@BN,@BA)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BN", bonName.Text);
                cmd.Parameters.AddWithValue("@BA", int.Parse(bonAmount.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Inserted information");
                conn.Close();
                showBonus();
                Clear();
            }
        }

        int Key = 0;
        private void dgvBon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvBon.Rows[e.RowIndex];

                bonName.Text = row.Cells[1].Value.ToString();
                bonAmount.Text = row.Cells[2].Value.ToString();
                if (bonName.Text == "")
                {
                    Key = 0;
                }
                else
                {
                    Key = Convert.ToInt32(row.Cells[0].Value.ToString());
                }
            }
        }

        private void btn_BonEdit_Click(object sender, EventArgs e)
        {
            if (bonName.Text == "" || bonAmount.Text == "")
            {
                MessageBox.Show("Please Fill All Blank Fields",
                    "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("Update BonusTbl set BonusName=@BN,BonusAmount=@BA where BonusId=@BIKey", conn);
                cmd.Parameters.AddWithValue("@BIKey", Key);
                cmd.Parameters.AddWithValue("@BN", bonName.Text);
                cmd.Parameters.AddWithValue("@BA", int.Parse(bonAmount.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Updated informations");
                conn.Close();
                showBonus();
                Clear();
            }
        }

        private void btn_BonDelete_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("Delete from BonusTbl Where BonusId = @BIKey", conn);
            cmd.Parameters.AddWithValue("BIKey", Key);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Deleted information");
            conn.Close();
            showBonus();
        }
    }
}
