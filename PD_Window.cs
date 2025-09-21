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
        public static List<Users> lstUsers = new List<Users>();
        public PD_Window()
        {
            InitializeComponent();
        }

        private void PD_Window_Load(object sender, EventArgs e)
        {
            // Populate the combo box when the form loads
            cmbCountry.Items.Clear();
            List<string> countries = new List<string>()
            {
                "Nepal", "India", "Bhutan", "USA", "UK", "Canada"
            };
            cmbCountry.DataSource = countries;

            // No item selected initially
            //cmbCountry.SelectedIndex = -1;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            string name, email, contact, country, gender;

            name = TxtName.Text;
            email = TxtEmail.Text;
            contact = TxtContact.Text;
            country = cmbCountry.SelectedValue.ToString();
            gender = (rbtnFemale.Checked == true) ? "Female" : "Male";

            Users usr = new Users()
            {
                Name = name,
                Email = email,
                Contact = Convert.ToInt64(contact),
                Country = country,
                Gender = gender,
            };

            lstUsers.Add(usr);

            MessageBox.Show("User details saved successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void rEPORTSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Dashboard d = new Dashboard();
            d.Show();
            this.Hide();
        }
    }
}
