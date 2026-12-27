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

namespace RestaurantMashtiALONE
{
    public partial class frmFood : Form
    {
        FoodRepository repo = new FoodRepository();
        private int id;
        #region DateBinder
        private void BindGrid()
        {
            gridFoods.AutoGenerateColumns = false;
            gridFoods.DataSource = null;
            gridFoods.DataSource = repo.GetAll();
        }

        private void BindCat()
        {
            CategoryRepository categoryRepo = new CategoryRepository();
            List<Category> categories = categoryRepo.GetAll();
            categories.Insert(0,new Category { CategoryID = -1, CategoryName= "لطفا انتخاب کنید!"});
            cmbCategory.DisplayMember = "CategoryName";
            cmbCategory.ValueMember = "CategoryID";
            cmbCategory.DataSource = categories;
        }

        private void clearForm()
        {
            txtFoodName.Text = "";
            cmbCategory.SelectedIndex = -1;
            txtUnitPrice.Text = "";
            txtIngredients.Text = "";
        }

        private void Search()
        {

        }

        #endregion
        #region utility
        private void GoToAddMode()
        {
            btnAddNew.Enabled = true;
            btnCancel.Enabled = false;
            btnUpdate.Enabled = false;
        }
        private void GoToEditMode()
        {
            btnAddNew.Enabled = false;
            btnCancel.Enabled = true;
            btnUpdate.Enabled = true;
        }
        #endregion
        public frmFood()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void frmFood_Load(object sender, EventArgs e)
        {
            BindGrid();
            BindCat();
            GoToAddMode();
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            err.Clear();
            int CatID = Convert.ToInt32(cmbCategory.SelectedValue);
            if (CatID == -1)
            {
                err.SetError(cmbCategory, "لطفا یک رده انتخاب کنید!");
                return;
            }
            try
            {
                int p = Convert.ToInt32(txtUnitPrice.Text);
            }
            catch
            {
                err.SetError(txtUnitPrice, "قیمت باید به عدد باشد");
                return;
            }
            Food food = new Food
            {
                CategoryID = CatID,
                FoodName = txtFoodName.Text,
                Ingredients = txtIngredients.Text,
                UnitPrice = Convert.ToInt32(txtUnitPrice.Text)
            };
            repo.Add(food);
            clearForm();
            BindGrid();
            BindCat();
        }

        private void gridFoods_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            id = Convert.ToInt32(gridFoods.Rows[e.RowIndex].Cells[0].Value);
            if (e.ColumnIndex == 5)
            {
                var food = repo.Get(id);
                GoToEditMode();
                txtFoodName.Text = food.FoodName;
                cmbCategory.SelectedValue = food.CategoryID;
                txtIngredients.Text = food.Ingredients;
                txtUnitPrice.Text = Convert.ToString(food.UnitPrice);
                txtFoodName.Focus();
            }
            if (e.ColumnIndex == 6)
            {
                if (MessageBox.Show("آیا مطمئن هستید؟", "هشدار", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    bool hasOrder = repo.HasOrder(id);
                    if (hasOrder == true)
                    {
                        MessageBox.Show("فاکتوری برای این کالا صادر شده است");
                        return;
                    }
                    bool s = repo.Remove(id);
                    if (s == true)
                    {
                        BindGrid();
                        BindCat();
                    }
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            err.Clear();
            int CatID = Convert.ToInt32(cmbCategory.SelectedValue);
            if (CatID == -1)
            {
                err.SetError(cmbCategory, "لطفا یک رده انتخاب کنید!");
                return;
            }
            try
            {
                int p = Convert.ToInt32(txtUnitPrice.Text);
            }
            catch
            {
                err.SetError(txtUnitPrice, "قیمت باید به عدد باشد");
                return;
            }
            Food food = new Food
            {
                CategoryID = CatID,
                FoodName = txtFoodName.Text,
                Ingredients = txtIngredients.Text,
                UnitPrice = Convert.ToInt32(txtUnitPrice.Text)
            };
            repo.Update(food);
            clearForm();
            GoToAddMode();
            BindGrid();
            BindCat();
        }
    }
}
