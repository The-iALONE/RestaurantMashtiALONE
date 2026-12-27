using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataAccess;
using DomainModle.Models;

namespace RestaurantMashtiALONE
{
    public partial class frmCustomer : Form
    {
        private void clearForm()
        {
            txtCustomerName.Text = "";
            txtAddress.Text = "";
            txtCustomerCode.Text = "";
            txtTel.Text = "";
            txtDescription.Text = "";
        }
        private void BindGrid()
        {
            gridCustomers.AutoGenerateColumns = false;
            gridCustomers.DataSource = null;
            CustomerRepository repo = new CustomerRepository();
            gridCustomers.DataSource = repo.GetAll();
        }
        public frmCustomer()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void frmCustomer_Load(object sender, EventArgs e)
        {
            BindGrid();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CustomerRepository repo = new CustomerRepository();
            Customer customer = new Customer { CustomerName = txtCustomerName.Text, Tel = txtTel.Text, Address = txtAddress.Text, Description = txtDescription.Text, CustomerCode = Convert.ToInt32(txtCustomerCode.Text) };
            repo.Add(customer);
            clearForm();
            BindGrid();
        }

        private void gridCustomers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 6)
            {
                if (MessageBox.Show("آیا مطمئن هستید؟", "هشدار", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    int customerid = Convert.ToInt32(gridCustomers.Rows[e.RowIndex].Cells[0].Value);
                    CustomerRepository repo = new CustomerRepository();
                    repo.Remove(customerid);
                    BindGrid();
                }
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
