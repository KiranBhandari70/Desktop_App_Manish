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
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
            this.Load += Dashboard_Load;
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            RefreshGrid();
        }


        private void RefreshGrid()
        {
            var results = PD_Window.lstUsers.Select(x => new
            {
                x.Name,
                x.Email,
                x.Contact,
                x.Country,
                x.Gender
            }).ToList();

            dataGridView1.DataSource = null;
            dataGridView1.ReadOnly = true;
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.DataSource = results;

        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            PD_Window r = new PD_Window();
            r.Show();
            this.Hide();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if(dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a row to delete.", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
          
            }

            string selectedEmail = dataGridView1.CurrentRow.Cells["Email"].Value.ToString();
            var confirmDelete = MessageBox.Show("Are you sure you want to delete the selected user?", 
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if(confirmDelete == DialogResult.Yes)
            {
                var userToDelete = PD_Window.lstUsers.FirstOrDefault(x => x.Email == selectedEmail);

                if (userToDelete != null)
                {
                    PD_Window.lstUsers.Remove(userToDelete);
                    MessageBox.Show("User deleted successfully.",
                        "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGrid();
                }  
     
            }
        }
    }
}
