namespace RestaurantMashtiALONE
{
    partial class frmOrderReports
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.grid = new System.Windows.Forms.DataGridView();
            this.clmnOrderID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmnOrderDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmnCustomerID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmnCustomerFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmnCustomerTell = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmnEmployeeID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmnEmployeeFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmnFinalPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmnShowMore = new System.Windows.Forms.DataGridViewButtonColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.faFromDate = new FarsiLibrary.Win.Controls.FADatePicker();
            this.faToDate = new FarsiLibrary.Win.Controls.FADatePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.txtOrderID = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbEmployee = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtSearchCustomer = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.lstCustomer = new System.Windows.Forms.ListBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnResetGrid = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            // 
            // grid
            // 
            this.grid.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(40)))), ((int)(((byte)(49)))));
            this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clmnOrderID,
            this.clmnOrderDate,
            this.clmnCustomerID,
            this.clmnCustomerFullName,
            this.clmnCustomerTell,
            this.clmnEmployeeID,
            this.clmnEmployeeFullName,
            this.clmnFinalPrice,
            this.clmnShowMore});
            this.grid.Location = new System.Drawing.Point(447, 0);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(850, 602);
            this.grid.TabIndex = 0;
            this.grid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_CellContentClick);
            // 
            // clmnOrderID
            // 
            this.clmnOrderID.DataPropertyName = "OrderID";
            this.clmnOrderID.HeaderText = "شماره فاکتور";
            this.clmnOrderID.Name = "clmnOrderID";
            // 
            // clmnOrderDate
            // 
            this.clmnOrderDate.DataPropertyName = "OrderDate";
            this.clmnOrderDate.HeaderText = "تاریخ";
            this.clmnOrderDate.Name = "clmnOrderDate";
            // 
            // clmnCustomerID
            // 
            this.clmnCustomerID.DataPropertyName = "CustomerID";
            this.clmnCustomerID.HeaderText = "شناسه مشتری";
            this.clmnCustomerID.Name = "clmnCustomerID";
            this.clmnCustomerID.Visible = false;
            // 
            // clmnCustomerFullName
            // 
            this.clmnCustomerFullName.DataPropertyName = "CustomerFullName";
            this.clmnCustomerFullName.HeaderText = "نام مشتری";
            this.clmnCustomerFullName.Name = "clmnCustomerFullName";
            // 
            // clmnCustomerTell
            // 
            this.clmnCustomerTell.DataPropertyName = "CustomerTell";
            this.clmnCustomerTell.HeaderText = "تلفن";
            this.clmnCustomerTell.Name = "clmnCustomerTell";
            // 
            // clmnEmployeeID
            // 
            this.clmnEmployeeID.DataPropertyName = "EmployeeID";
            this.clmnEmployeeID.HeaderText = "شناسه کارمند";
            this.clmnEmployeeID.Name = "clmnEmployeeID";
            this.clmnEmployeeID.Visible = false;
            // 
            // clmnEmployeeFullName
            // 
            this.clmnEmployeeFullName.DataPropertyName = "EmployeeFullName";
            this.clmnEmployeeFullName.HeaderText = "کارمند";
            this.clmnEmployeeFullName.Name = "clmnEmployeeFullName";
            // 
            // clmnFinalPrice
            // 
            this.clmnFinalPrice.DataPropertyName = "FinalPrice";
            this.clmnFinalPrice.HeaderText = "مبلغ قابل پرداخت";
            this.clmnFinalPrice.Name = "clmnFinalPrice";
            // 
            // clmnShowMore
            // 
            this.clmnShowMore.HeaderText = "جزئیات";
            this.clmnShowMore.Name = "clmnShowMore";
            this.clmnShowMore.Text = "جزئیات";
            this.clmnShowMore.UseColumnTextForButtonValue = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Snow;
            this.label1.Location = new System.Drawing.Point(48, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 24);
            this.label1.TabIndex = 1;
            this.label1.Text = "از تاریخ:";
            // 
            // faFromDate
            // 
            this.faFromDate.Font = new System.Drawing.Font("Tahoma", 14F);
            this.faFromDate.Location = new System.Drawing.Point(132, 37);
            this.faFromDate.Multiline = true;
            this.faFromDate.Name = "faFromDate";
            this.faFromDate.Size = new System.Drawing.Size(156, 32);
            this.faFromDate.TabIndex = 2;
            this.faFromDate.SelectedDateTimeChanged += new System.EventHandler(this.faFromDate_SelectedDateTimeChanged);
            // 
            // faToDate
            // 
            this.faToDate.Font = new System.Drawing.Font("Tahoma", 14F);
            this.faToDate.Location = new System.Drawing.Point(132, 91);
            this.faToDate.Multiline = true;
            this.faToDate.Name = "faToDate";
            this.faToDate.Size = new System.Drawing.Size(156, 32);
            this.faToDate.TabIndex = 4;
            this.faToDate.SelectedDateTimeChanged += new System.EventHandler(this.faToDate_SelectedDateTimeChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Snow;
            this.label2.Location = new System.Drawing.Point(53, 94);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 24);
            this.label2.TabIndex = 3;
            this.label2.Text = "تا تاریخ:";
            // 
            // txtOrderID
            // 
            this.txtOrderID.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOrderID.Location = new System.Drawing.Point(132, 140);
            this.txtOrderID.Name = "txtOrderID";
            this.txtOrderID.Size = new System.Drawing.Size(156, 29);
            this.txtOrderID.TabIndex = 5;
            this.txtOrderID.TextChanged += new System.EventHandler(this.txtOrderID_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Snow;
            this.label3.Location = new System.Drawing.Point(21, 143);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(93, 24);
            this.label3.TabIndex = 6;
            this.label3.Text = "شماره فاکنور:";
            // 
            // cmbEmployee
            // 
            this.cmbEmployee.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEmployee.FormattingEnabled = true;
            this.cmbEmployee.Location = new System.Drawing.Point(132, 189);
            this.cmbEmployee.Name = "cmbEmployee";
            this.cmbEmployee.Size = new System.Drawing.Size(156, 32);
            this.cmbEmployee.TabIndex = 7;
            this.cmbEmployee.SelectedIndexChanged += new System.EventHandler(this.cmbEmployee_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Snow;
            this.label4.Location = new System.Drawing.Point(61, 192);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 24);
            this.label4.TabIndex = 8;
            this.label4.Text = "کارمند:";
            // 
            // txtSearchCustomer
            // 
            this.txtSearchCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchCustomer.Location = new System.Drawing.Point(93, 365);
            this.txtSearchCustomer.Name = "txtSearchCustomer";
            this.txtSearchCustomer.Size = new System.Drawing.Size(229, 29);
            this.txtSearchCustomer.TabIndex = 9;
            this.txtSearchCustomer.TextChanged += new System.EventHandler(this.txtSearchCustomer_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Snow;
            this.label5.Location = new System.Drawing.Point(23, 368);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(58, 24);
            this.label5.TabIndex = 10;
            this.label5.Text = "مشتری:";
            // 
            // lstCustomer
            // 
            this.lstCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstCustomer.FormattingEnabled = true;
            this.lstCustomer.ItemHeight = 24;
            this.lstCustomer.Location = new System.Drawing.Point(93, 394);
            this.lstCustomer.Name = "lstCustomer";
            this.lstCustomer.Size = new System.Drawing.Size(229, 100);
            this.lstCustomer.TabIndex = 11;
            this.lstCustomer.Visible = false;
            this.lstCustomer.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lstCustomer_MouseDoubleClick);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(62)))), ((int)(((byte)(70)))));
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(57, 526);
            this.btnClear.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(171, 47);
            this.btnClear.TabIndex = 12;
            this.btnClear.Text = "ریست فرم";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnResetGrid
            // 
            this.btnResetGrid.BackColor = System.Drawing.Color.Firebrick;
            this.btnResetGrid.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetGrid.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetGrid.ForeColor = System.Drawing.Color.Black;
            this.btnResetGrid.Location = new System.Drawing.Point(251, 526);
            this.btnResetGrid.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnResetGrid.Name = "btnResetGrid";
            this.btnResetGrid.Size = new System.Drawing.Size(174, 47);
            this.btnResetGrid.TabIndex = 13;
            this.btnResetGrid.Text = "رفرش جدول";
            this.btnResetGrid.UseVisualStyleBackColor = false;
            this.btnResetGrid.Click += new System.EventHandler(this.btnResetGrid_Click);
            // 
            // frmOrderReports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(40)))), ((int)(((byte)(49)))));
            this.ClientSize = new System.Drawing.Size(1296, 599);
            this.Controls.Add(this.btnResetGrid);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.lstCustomer);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtSearchCustomer);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cmbEmployee);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtOrderID);
            this.Controls.Add(this.faToDate);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.faFromDate);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.grid);
            this.Name = "frmOrderReports";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "گزارش جامع";
            this.Load += new System.EventHandler(this.frmOrderReports_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Label label1;
        private FarsiLibrary.Win.Controls.FADatePicker faFromDate;
        private FarsiLibrary.Win.Controls.FADatePicker faToDate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtOrderID;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbEmployee;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtSearchCustomer;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ListBox lstCustomer;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnResetGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmnOrderID;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmnOrderDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmnCustomerID;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmnCustomerFullName;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmnCustomerTell;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmnEmployeeID;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmnEmployeeFullName;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmnFinalPrice;
        private System.Windows.Forms.DataGridViewButtonColumn clmnShowMore;
    }
}