using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace assignment2_files
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void oprnfile_Click(object sender, EventArgs e)
        {
            // Declare StreamReader to read data from file
            StreamReader Aqrin;

            // Declare DialogResult to check user selection
            DialogResult result;

            // Show OpenFileDialog
            result = openfile.ShowDialog();

            // Check if user clicked OK
            if (result == DialogResult.OK)
            {
                // Open the selected file for reading
                Aqrin = File.OpenText(openfile.FileName);

                // Declare string variable to store each line
                string lines;

                // Read file until the end
                while (Aqrin.EndOfStream == false)
                {
                    // Read one line from file
                    lines = Aqrin.ReadLine();

                    // Check if the line already exists in ListBox
                    if (!listBox1.Items.Contains(lines))
                    {
                        // Add new line to ListBox
                        listBox1.Items.Add(lines);
                    }
                }

                // Close the file after reading
                Aqrin.Close();

                // Display success message
                MessageBox.Show("File opened successfully");
            }

            // Check if user clicked Cancel
            else if (result == DialogResult.Cancel)
            {
                // Display cancel message
                MessageBox.Show("File not opened");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            StreamWriter writes;
            DialogResult result;

            // Disable Replace message
            savefile.OverwritePrompt = false;

            // Show SaveFileDialog
            result = savefile.ShowDialog();

            if (result == DialogResult.OK)
            {
                // Append new data without deleting old data
                writes = File.AppendText(savefile.FileName);

                // Write TextBox data
                writes.WriteLine(textBox1.Text);

                // Close file
                writes.Close();

                // Add data to ListBox
                listBox1.Items.Add(textBox1.Text);

                MessageBox.Show("Data saved successfully");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            textBox1.Clear();
        }
    }
}
