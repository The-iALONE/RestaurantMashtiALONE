using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using DataAccess;
using DomainModle.Models;

namespace RestaurantMashtiALONE
{
    public partial class frmCategory : Form
    {
        int id;
        private void GoToAddMode()
        {
            btnAddNew.Enabled = true;
            btnUpdate.Enabled = false;
            btnCancel.Enabled = false;
        }
        private void GoToEditMode()
        {
            btnAddNew.Enabled = false;
            btnUpdate.Enabled = true;
            btnCancel.Enabled = true;
        }
        private void clearForm()
        {
            txtCategoryName.Text = "";
            txtDescription.Text = "";
        }
        private void BindGrid() {
            gridCategories.AutoGenerateColumns = false;
            gridCategories.DataSource = null;
            CategoryRepository repo = new CategoryRepository();
            gridCategories.DataSource = repo.GetAll();
        }
        public frmCategory()
        {
            InitializeComponent();
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            CategoryRepository repo = new CategoryRepository();
            Category cat = new Category { CategoryName = txtCategoryName.Text, Description = txtDescription.Text};
            repo.Add(cat);
            clearForm();
            BindGrid();
        }

        private void frmCategory_Load(object sender, EventArgs e)
        {
            GoToAddMode();
            BindGrid();
        }

        private void gridCategories_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            id = Convert.ToInt32(gridCategories.Rows[e.RowIndex].Cells[0].Value);
            if (e.ColumnIndex == 3)
            {
                CategoryRepository repo = new CategoryRepository();
                Category catregory = repo.Get(id);
                txtCategoryName.Text = catregory.CategoryName;
                txtDescription.Text = catregory.Description;
                GoToEditMode();
            }
            if (e.ColumnIndex == 4) {
                if (MessageBox.Show("آیا مطمئن هستید؟", "هشدار", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    CategoryRepository repo = new CategoryRepository();
                    bool hasFood = repo.HasFood(id);
                    if (!hasFood)
                    {
                        repo.Remove(id);
                        BindGrid();
                    }
                    else
                    {
                        MessageBox.Show("این رده دارای کالای زیر مجموعه است");
                    }
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            CategoryRepository repo = new CategoryRepository();
            Category cat = new Category {CategoryID = id, CategoryName = txtCategoryName.Text, Description = txtDescription.Text };
            repo.Update(cat);
            clearForm();
            BindGrid();
            GoToAddMode();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            clearForm();
            GoToAddMode();
        }
    }
}
