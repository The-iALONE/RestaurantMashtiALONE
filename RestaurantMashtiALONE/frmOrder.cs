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

namespace RestaurantMashtiALONE
{
    public partial class frmOrder : Form
    {
        DataAccess.CustomerRepository repo = new DataAccess.CustomerRepository();
        int CustomerID;
        int OrderID = 0;
        public int OrderDetailsID = 0;
        public int CurrentEmployeeID;

        #region utility
        private void GoToAddMode()
        {
            btnAddFood.Enabled = true;
            btnCancel.Enabled = false;
            btnUpdate.Enabled = false;
        }
        private void GoToEditMode()
        {
            btnAddFood.Enabled = false;
            btnCancel.Enabled = true;
            btnUpdate.Enabled = true;
        }
        #endregion

        public frmOrder()
        {
            InitializeComponent();
        }

        private void BindFood()
        {
            var foods = new FoodRepository().GetAll();
            foods.Insert(0, new FoodListItem {FoodID = -1, FoodName = "غذا را انتخاب کنید", UnitPrice = 0 });
            cmbFood.DisplayMember = "FoodName";
            cmbFood.ValueMember = "FoodID";
            cmbFood.DataSource = foods;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            List<CustomerListItem> lst = new List<CustomerListItem>();
            if (lstCustomer.Items.Count > 0)
            {
                lstCustomer.DataSource = null;
            }
            if (!string.IsNullOrEmpty(txtSearch.Text) && txtSearch.Text.Length >= 1)
            {
                if (txtSearch.Text.StartsWith("09") && txtSearch.Text.Length >= 2)
                {
                    lst = repo.SearchByMobile(txtSearch.Text);

                }
                if (!txtSearch.Text.StartsWith("09"))
                {
                    lst = repo.SearchByName(txtSearch.Text);
                }
                lstCustomer.DisplayMember = "Name";
                lstCustomer.ValueMember = "CustomerID";
                lstCustomer.DataSource = lst;
                lstCustomer.Visible = true;
            }
            else
            {
                lstCustomer.Visible = false;
            }
        }

        private void lstCustomer_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            CustomerID = Convert.ToInt32(lstCustomer.SelectedValue);
            var c = repo.GetById(CustomerID);
            lblAddress.Text = c.Address;
            lblCustomerName.Text = c.CustomerName;
            lblTel.Text = c.Tel;
            lstCustomer.Visible = false;
            txtSearch.Text = "";
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            if (CustomerID == 0)
            {
                MessageBox.Show("لطفا مشتری را اتخاب کنید", "هشدار");
                return;
            }
            if (!faOrderDate.SelectedDateTime.HasValue)
            {
                MessageBox.Show("لطفا زمان را اتخاب کنید", "هشدار");
                return;
            }

            Order order = new Order();
            order.TotalPrice = 0;
            order.OrderDate = Convert.ToDateTime(faOrderDate.SelectedDateTime);
            order.OrderDescription = txtDescription.Text;
            order.CustomerID = CustomerID;
            order.EmployeeID = this.CurrentEmployeeID;
            DataAccess.OrderRepository repo = new DataAccess.OrderRepository();
            OrderID = repo.RegisterOrder(order);
            pnlOrderDetails.Visible = true;
        }

        private void frmOrder_Load(object sender, EventArgs e)
        {
            pnlOrderDetails.Visible = false;
            BindFood();
            GoToAddMode();
        }

