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
using DomainModle.ViewModel;
using FarsiLibrary.Win.Controls;

namespace RestaurantMashtiALONE
{
    public partial class frmOrderReports : Form
    {
        OrderRepository repoOrder = new OrderRepository();
        EmployeeRepository repoEmployee = new EmployeeRepository();
        CustomerRepository repoCustomer = new CustomerRepository();
        int? customerID;
        int? employeeID;
        private void BindGrid()
        {
            grid.AutoGenerateColumns = false;
            grid.DataSource = null;
            grid.DataSource = repoOrder.GetOrders();
        }
        private void BindCmbEmployee()
        {
            List<EmployeeCmbItme> Employees = repoEmployee.GetCmbItems();

            cmbEmployee.DisplayMember = "EmployeeDetails";
            cmbEmployee.ValueMember = "EmployeeID";

            cmbEmployee.DataSource = null;
            cmbEmployee.DataSource = Employees;
        }
        private void SearchGrid()
        {
            DateTime? fromDate = faFromDate.SelectedDateTime;
            DateTime? toDate = faToDate.SelectedDateTime;
            int? orderId = string.IsNullOrWhiteSpace(txtOrderID.Text) ? (int?)null : Int32.Parse(txtOrderID.Text);
            grid.DataSource = null;
            grid.DataSource = repoOrder.SearchOrders(fromDate, toDate, orderId, employeeID, customerID);
        }
        private void ClearForm()
        {
            foreach (System.Windows.Forms.Control control in this.Controls)
            {
                if (control is TextBox textBox) textBox.Text = string.Empty;
                if (control is FADatePicker fa)
                {
                    fa.SelectedDateTime = null;
                }
            }
            cmbEmployee.SelectedIndex = 0;
            txtSearchCustomer.ReadOnly = false;
            txtSearchCustomer.Clear();
            txtSearchCustomer.Focus();
            customerID = null;
            employeeID = null;
        }
        private void OpenForm(int orderID, int customerID, int employeeID)
        {
            FrmOrderReportDetails orderReportsDetails = new FrmOrderReportDetails(orderID, customerID, employeeID);
            Form frmMain = this.MdiParent;
            foreach (Form openedForm in frmMain.MdiChildren)
            {
                if (openedForm.GetType() == orderReportsDetails.GetType())
                {
                    openedForm.Close();
                    break;
                }
            }
            orderReportsDetails.MdiParent = frmMain;
            orderReportsDetails.StartPosition = FormStartPosition.Manual;
            orderReportsDetails.Location = new Point((frmMain.ClientSize.Width - orderReportsDetails.Width) / 2, (55 + new Random().Next(1, 10)));
            orderReportsDetails.Show();
        }
        public frmOrderReports()
        {
            InitializeComponent();
        }

        private void txtSearchCustomer_TextChanged(object sender, EventArgs e)
        {
            lstCustomer.DataSource = null;
            string phrase = txtSearchCustomer.Text;

            if (!string.IsNullOrEmpty(phrase) && phrase.Length >= 2)
            {
                List<CustomerListItem> lst = repoCustomer.Search(phrase);

                lstCustomer.Visible = true;
                lstCustomer.ValueMember = "CustomerID";
                lstCustomer.DisplayMember = "Name";
                lstCustomer.DataSource = lst;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void frmOrderReports_Load(object sender, EventArgs e)
        {
            BindCmbEmployee();
            BindGrid();
        }

        private void btnResetGrid_Click(object sender, EventArgs e)
        {
            BindGrid();
        }

        private void lstCustomer_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            CustomerRepository repoCustomer = new CustomerRepository();
            var selectedItem = (CustomerListItem)lstCustomer.SelectedItem;

            customerID = selectedItem.CustomerID;
            txtSearchCustomer.Text = selectedItem.Name;
            txtSearchCustomer.ReadOnly = true;
            lstCustomer.Visible = false;
            btnClear.Focus();
            SearchGrid();
        }

        private void cmbEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEmployee.SelectedIndex != 0)
            {
                employeeID = cmbEmployee.SelectedValue as int?;
                SearchGrid();
            }
        }

        private void faToDate_SelectedDateTimeChanged(object sender, EventArgs e)
        {
            SearchGrid();
        }

        private void faFromDate_SelectedDateTimeChanged(object sender, EventArgs e)
        {
            SearchGrid();
        }

        private void txtOrderID_TextChanged(object sender, EventArgs e)
        {
            SearchGrid();
        }

        private void grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int orderID = Convert.ToInt32(grid.Rows[e.RowIndex].Cells[0].Value);
            int customerID = Convert.ToInt32(grid.Rows[e.RowIndex].Cells[2].Value);
            int employeeID = Convert.ToInt32(grid.Rows[e.RowIndex].Cells[5].Value);

            if (e.ColumnIndex == 8)
            {
                OpenForm(orderID, customerID, employeeID);
            }
        }
    }
}
