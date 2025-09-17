using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Desktop_App_Manish
{
    public partial class PD_Window : Form
    {
        public PD_Window()
        {
            InitializeComponent();
        }

        private void PD_Window_Load(object sender, EventArgs e)
        {
            // Populate the combo box when the form loads
            cmbCountry.Items.AddRange(new object[] {
                "Nepal", "India", "Bhutan", "USA", "UK", "Canada"
            });

            // No item selected initially
            cmbCountry.SelectedIndex = -1;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {

        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            TxtName.Clear();
            TxtContact.Clear();
            TxtEmail.Clear();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void cmbCountry_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
