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
using DomainModle.Models;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace RestaurantMashtiALONE
{
    public partial class frmEmployee : Form
    {
        EmployeeRepository repo = new EmployeeRepository();
        int id;
        #region DataBindGrid
        private void BindGrid()
        {
            gridEmployee.AutoGenerateColumns = false;
            gridEmployee.DataSource = null;
            
            gridEmployee.DataSource = repo.GetAll();
        }
        private void search()
        {

        }
        #endregion
        #region Utilty
        private void GoToAddMode()
        {
            btnAdd.Enabled = true;
            btnCancel.Enabled = false;
            btnUpdate.Enabled = false;
        }
        private void GoToEditMode()
        {
            btnAdd.Enabled = false;
            btnCancel.Enabled = true;
            btnUpdate.Enabled = true;
        }
        private void clearForm()
        {
            foreach (System.Windows.Forms.Control ctrl in this.Controls)
            {
                if (ctrl is TextBox)
                {
                    var txt = (TextBox)ctrl;
                    txt.Text = "";
                }
                if (ctrl is ComboBox)
                {
                    var cmb = (ComboBox)ctrl;
                    cmb.SelectedIndex = -1;
                }
            }
        }
        #endregion
        public frmEmployee()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            bool isActive = rdbActive.Checked;
            Employee employee = new Employee { UserName = txtUserName.Text, Password = txtPassword.Text, FirstName = txtFirstName.Text, LastName = txtLastName.Text, isActive = isActive };
            repo.Add(employee);
            clearForm();
            BindGrid();
        }

        private void frmEmployee_Load(object sender, EventArgs e)
        {
            BindGrid();
            GoToAddMode();
        }

        private void gridEmployee_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            id = Convert.ToInt32(gridEmployee.Rows[e.RowIndex].Cells[0].Value);
            if (e.ColumnIndex == 5)
            {
                if (MessageBox.Show("آیا مطمئن هستید؟", "هشدار", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    bool isActive = repo.isActive(id);
                    if (isActive)
                    {
                        repo.Remove(id);
                        BindGrid();
                    }
                    else
                    {
                        MessageBox.Show("این کارکن حذف شده است");
                    }
                }
            }
            if (e.ColumnIndex == 6) {
                var emp = repo.GetById(id);
                GoToEditMode();
                if (emp.isActive) {
                    rdbActive.Checked = true;
                }
                else
                {
                    rdbDeActive.Checked = true;
                }
                txtFirstName.Text = emp.FirstName;
                txtLastName.Text = emp.LastName;
                txtUserName.Text = emp.UserName;
                txtPassword.Text = emp.Password;
                txtFirstName.Focus();
            }
        }

        private void rdbActive_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            bool isActive = rdbActive.Checked;
            Employee employee = new Employee { UserName = txtUserName.Text, Password = txtPassword.Text, FirstName = txtFirstName.Text, LastName = txtLastName.Text, isActive = isActive, EmployeeID = id };
            repo.Update(employee);
            BindGrid();
            clearForm();
            GoToAddMode();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            clearForm();
            GoToAddMode();
        }
    }
}
