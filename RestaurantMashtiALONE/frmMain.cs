using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DomainModle.Models;

namespace RestaurantMashtiALONE
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        public frmMain(string CurrentUser)
        {
            InitializeComponent();
            lblCurrentUser.Text = CurrentUser;
        }

        private void مدیریتکارمندانToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEmployee frm = new frmEmployee();
            bool exist = false;
            foreach (Form OpendFrom in this.MdiChildren)
            {
                if (OpendFrom is frmEmployee) {
                    OpendFrom.Activate();
                    exist = true;
                    // break;
                }
            }
            if (!exist)
            {
                frm.MdiParent = this;
                frm.Show();
            }
        }

        private void مدیریتمشتریانToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCustomer frm = new frmCustomer();
            bool exist = false;
            foreach (Form OpendFrom in this.MdiChildren)
            {
                if (OpendFrom is frmCustomer)
                {
                    OpendFrom.Activate();
                    exist = true;
                    // break;
                }
            }
            if (!exist)
            {
                frm.MdiParent = this;
                frm.Show();
            }
        }

        private void دستهبندیToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCategory frm = new frmCategory();
            frm.Show();
        }

        private void محصولاتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmFood frm = new frmFood();
            frm.Show();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            FrameWork.DateUtility utility = new FrameWork.DateUtility();
            lblCurrentDateTime.Text = utility.getCurrrentTimeToPersian();
        }

        private void ثبتفاکتورToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmOrder frm = new frmOrder();
            string UserName = lblCurrentUser.Text;
            Employee emp = new DataAccess.EmployeeRepository().GetEmployeeByUserName(UserName);
            int EmployeeID = emp.EmployeeID;
            frm.CurrentEmployeeID = EmployeeID;
            bool exist = false;
            foreach (Form OpendFrom in this.MdiChildren)
            {
                if (OpendFrom is frmOrder)
                {
                    OpendFrom.Activate();
                    exist = true;
                    // break;
                }
            }
            if (!exist)
            {
                frm.MdiParent = this;
                frm.Show();
            }
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }

        private void گزارشجامعToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmOrderReports frm = new frmOrderReports();
            bool exist = false;
            foreach (Form OpendFrom in this.MdiChildren)
            {
                if (OpendFrom is frmOrderReports)
                {
                    OpendFrom.Activate();
                    exist = true;
                    // break;
                }
            }
            if (!exist)
            {
                frm.MdiParent = this;
                frm.Show();
            }
        }
    }
}
