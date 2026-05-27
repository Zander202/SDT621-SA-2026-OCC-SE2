using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mobile_Stock_Capture
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void c_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMake_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
           if (txtCode.Text == "" || txtMake.Text == "" || txtQuantity.Text == "")
            {
                lblOut.Text = "Please fill in all fields.";
                return;
            }
           if (!int.TryParse(txtQuantity.Text, out int quantity))
            {
                lblOut.Text = "Please enter a valid quantity.";
                return;
            }

           if (quantity < 0)
            {
                lblOut.Text = "Quantity cannot be negative.";
                return;
            }

           if (quantity > 1000)
            {
                lblOut.Text = "Quantity cannot exceed 1000.";
                return;
            }

           if (txtCode.Text.Length > 10)
            {
                lblOut.Text = "Code cannot exceed 10 characters.";
                return;
            }
         
            lblOut.Text = "Record Added.";
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtCode.Text == "")
            {
                lblOut.Text = "Please enter the code of the item to delete.";
                return;
            }

           

            else
            {
                if (MessageBox.Show("Are you sure you want to delete this Record?", "Confirm Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                   
                    if (txtCode.Text == txtCode.Text)
                        lblOut.Text = "Record deleted successfully.";
                    }
                    else
                    {
                        lblOut.Text = "Failed to delete record.";
                    }
                }
            }



        private void btnFind_Click(object sender, EventArgs e)
        {
            if (txtCode.Text == txtCode.Text)
            {
                lblOut.Text = "Record found: " + txtCode.Text + ", Make: " + txtMake.Text + ", Quantity: " + txtQuantity.Text;
            }
            else
            {
                if (txtCode.Text == "")
                {
                    lblOut.Text = "Record not found.";
                }
               



            }
        }
            

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void lblOut_Click(object sender, EventArgs e)
        {

        }
    }
}
