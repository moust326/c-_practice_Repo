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

namespace class_work_ado_net
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string constring = "Data source=.\\SQLEXPRESS;initial catalog=university;integrated security=true";

        
        private void button2_Click(object sender, EventArgs e)
        {
            try {
                //step 1 create connection
                SqlConnection conn = new SqlConnection(constring);


                string query = "select*from students";


                SqlDataAdapter da = new SqlDataAdapter(query, conn);


                DataSet ds = new DataSet();


                da.Fill(ds);


                dvgresult.DataSource = ds.Tables[0];

            } catch (Exception x)
            {
                MessageBox.Show(x.Message);
            }
        }

        private void btnresult_Click(object sender, EventArgs e)
        {
            try {
                SqlConnection conn = new SqlConnection(constring);

                conn.Open();

                string query = "insert into students values(@id,@fullname,@age,@mobile)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@id", txtid.Text);
                cmd.Parameters.AddWithValue("@fullname", txtfullname.Text);
                cmd.Parameters.AddWithValue("@age", txtage.Text);
                cmd.Parameters.AddWithValue("@mobile", txtmobile.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("data succesfully inserted");

                conn.Close();
            } catch (Exception x)
            {
                MessageBox.Show(x.Message);
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection conn = new SqlConnection(constring);

                //update - using connected mode
                conn.Open();
                //prepare query of insert
                string sqlquery = "update students set fullname =@fullname,Age =@Age,mobile =@mobile where id =@id";
                SqlCommand cmd = new SqlCommand(sqlquery, conn);
                //read input
                cmd.Parameters.AddWithValue("@id", txtid.Text);
                cmd.Parameters.AddWithValue("@fullname", txtfullname.Text);
                cmd.Parameters.AddWithValue("@Age", txtage.Text);
                cmd.Parameters.AddWithValue("@mobile", txtmobile.Text);
                //create variable to check rows
                int rows;
                rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    MessageBox.Show("Record Updated");
                }
                else
                {
                    MessageBox.Show("Record Not Found");
                }
                conn.Close();
            }
            catch (Exception exx)
            {
                MessageBox.Show(exx.Message);
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection conn = new SqlConnection(constring);
                conn.Open();

                string query = "delete from students where id = @id";

                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }

                conn.Open();

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", txtid.Text);

                int results = cmd.ExecuteNonQuery();

                if (results > 0)
                {
                    MessageBox.Show("Deleted", "wala tiray",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Error", "kuma jiro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)

        {
            //USING  EXECUTE SCALAR

            try
            {
                SqlConnection conn = new SqlConnection(constring);
                // Open connection
                conn.Open();

                // Prepare query
                string query = "select count(*) from students";

                // Create SqlCommand
                SqlCommand cmd = new SqlCommand(query, conn);

                // Store total count
                int count;

                // ExecuteScalar
                count = (int)cmd.ExecuteScalar();

                // Display result
                listBox1.Items.Add("Total Count is " + count);

                // Close connection
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }



        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(constring);

            try
            {
                // Read SQL Data Reader - using connected mode

                // Connection open
                conn.Open();

                // Prepare the query
                string query = "select * from students";

                // Using SqlCommand
                SqlCommand cmd = new SqlCommand(query, conn);

                // Using SqlDataReader - read
                SqlDataReader dr = cmd.ExecuteReader();

                // Using loop
                while (dr.Read())
                {
                    listBox1.Items.Add(dr["age"]);
                }

                // Close connection and data reader
                dr.Close();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            txtage.Clear();
            txtfullname.Clear();
            txtid.Clear();
            txtmobile.Clear();
            listBox1.Items.Clear();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            try
            {
                SqlConnection conn = new SqlConnection(constring);
                listBox1.Items.Clear();

                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }

                conn.Open();

                string query = "select count(*) from students";

                SqlCommand cmd = new SqlCommand(query, conn);

                int count = (int)cmd.ExecuteScalar();

                listBox1.Items.Add("Total Count is " + count);

                conn.Close();

                conn.Open();

                string query2 = "select * from students";

                SqlCommand cmd2 = new SqlCommand(query2, conn);

                SqlDataReader dr = cmd2.ExecuteReader();

                while (dr.Read())
                {
                    listBox1.Items.Add(dr["age"].ToString());
                }

                dr.Close();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    } }
