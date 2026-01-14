/*Author: Gedeon Kembe
 * Date: 2-05-2025
 * Purpose: This App will calculate the pay check by taking number of hours from user and the payrate. with validation.
 */

using System.Drawing.Text;
using Microsoft.VisualBasic;

namespace PayrollApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            //variables 

            string empName;

            int hours;

            decimal payRate;

            decimal pay;

            if (IsValid() == true) // are the text boxes on the form filled correctly;
            {
                //Get the values from the text boxes 
                GetInput(out empName, out hours, out payRate);


                // Calculate the pay
                pay = CalculatePay(hours, payRate);


                //Print the check 

                PrintCkeck(empName, pay);



            }
            //else
            //{
               // MessageBox.Show("Input values are not correct", "Inpute Error");
                //txtEmployeeName.Focus();
                //txtEmployeeName.SelectAll();

           // }
        }

        //Print the check

        private void PrintCkeck(string empName, decimal pay) 
        {

            //txtCheck.Text = empName + " Your pay is " + pay.ToString("C"); //this is currency
            txtCheck.Text = empName + " Your pay is " + pay.ToString("f3");// this is a floating point number
        }
        //calculate the pay

        private decimal CalculatePay(int hours, decimal payRate)

        {
            decimal pay;

            pay = hours * payRate;

            return pay;
        
        }

        private void GetInput(out string empName, out int hours, out decimal payRate)

        { 
            empName = txtEmployeeName.Text;
            hours = Convert.ToInt32(txtNumberHours.Text);
            payRate = Convert.ToDecimal(txtPayRate.Text);
        
        }
        private bool IsValid()
        {
            //This where we test the textboxes on the form for the correct values

            bool success = true;

            string errorMessage = "";

            //this is where we text the textboxes for correct datatype

            errorMessage += IsPresent(txtEmployeeName.Text, "Employee name ");
            errorMessage += IsInt32(txtNumberHours.Text, "Number of hours ");

            errorMessage += IsDecimal(txtPayRate.Text, "Pay Rate ");

            if (errorMessage != "") 
            { 
                success = false;
                MessageBox.Show(errorMessage, "Entry Error");

            
            }

            return success;
        
        
        }

        private string IsPresent(string value, string name)
        {
            string msg = "";
            if (value == "")
            
            {
                msg = name + " is a reauired field.\n";

            }
            return msg;
        }

        private string IsInt32(string value, string name)
        {
            string msg = "";
            if (!Int32.TryParse(value, out _))
            {
                msg = name + "must be a valid integer \n";
            
            }
            return msg;


        }
        private string IsDecimal(string value, string name)
        {
            string msg = "";

            if (!Decimal.TryParse(value, out _)) {

                msg = name + "must be a decimal value \n";
            
            }
            return msg;
        
        }
    }
}
