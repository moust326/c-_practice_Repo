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

namespace assignment_ado_net1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }
        SqlConnection conn = new SqlConnection(@"data source =.\SQLEXPRESS;initial catalog = bank2;integrated security=true");

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string query;

                if (txtDateCreated.Text == "")
                {
                    query = @"INSERT INTO Accounts1
            (FullName, Deposit, DateOfCreateAccount)
            VALUES (@name, @deposit, GETDATE())";
                }
                else
                {
                    query = @"INSERT INTO Accounts1
            (FullName, Deposit, DateOfCreateAccount)
            VALUES (@name, @deposit, @date)";
                }

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@name", txtFullName.Text);
                cmd.Parameters.AddWithValue("@deposit",
                    Convert.ToDecimal(txtDeposit.Text));

                if (txtDateCreated.Text != "")
                {
                    cmd.Parameters.AddWithValue("@date,",decimal.Parse(txtDateCreated.Text));

                }

                cmd.ExecuteNonQuery();

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT * FROM Accounts1", conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                Dgvresult.DataSource = dt;

                conn.Close();

                MessageBox.Show("Saved Successfully");
            }
            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show(ex.Message);
            }
        }


        private void dgvresult_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //try
            //{
            //    if (e.RowIndex >= 0)
            //    {
            //        txtAccountID.Text = dgvAccounts.Rows[e.RowIndex].Cells[0].Value.ToString();

            //        txtFullName.Text = dgvAccounts.Rows[e.RowIndex].Cells[1].Value.ToString();

            //        txtDeposit.Text = dgvAccounts.Rows[e.RowIndex].Cells[2].Value.ToString();

            //        txtDateCreated.Text = dgvAccounts.Rows[e.RowIndex].Cells[3].Value.ToString();
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}


        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                
                conn.Open();

                SqlCommand cmd = new SqlCommand("UPDATE Accounts1 SET FullName=@name, Deposit=@deposit WHERE AccountID=@id", conn);

                cmd.Parameters.AddWithValue("@name", txtFullName.Text);
                cmd.Parameters.AddWithValue("@deposit", decimal.Parse(txtDeposit.Text));
                cmd.Parameters.AddWithValue("@id", int.Parse(txtAccountID.Text));

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    MessageBox.Show("Account Updated Successfully");

                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Accounts1", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    Dgvresult.DataSource = dt;
                }
                else
                {
                    MessageBox.Show("Account Not Found");
                }

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string query = "delete from Accounts1 where AccountID=@id";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@id", txtAccountID.Text);

                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Account Deleted Successfully");

                SqlDataAdapter da = new SqlDataAdapter("select * from Accounts1", conn);
                DataSet ds = new DataSet();
                da.Fill(ds);
                Dgvresult.DataSource = ds.Tables[0];
            }
            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                txtAccountID.Clear();
                txtFullName.Clear();
                txtDeposit.Clear();
                txtDateCreated.Clear();

                MessageBox.Show("Fields Cleared Successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string query = "select count(*) from Accounts1";

                SqlCommand cmd = new SqlCommand(query, conn);

                int count = (int)cmd.ExecuteScalar();

                conn.Close();

                MessageBox.Show("Total Accounts1: " + count);
            }
            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void txtDateCreated_TextChanged(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            try
            {
               
                conn.Open();

                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Accounts1", conn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                Dgvresult.DataSource = dt;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
