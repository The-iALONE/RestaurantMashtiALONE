using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataAccess;

namespace RestaurantMashtiALONE
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            EmployeeRepository repo = new EmployeeRepository();
            bool success = repo.Login(txtUserName.Text,txtPassword.Text);
            if (success) {
                frmMain frm = new frmMain(txtUserName.Text);
                this.Hide();
                frm.Show();
            }
            else
            {
                MessageBox.Show("invalid credential");
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