        private void cmbFood_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFood.SelectedIndex > 0)
            {
                var f = new FoodRepository().Get(Convert.ToInt32(cmbFood.SelectedValue));
                lblPrice.Text = f.UnitPrice.ToString();
                int qnt = Convert.ToInt32(nmrQuantity.Value);
                if(lblPrice.Text == "")
                {
                    lblPrice.Text = "0";
                }
                lblTotalPrice.Text = (qnt * f.UnitPrice).ToString();
            }
        }

        private void nmrQuantity_ValueChanged(object sender, EventArgs e)
        {
            int price = Convert.ToInt32(lblPrice.Text);
            int quantity = Convert.ToInt32(nmrQuantity.Value);
            int totalPrice = price * quantity;
            lblTotalPrice.Text = totalPrice.ToString();
        }

        private void btnAddFood_Click(object sender, EventArgs e)
        {
            DataAccess.OrderRepository repo = new DataAccess.OrderRepository();
            grdOrderDetails.AutoGenerateColumns = false;
            var preOrderDetailsItem = repo.ExistFoodInOrder(OrderID, Convert.ToInt32(cmbFood.SelectedValue));

            if (cmbFood.SelectedIndex <= 0)
            {
                MessageBox.Show("لطفا یک خوراک انتخاب کنید", "هشدار");
                return;
            }
            if (nmrQuantity.Value == 0)
            {
                MessageBox.Show("تعداد خوراک را انتخاب کنید", "هشدار");
                return;
            }
            if (preOrderDetailsItem == null)
            {
                var od = new OrderDetail
                {
                    OrderID = OrderID,
                    FoodID = Convert.ToInt32(cmbFood.SelectedValue),
                    Quantity = Convert.ToInt32(nmrQuantity.Value),
                    UnitPrice = Convert.ToInt32(lblPrice.Text),
                    TotalPrice = Convert.ToInt32(lblTotalPrice.Text)
                };
                repo.RegisterOrderDetails(od);
            }
            else
            {
                repo.UpdateQuantity(OrderID, Convert.ToInt32(cmbFood.SelectedValue), preOrderDetailsItem.Quantity + Convert.ToInt32(nmrQuantity.Value));
            }
            // clean grid
            grdOrderDetails.DataSource = null;
            // reBuild grid
            grdOrderDetails.DataSource = repo.GetOrderItems(OrderID);
            // clear form
            cmbFood.SelectedIndex = -1;
            lblPrice.Text = "0";
            lblTotalPrice.Text = "0";
            nmrQuantity.Value = 1;
        }

        private void grdOrderDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
            OrderDetailsID = Convert.ToInt32(grdOrderDetails.Rows[e.RowIndex].Cells[0].Value);
            if(e.ColumnIndex == 7)
            {
                var od = new DataAccess.OrderRepository().GetOrderDetail(OrderDetailsID);
                cmbFood.SelectedValue = od.FoodID;
                nmrQuantity.Value = od.Quantity;
                lblPrice.Text = od.UnitPrice.ToString();
                lblTotalPrice.Text = od.TotalPrice.ToString();
                GoToEditMode();
            }
            if (e.ColumnIndex == 8)
            {
                var Orepo = new OrderRepository();
                Orepo.RemoveOrderDetails(OrderDetailsID);
                grdOrderDetails.DataSource = null;
                grdOrderDetails.DataSource = Orepo.GetOrderItems(OrderID);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            DataAccess.OrderRepository repo = new DataAccess.OrderRepository();
            if (cmbFood.SelectedIndex <= 0)
            {
                MessageBox.Show("لطفا یک خوراک انتخاب کنید", "هشدار");
                return;
            }
            if (nmrQuantity.Value == 0) {
                repo.RemoveOrderDetails(OrderDetailsID);
                GoToAddMode();
            }
            if (nmrQuantity.Value >= 1)
            repo.UpdateOrderDetails(new OrderDetail
            {
                OrderDetailsID = OrderDetailsID,
                OrderID = OrderID,
                FoodID = Convert.ToInt32(cmbFood.SelectedValue),
                Quantity = Convert.ToInt32(nmrQuantity.Value),
                UnitPrice = Convert.ToInt32(lblPrice.Text),
                TotalPrice = Convert.ToInt32(lblTotalPrice.Text)
            });
            // clean grid
            grdOrderDetails.DataSource = null;
            // reBuild grid
            grdOrderDetails.DataSource = repo.GetOrderItems(OrderID);
            //// clear form
            cmbFood.SelectedIndex = -1;
            lblPrice.Text = "0";
            lblTotalPrice.Text = "0";
            nmrQuantity.Value = 1;
            BindFood();
            GoToAddMode();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            GoToAddMode();
        }
    }
}
