using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Emplooyee_salary_calculator_practice
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int basicSalary, overtimeHours, bonus;
        int overtimePayment, grossSalary;
        double tax, netSalary;

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtEmployeeName.Text.Trim();

                if (name == "")
                {
                    MessageBox.Show("Enter Employee name");
                    return;
                }

                if (name.Length < 12)
                {
                    MessageBox.Show("Name must contain at least 12 characters");
                    return;
                }

                if (!char.IsUpper(name[0]))
                {
                    MessageBox.Show("Name must start with capital letter");
                    return;
                }

                foreach (char c in name)
                {
                    if (char.IsDigit(c))
                    {
                        MessageBox.Show("Name cannot contain numbers");
                        return;
                    }
                }

                int basicSalary = int.Parse(txtBasicSalary.Text);
                int overtimeHours = int.Parse(txtOvertimeHours.Text);
                int bonus = int.Parse(txtBonus.Text);

                if (basicSalary <= 0)
                {
                    MessageBox.Show("Basic salary must be greater than 0");
                    return;
                }

                if (overtimeHours < 0 || overtimeHours > 100)
                {
                    MessageBox.Show("Overtime must be between 0 and 100");
                    return;
                }

                if (bonus < 0 || bonus > 10000)
                {
                    MessageBox.Show("Bonus must be between 0 and 10000");
                    return;
                }

                int overtimePayment = overtimeHours * 15;

                int grossSalary = basicSalary + overtimePayment + bonus;

                double tax = grossSalary * 0.05;

                double netSalary = grossSalary - tax;

                lblGrossSalary.Text = grossSalary.ToString();
                lblTax.Text = tax.ToString();
                lblNetSalary.Text = netSalary.ToString();
            }
            catch (Exception)
            {
                MessageBox.Show("Please enter valid numbers");
            }
        }


    //outside of the button

    private bool ValidateSalary()
        {
            return basicSalary > 0 &&
                   overtimeHours >= 0 &&
                   overtimeHours <= 100 &&
                   bonus >= 0 &&
                   bonus <= 10000;
        }

        private int CalculateOvertime()
        {
            return overtimeHours * 15;
        }

        private int CalculateGrossSalary()
        {
            return basicSalary + overtimePayment + bonus;
        }

        private double CalculateTax()
        {
            return grossSalary * 0.05;
        }

        private double CalculateNetSalary()
        {
            return grossSalary - tax;
        }

        private void DisplayResult()
        {
            lblGrossSalary.Text = grossSalary.ToString();
            lblTax.Text = tax.ToString();
            lblNetSalary.Text = netSalary.ToString();
        }

        private void AddBonus(ref int salary, int bonus = 100)
        {
            salary = salary + bonus;
        }
    }
}
