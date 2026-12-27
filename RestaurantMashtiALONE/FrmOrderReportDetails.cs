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
using FrameWork;

namespace RestaurantMashtiALONE
{
    public partial class FrmOrderReportDetails : Form
    {
        CustomerRepository repoCustomer = new CustomerRepository();
        FoodRepository repoFood = new FoodRepository();
        OrderRepository repoOrder = new OrderRepository();
        EmployeeRepository repoEmp = new EmployeeRepository();
        OrderDetail orderItem;
        int customerID;
        int orderID;
        int orderDetailsID;
        int employeeID;
        public FrmOrderReportDetails(int OrderID, int CustomerID, int EmployeeID)
        {
            InitializeComponent();
            customerID = CustomerID;
            orderID = OrderID;
            employeeID = EmployeeID;
        }

        private void FrmOrderReportDetails_Load(object sender, EventArgs e)
        {
            BindOrder();
            BindFood();
            BindGrid();
        }

        private void GotoAddNewMode()
        {
            btnAddFood.Enabled = true;
            btnUpdate.Enabled = false;
            btnCancel.Enabled = false;
        }
        private void GotoEditMode()
        {
            btnAddFood.Enabled = false;
            btnUpdate.Enabled = true;
            btnCancel.Enabled = true;
        }

        private void BindGrid()
        {
            grid.AutoGenerateColumns = false;
            grid.DataSource = null;
            grid.DataSource = repoOrder.GetOrderItems(orderID);
        }
        private void BindOrder()
        {
            Customer customer = repoCustomer.GetById(customerID);
            Order order = repoOrder.GetOrderByID(orderID);
            Employee emp = repoEmp.GetById(employeeID);

            txtName.Text = customer.CustomerName;
            txtTell.Text = customer.Tel;
            txtCustomerCode.Text = customer.CustomerCode.ToString();
            faOrderDate.Text = new DateUtility().ToPersianDate(order.OrderDate);
            txtAdress.Text = customer.Address;
            txtDescription.Text = order.OrderDescription;
            txtOrderID.Text = orderID.ToString();
            txtEmployee.Text = emp.FirstName + " " + emp.LastName + "  |  " + emp.UserName;
        }
        private void BindFood()
        {
            var foods = new FoodRepository().GetAll();
            foods.Insert(0, new FoodListItem { FoodID = -1, FoodName = "غذا را انتخاب کنید", UnitPrice = 0 });
            cmbFood.DisplayMember = "FoodName";
            cmbFood.ValueMember = "FoodID";
            cmbFood.DataSource = foods;
        }

        private void ClearOrderItemsForm()
        {
            cmbFood.SelectedIndex = 0;
            nmrQuantity.Value = 0;
            lblPrice.Text = "0";
            grid.Focus();
        }

        private void nmrQuantity_ValueChanged(object sender, EventArgs e)
        {
            int quantity = (int)nmrQuantity.Value;

            if (quantity == 0 || cmbFood.SelectedIndex == 0 || cmbFood.SelectedIndex == -1)
            {
                lblTotalPrice.Text = "0";
            }
            else
            {
                int unitPrice = Convert.ToInt32(lblPrice.Text);
                int totalPrice = Convert.ToInt32(quantity * unitPrice);
                lblTotalPrice.Text = totalPrice.ToString();
            }
        }

