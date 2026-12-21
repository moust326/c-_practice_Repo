using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sqlcommond_builder
{
    public partial class Form1 : Form
    {
        SqlConnection con;
        SqlDataAdapter adapter;
        SqlCommandBuilder builder;
        DataTable dt;
        public Form1()
        {
            InitializeComponent();

            con = new SqlConnection(
     @"Data Source=.\SQLEXPRESS;Initial Catalog=commandBuilder;Integrated Security=True;TrustServerCertificate=True"
 );
            dgvStudents.AllowUserToAddRows = true;
            dgvStudents.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                // Checks whether data is loaded
                if (dt == null || dgvStudents.CurrentRow == null)
                {
                    MessageBox.Show("Select a student first!");
                    return;
                }

                // Gets the selected student row
                DataRowView selectedRow =
                    dgvStudents.CurrentRow.DataBoundItem as DataRowView;

                // Checks whether a valid row is selected
                if (selectedRow != null)
                {
                    // Confirms the deletion
                    DialogResult result = MessageBox.Show(
                        "Are you sure you want to delete this student?",
                        "Confirm Delete",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        // Marks the selected row for deletion
                        selectedRow.Row.Delete();

                        MessageBox.Show(
                            "Student marked for deletion. Click Save Changes.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {//butoon
            
            try
            {
                // Creates a DataAdapter to retrieve student records
                adapter = new SqlDataAdapter(
                    "SELECT * FROM Students", con);

                // Retrieves the primary key information
                adapter.MissingSchemaAction =
                    MissingSchemaAction.AddWithKey;

                // Automatically generates INSERT, UPDATE and DELETE commands
                builder = new SqlCommandBuilder(adapter);
                SqlCommand insertCommand = builder.GetInsertCommand();
                SqlCommand updateCommand = builder.GetUpdateCommand();
                SqlCommand deleteCommand = builder.GetDeleteCommand();

                // Creates a DataTable to store student records
                dt = new DataTable();

                // Loads records from SQL Server
                adapter.Fill(dt);

                // Displays records in DataGridView
                dgvStudents.DataSource = dt;

                MessageBox.Show("Students loaded successfully!");
            }
            catch (Exception ex)
            {
                // Displays errors
                MessageBox.Show(ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                // Checks whether students have been loaded
                if (dt == null)
                {
                    MessageBox.Show("Load students first!");
                    return;
                }

                // Validates student information
                if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                    string.IsNullOrWhiteSpace(txtGender.Text) ||
                    string.IsNullOrWhiteSpace(txtAge.Text) ||
                    string.IsNullOrWhiteSpace(txtDepartment.Text))
                {
                    MessageBox.Show("Please fill all fields!");
                    return;
                }

                // Checks whether age is a valid number
                int age;

                if (!int.TryParse(txtAge.Text, out age))
                {
                    MessageBox.Show("Enter a valid age!");
                    return;
                }

                // Creates a new student row
                DataRow newRow = dt.NewRow();

                // Assigns values from the input controls
                newRow["FullName"] = txtFullName.Text;
                newRow["Gender"] = txtGender.Text;
                newRow["Age"] = age;
                newRow["Department"] = txtDepartment.Text;

                // Adds the student to the DataTable
                dt.Rows.Add(newRow);

                // Clears input fields
                txtFullName.Clear();
                txtGender.Clear();

                txtAge.Clear();
                txtDepartment.Clear();
               

                MessageBox.Show("Student added! Click Save Changes.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                // Checks whether data has been loaded
                if (adapter == null || dt == null)
                {
                    MessageBox.Show("Load students first!");
                    return;
                }

                // Finishes editing the current cell
                dgvStudents.EndEdit();

                // Saves INSERT, UPDATE and DELETE changes
                adapter.Update(dt);

                MessageBox.Show("Changes saved successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
    }

