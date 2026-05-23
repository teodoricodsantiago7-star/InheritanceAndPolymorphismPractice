using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InheritanceAndPolymorphism
{
    public partial class InheritanceAndPolymorphism : Form
    {
        Admin admin = new Admin("Teodorico", "Admin0123", "0701");

        public InheritanceAndPolymorphism()
        {
            InitializeComponent();
        }

        private void InheritanceAndPolymorphism_Load(object sender, EventArgs e)
        {
            txtNewPassword.Enabled = false;
            btnUpdatePassword.Enabled = false;

            txtNewAdminName.Enabled = false;
            btnUpdatePassword.Enabled = false;
        }
        private void btnUpdatePassword_Click(object sender, EventArgs e)
        {
            admin.updatePassword(txtNewPassword.Text);
            lblStatus.Text = "Password updated successfully!";
        }

        private void btnUpdateName_Click(object sender, EventArgs e)
        {
            admin.updateAdminName(txtNewAdminName.Text);
            lblStatus.Text = "Admin name updated successfully!";
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (admin.verifyLogin(txtAdminID.Text, txtPassword.Text))
            {
                lblStatus.Text = "Login successful!";

                txtNewPassword.Enabled = true;
                btnUpdatePassword.Enabled = true;

                txtNewAdminName.Enabled = true;
                btnUpdateName.Enabled = true;
            }
            else
            {
                lblStatus.Text = "Login failed. Please try again.";
            }
        }
    }
}
