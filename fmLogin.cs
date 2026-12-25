using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.IO;
using BussinsLayer;
using DVLD_Project.Login;




namespace DVLD_Project
{
    public partial class fmLogin : Form
    {
       
        public fmLogin()
        {
            InitializeComponent();
           
        }
        
        private void btnLogin_Click(object sender, EventArgs e)
        {
            clsUserBussinsLayer user = clsUserBussinsLayer.FindUser(textbUsername.Text, textbPassword.Text);

            if (user == null)
            {
                textbUsername.Focus();
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!user.IsActive)
            {
                MessageBox.Show("Your account is inactive. Please contact the administrator.", "Account Inactive", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (chkBRememberme.Checked)
                clsGlobal.RemembermeAndPassword(textbUsername.Text, textbPassword.Text);
            else
                clsGlobal.RemembermeAndPassword("", "");

            clsGlobal.CurrentUser = user;

            this.Hide();
            FmMainForm form = new FmMainForm(user.UserID);
            form.ShowDialog();
            this.Show();
        }

      
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void fmLogin_Load(object sender, EventArgs e)
        {
            string UserName = "", Password = "";

            if (clsGlobal.GetStoredCredential(ref UserName, ref Password))
            {
                textbUsername.Text = UserName;
                textbPassword.Text = Password;
                chkBRememberme.Checked = true;
            }
            else
            {
                chkBRememberme.Checked = false;
            }
        }
    }
}