        private void cmbFood_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFood.SelectedIndex != 0)
            {
                var food = repoFood.Get((int)cmbFood.SelectedValue);
                lblPrice.Text = food.UnitPrice.ToString();
            }
            nmrQuantity.Value = 0;
        }

        private void btnAddFood_Click(object sender, EventArgs e)
        {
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
            try
            {
                int foodID = (int)cmbFood.SelectedValue;
                OrderDetail orderDetails;
                if (repoOrder.ItemExistInOrderItems(orderID, foodID))
                {
                    var OldOrderDetails = repoOrder.ExistFoodInOrder(orderID, foodID);
                    OldOrderDetails.Quantity += (int)nmrQuantity.Value;
                    OldOrderDetails.TotalPrice += Convert.ToInt32(lblTotalPrice.Text);
                    orderDetails = OldOrderDetails;
                    if (repoOrder.UpdateOrderItem(orderDetails))
                    {
                        BindGrid();
                        ClearOrderItemsForm();
                        return;
                    }
                    MessageBox.Show("خطا", "خطایی رخ داد محصول ثبت نشد");
                    return;
                }
                orderDetails = new OrderDetail
                {
                    OrderID = orderID,
                    FoodID = foodID,
                    UnitPrice = Convert.ToInt32(lblPrice.Text),
                    Quantity = (int)nmrQuantity.Value,
                    TotalPrice = Convert.ToInt32(lblTotalPrice.Text),
                };

                repoOrder.RegisterOrderDetails(orderDetails);
                BindGrid();
                ClearOrderItemsForm();
            }
            catch
            {
                MessageBox.Show("خطا", "خطایی رخ داد محصول ثبت نشد");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int foodID = (int)cmbFood.SelectedValue;

            if (repoOrder.ItemExistInOrderItems(orderID, foodID) && orderItem.FoodID != foodID)
            {
                MessageBox.Show("پیام سیستم", $"محصول انتخاب شده در لیست اقلام این فاکتور موجود است\n\nلطفا از ویرایش استفاده کنید");
                return;
            }
            if (cmbFood.SelectedIndex <= 0)
            {
                MessageBox.Show("لطفا یک خوراک انتخاب کنید", "هشدار");
                return;
            }
            if (nmrQuantity.Value == 0)
            {
                repoOrder.RemoveOrderDetails(orderDetailsID);
                BindGrid();
                GotoAddNewMode();
                ClearOrderItemsForm();
                return;
            }
            OrderDetail orderDetails = new OrderDetail
            {
                OrderDetailsID = orderDetailsID,
                OrderID = orderID,
                FoodID = foodID,
                UnitPrice = Convert.ToInt32(lblPrice.Text),
                Quantity = (int)nmrQuantity.Value,
                TotalPrice = Convert.ToInt32(lblTotalPrice.Text),
            };

            if (repoOrder.UpdateOrderItem(orderDetails))
            {
                BindGrid();
                GotoAddNewMode();
                ClearOrderItemsForm();
                return;
            }

            MessageBox.Show("خطا", $"خطایی رخ داد\n\nمحصول ویرایش نشد");
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            GotoAddNewMode();
            ClearOrderItemsForm();
        }

        private void grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            orderDetailsID = Convert.ToInt32(grid.Rows[e.RowIndex].Cells[0].Value);

            if (e.ColumnIndex == 7)
            {
                orderItem = repoOrder.GetOrderItemByOrderDetailsID(orderDetailsID);
                cmbFood.SelectedValue = orderItem.FoodID;
                nmrQuantity.Value = orderItem.Quantity;
                GotoEditMode();
            }
            if (e.ColumnIndex == 8)
            {
                if (MessageBox.Show("آیا مطمئنید؟", "هشدار", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    bool result = repoOrder.RemoveOrderItem(orderDetailsID);
                    if (result) BindGrid();
                    else MessageBox.Show("خطا", "حذف موفق نبود");
                }
            }
        }

        private void grid_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            int TotalPriceSum = 0;
            int TotalTax = 0;
            int FinalPrice = 0;

            foreach (DataGridViewRow row in grid.Rows)
            {
                TotalPriceSum += Convert.ToInt32(row.Cells[6].Value);
            }

            TotalTax = TotalPriceSum * 9 / 100;
            FinalPrice = TotalTax + TotalPriceSum;

            txtTotalPriceSum.Text = TotalPriceSum.ToString();
            txtTotalTax.Text = TotalTax.ToString();
            txtFinalPrice.Text = FinalPrice.ToString();
        }
    }
}
