using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormLusukama
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGreetings_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter your name.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            else if (txtName.Text == "") ;
            {
                MessageBox.Show($"Hello {txtName.Text}!", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
