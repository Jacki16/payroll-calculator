using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PayrollProgram
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtHourlyRate.Clear();
            txtHoursWorked.Clear();
            lblDisplay.Text = "";
            txtHoursWorked.Focus();
        }

        private void btnCalculatePay_Click(object sender, EventArgs e)
        {
            decimal hourlyRate = Convert.ToDecimal(txtHourlyRate.Text);
            decimal hoursWorked = Convert.ToDecimal(txtHoursWorked.Text);

            decimal stateIncomeTaxdec = 0.035m;
            decimal federalIncomeTaxdec = .15m;
            decimal socialSecuritydec = 0.062m;
            decimal medicaredec = 0.029m;

            decimal grossPay = hourlyRate * hoursWorked;
            decimal stateIncomeTax = grossPay * stateIncomeTaxdec;
            decimal federalIncomeTax = grossPay * federalIncomeTaxdec;
            decimal socialSecurity = grossPay * socialSecuritydec;
            decimal medicare = grossPay * medicaredec;

            decimal netPay = grossPay - (stateIncomeTax + federalIncomeTax +
                socialSecurity + medicare);

            lblDisplay.Text = "Gross Pay: $" + grossPay + "\n" +
                "State Income Tax(3.5%): $" + stateIncomeTax + "\n" +
                "Federal Income Tax(15%): $" + federalIncomeTax + "\n" +
                "Social Security(6.2%): $" + socialSecurity + "\n" +
                "Medicare(2.9): $" + medicare + "\n" +
                "Net Pay: $" + netPay;

            txtHoursWorked.Focus();


        }
    }
}
