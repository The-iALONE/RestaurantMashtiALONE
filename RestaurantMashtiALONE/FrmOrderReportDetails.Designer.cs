namespace RestaurantMashtiALONE
{
    partial class FrmOrderReportDetails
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlOrderDetails = new System.Windows.Forms.Panel();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblTotalPrice = new System.Windows.Forms.Label();
            this.nmrQuantity = new System.Windows.Forms.NumericUpDown();
            this.btnAddFood = new System.Windows.Forms.Button();
            this.lblPrice = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.cmbFood = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.pnlOrder = new System.Windows.Forms.Panel();
            this.faOrderDate = new FarsiLibrary.Win.Controls.FADatePicker();
            this.txtAdress = new System.Windows.Forms.TextBox();
            this.txtEmployee = new System.Windows.Forms.TextBox();
            this.txtOrderID = new System.Windows.Forms.TextBox();
            this.txtCustomerCode = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtTell = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtMobile = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.grid = new System.Windows.Forms.DataGridView();
            this.clmnOrderDetailsID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmnOrderID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmnFoodID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmnFoodName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmnQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmnFoodPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmTotalPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmnEdit = new System.Windows.Forms.DataGridViewButtonColumn();
            this.clmnDelete = new System.Windows.Forms.DataGridViewButtonColumn();
            this.txtTotalPriceSum = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtTotalTax = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txtFinalPrice = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.pnlOrderDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nmrQuantity)).BeginInit();
            this.pnlOrder.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlOrderDetails
            // 
            this.pnlOrderDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOrderDetails.Controls.Add(this.btnUpdate);
            this.pnlOrderDetails.Controls.Add(this.btnCancel);
            this.pnlOrderDetails.Controls.Add(this.lblTotalPrice);
            this.pnlOrderDetails.Controls.Add(this.nmrQuantity);
            this.pnlOrderDetails.Controls.Add(this.btnAddFood);
            this.pnlOrderDetails.Controls.Add(this.lblPrice);
            this.pnlOrderDetails.Controls.Add(this.label9);
            this.pnlOrderDetails.Controls.Add(this.label10);
            this.pnlOrderDetails.Controls.Add(this.cmbFood);
            this.pnlOrderDetails.Controls.Add(this.label11);
            this.pnlOrderDetails.Controls.Add(this.label12);
            this.pnlOrderDetails.Location = new System.Drawing.Point(62, 243);
            this.pnlOrderDetails.Margin = new System.Windows.Forms.Padding(5);
            this.pnlOrderDetails.Name = "pnlOrderDetails";
            this.pnlOrderDetails.Size = new System.Drawing.Size(1196, 164);
            this.pnlOrderDetails.TabIndex = 25;
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(62)))), ((int)(((byte)(70)))));
            this.btnUpdate.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.ForeColor = System.Drawing.Color.Snow;
            this.btnUpdate.Location = new System.Drawing.Point(31, 22);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(5);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(123, 54);
            this.btnUpdate.TabIndex = 26;
            this.btnUpdate.Text = "ویرایش";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(62)))), ((int)(((byte)(70)))));
            this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.ForeColor = System.Drawing.Color.Snow;
            this.btnCancel.Location = new System.Drawing.Point(31, 86);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(5);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(123, 54);
            this.btnCancel.TabIndex = 27;
            this.btnCancel.Text = "بی خیال";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lblTotalPrice
            // 
            this.lblTotalPrice.AutoSize = true;
            this.lblTotalPrice.ForeColor = System.Drawing.Color.Snow;
            this.lblTotalPrice.Location = new System.Drawing.Point(380, 89);
            this.lblTotalPrice.Margin = new System.Windows.Forms.Padding(9, 0, 9, 0);
            this.lblTotalPrice.Name = "lblTotalPrice";
            this.lblTotalPrice.Size = new System.Drawing.Size(0, 20);
            this.lblTotalPrice.TabIndex = 25;
            // 
            // nmrQuantity
            // 
            this.nmrQuantity.Location = new System.Drawing.Point(635, 87);
            this.nmrQuantity.Margin = new System.Windows.Forms.Padding(5);
            this.nmrQuantity.Name = "nmrQuantity";
            this.nmrQuantity.Size = new System.Drawing.Size(153, 26);
            this.nmrQuantity.TabIndex = 24;
            this.nmrQuantity.ValueChanged += new System.EventHandler(this.nmrQuantity_ValueChanged);
            // 
            // btnAddFood
            // 
            this.btnAddFood.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(62)))), ((int)(((byte)(70)))));
            this.btnAddFood.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAddFood.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddFood.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.btnAddFood.ForeColor = System.Drawing.Color.Snow;
            this.btnAddFood.Location = new System.Drawing.Point(180, 55);
            this.btnAddFood.Margin = new System.Windows.Forms.Padding(5);
            this.btnAddFood.Name = "btnAddFood";
            this.btnAddFood.Size = new System.Drawing.Size(123, 54);
            this.btnAddFood.TabIndex = 25;
            this.btnAddFood.Text = "ثبت جدید";
            this.btnAddFood.UseVisualStyleBackColor = false;
            this.btnAddFood.Click += new System.EventHandler(this.btnAddFood_Click);
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.ForeColor = System.Drawing.Color.Snow;
            this.lblPrice.Location = new System.Drawing.Point(510, 93);
            this.lblPrice.Margin = new System.Windows.Forms.Padding(9, 0, 9, 0);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(0, 20);
            this.lblPrice.TabIndex = 18;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.Color.Snow;
            this.label9.Location = new System.Drawing.Point(510, 26);
            this.label9.Margin = new System.Windows.Forms.Padding(9, 0, 9, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(33, 20);
            this.label9.TabIndex = 17;
            this.label9.Text = "قیمت";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.ForeColor = System.Drawing.Color.Snow;
            this.label10.Location = new System.Drawing.Point(685, 23);
            this.label10.Margin = new System.Windows.Forms.Padding(9, 0, 9, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(33, 20);
            this.label10.TabIndex = 19;
            this.label10.Text = "تعداد";
            // 
            // cmbFood
            // 
            this.cmbFood.FormattingEnabled = true;
            this.cmbFood.Location = new System.Drawing.Point(844, 87);
            this.cmbFood.Margin = new System.Windows.Forms.Padding(5);
            this.cmbFood.Name = "cmbFood";
            this.cmbFood.Size = new System.Drawing.Size(312, 28);
            this.cmbFood.TabIndex = 16;
            this.cmbFood.SelectedIndexChanged += new System.EventHandler(this.cmbFood_SelectedIndexChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.ForeColor = System.Drawing.Color.Snow;
            this.label11.Location = new System.Drawing.Point(1049, 24);
            this.label11.Margin = new System.Windows.Forms.Padding(9, 0, 9, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(65, 20);
            this.label11.TabIndex = 15;
            this.label11.Text = "انتخاب غذا";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.ForeColor = System.Drawing.Color.Snow;
            this.label12.Location = new System.Drawing.Point(380, 23);
            this.label12.Margin = new System.Windows.Forms.Padding(9, 0, 9, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(47, 20);
            this.label12.TabIndex = 21;
            this.label12.Text = "جمع کل";
            // 
            // pnlOrder
            // 
            this.pnlOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(29)))), ((int)(((byte)(36)))));
            this.pnlOrder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOrder.Controls.Add(this.faOrderDate);
            this.pnlOrder.Controls.Add(this.txtAdress);
            this.pnlOrder.Controls.Add(this.txtEmployee);
            this.pnlOrder.Controls.Add(this.txtOrderID);
            this.pnlOrder.Controls.Add(this.txtCustomerCode);
            this.pnlOrder.Controls.Add(this.label6);
            this.pnlOrder.Controls.Add(this.label18);
            this.pnlOrder.Controls.Add(this.txtDescription);
            this.pnlOrder.Controls.Add(this.label1);
            this.pnlOrder.Controls.Add(this.label8);
            this.pnlOrder.Controls.Add(this.label7);
            this.pnlOrder.Controls.Add(this.label2);
            this.pnlOrder.Controls.Add(this.label5);
            this.pnlOrder.Controls.Add(this.txtName);
            this.pnlOrder.Controls.Add(this.txtTell);
            this.pnlOrder.Controls.Add(this.label3);
            this.pnlOrder.Controls.Add(this.label4);
            this.pnlOrder.Controls.Add(this.txtMobile);
            this.pnlOrder.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.pnlOrder.Location = new System.Drawing.Point(18, 12);
            this.pnlOrder.Name = "pnlOrder";
            this.pnlOrder.Size = new System.Drawing.Size(1310, 161);
            this.pnlOrder.TabIndex = 27;
            // 
            // faOrderDate
            // 
            this.faOrderDate.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.faOrderDate.IsDisabled = true;
            this.faOrderDate.IsReadonly = true;
            this.faOrderDate.Location = new System.Drawing.Point(16, 18);
            this.faOrderDate.Name = "faOrderDate";
            this.faOrderDate.Readonly = true;
            this.faOrderDate.Size = new System.Drawing.Size(212, 34);
            this.faOrderDate.TabIndex = 11;
            this.faOrderDate.Theme = FarsiLibrary.Win.Enums.ThemeTypes.WindowsXP;
            // 
            // txtAdress
            // 
            this.txtAdress.Enabled = false;
            this.txtAdress.Location = new System.Drawing.Point(850, 69);
            this.txtAdress.Multiline = true;
            this.txtAdress.Name = "txtAdress";
            this.txtAdress.ReadOnly = true;
            this.txtAdress.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtAdress.Size = new System.Drawing.Size(362, 72);
            this.txtAdress.TabIndex = 11;
            // 
            // txtEmployee
            // 
            this.txtEmployee.Enabled = false;
            this.txtEmployee.Location = new System.Drawing.Point(16, 108);
            this.txtEmployee.Name = "txtEmployee";
            this.txtEmployee.ReadOnly = true;
            this.txtEmployee.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtEmployee.Size = new System.Drawing.Size(214, 26);
            this.txtEmployee.TabIndex = 11;
            // 
            // txtOrderID
            // 
            this.txtOrderID.Enabled = false;
            this.txtOrderID.Location = new System.Drawing.Point(16, 64);
            this.txtOrderID.Name = "txtOrderID";
            this.txtOrderID.ReadOnly = true;
            this.txtOrderID.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtOrderID.Size = new System.Drawing.Size(214, 26);
            this.txtOrderID.TabIndex = 11;
            // 
            // txtCustomerCode
            // 
            this.txtCustomerCode.Enabled = false;
            this.txtCustomerCode.Location = new System.Drawing.Point(321, 18);
            this.txtCustomerCode.Name = "txtCustomerCode";
            this.txtCustomerCode.ReadOnly = true;
            this.txtCustomerCode.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtCustomerCode.Size = new System.Drawing.Size(123, 26);
            this.txtCustomerCode.TabIndex = 11;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(720, 72);
            this.label6.Name = "label6";
            this.label6.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label6.Size = new System.Drawing.Size(108, 20);
            this.label6.TabIndex = 12;
            this.label6.Text = "توضیحات سفارش:";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.ForeColor = System.Drawing.Color.White;
            this.label18.Location = new System.Drawing.Point(236, 111);
            this.label18.Name = "label18";
            this.label18.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label18.Size = new System.Drawing.Size(45, 20);
            this.label18.TabIndex = 0;
            this.label18.Text = "کارمند:";
            // 
            // txtDescription
            // 
            this.txtDescription.Enabled = false;
            this.txtDescription.Location = new System.Drawing.Point(392, 69);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ReadOnly = true;
            this.txtDescription.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtDescription.Size = new System.Drawing.Size(322, 72);
            this.txtDescription.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(236, 67);
            this.label1.Name = "label1";
            this.label1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label1.Size = new System.Drawing.Size(81, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "شماره فاکتور:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(234, 22);
            this.label8.Name = "label8";
            this.label8.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label8.Size = new System.Drawing.Size(79, 20);
            this.label8.TabIndex = 0;
            this.label8.Text = "تاریخ فاکتور:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(450, 21);
            this.label7.Name = "label7";
            this.label7.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label7.Size = new System.Drawing.Size(66, 20);
            this.label7.TabIndex = 0;
            this.label7.Text = "کد اشتراک:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(1218, 22);
            this.label2.Name = "label2";
            this.label2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label2.Size = new System.Drawing.Size(66, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "نام مشتری:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(1218, 69);
            this.label5.Name = "label5";
            this.label5.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label5.Size = new System.Drawing.Size(43, 20);
            this.label5.TabIndex = 0;
            this.label5.Text = "آدرس:";
            // 
            // txtName
            // 
            this.txtName.Enabled = false;
            this.txtName.Location = new System.Drawing.Point(1027, 18);
            this.txtName.Name = "txtName";
            this.txtName.ReadOnly = true;
            this.txtName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtName.Size = new System.Drawing.Size(185, 26);
            this.txtName.TabIndex = 11;
            // 
            // txtTell
            // 
            this.txtTell.Enabled = false;
            this.txtTell.Location = new System.Drawing.Point(534, 18);
            this.txtTell.Name = "txtTell";
            this.txtTell.ReadOnly = true;
            this.txtTell.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtTell.Size = new System.Drawing.Size(180, 26);
            this.txtTell.TabIndex = 11;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(962, 20);
            this.label3.Name = "label3";
            this.label3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label3.Size = new System.Drawing.Size(45, 20);
            this.label3.TabIndex = 0;
            this.label3.Text = "موبایل:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(720, 21);
            this.label4.Name = "label4";
            this.label4.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label4.Size = new System.Drawing.Size(33, 20);
            this.label4.TabIndex = 0;
            this.label4.Text = "تلفن:";
            // 
            // txtMobile
            // 
            this.txtMobile.Enabled = false;
            this.txtMobile.Location = new System.Drawing.Point(774, 18);
            this.txtMobile.Name = "txtMobile";
            this.txtMobile.ReadOnly = true;
            this.txtMobile.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtMobile.Size = new System.Drawing.Size(180, 26);
            this.txtMobile.TabIndex = 11;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(29)))), ((int)(((byte)(36)))));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.grid);
            this.panel2.Controls.Add(this.txtTotalPriceSum);
            this.panel2.Controls.Add(this.label14);
            this.panel2.Controls.Add(this.txtTotalTax);
            this.panel2.Controls.Add(this.label15);
            this.panel2.Controls.Add(this.txtFinalPrice);
            this.panel2.Controls.Add(this.label16);
            this.panel2.Controls.Add(this.label17);
            this.panel2.Location = new System.Drawing.Point(18, 459);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1310, 413);
            this.panel2.TabIndex = 28;
            // 
            // grid
            // 
            this.grid.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(62)))), ((int)(((byte)(70)))));
            this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clmnOrderDetailsID,
            this.clmnOrderID,
            this.clmnFoodID,
            this.clmnFoodName,
            this.clmnQuantity,
            this.clmnFoodPrice,
            this.clmTotalPrice,
            this.clmnEdit,
            this.clmnDelete});
            this.grid.Cursor = System.Windows.Forms.Cursors.Hand;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(29)))), ((int)(((byte)(36)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grid.DefaultCellStyle = dataGridViewCellStyle1;
            this.grid.Location = new System.Drawing.Point(416, 41);
            this.grid.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grid.Name = "grid";
            this.grid.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grid.RowTemplate.Height = 35;
            this.grid.RowTemplate.ReadOnly = true;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(881, 360);
            this.grid.TabIndex = 15;
            this.grid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_CellContentClick);
            this.grid.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.grid_DataBindingComplete);
            // 
            // clmnOrderDetailsID
            // 
            this.clmnOrderDetailsID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.clmnOrderDetailsID.DataPropertyName = "OrderDetailsID";
            this.clmnOrderDetailsID.FillWeight = 1F;
            this.clmnOrderDetailsID.HeaderText = "شناسه";
            this.clmnOrderDetailsID.Name = "clmnOrderDetailsID";
            this.clmnOrderDetailsID.ReadOnly = true;
            this.clmnOrderDetailsID.Visible = false;
            // 
            // clmnOrderID
            // 
            this.clmnOrderID.DataPropertyName = "OrderID";
            this.clmnOrderID.HeaderText = "شناسه فاکتور";
            this.clmnOrderID.Name = "clmnOrderID";
            this.clmnOrderID.ReadOnly = true;
            this.clmnOrderID.Visible = false;
            this.clmnOrderID.Width = 77;
            // 
            // clmnFoodID
            // 
            this.clmnFoodID.DataPropertyName = "FoodID";
            this.clmnFoodID.HeaderText = "شناسه محصول";
            this.clmnFoodID.Name = "clmnFoodID";
            this.clmnFoodID.ReadOnly = true;
            this.clmnFoodID.Visible = false;
            this.clmnFoodID.Width = 141;
            // 
            // clmnFoodName
            // 
            this.clmnFoodName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.clmnFoodName.DataPropertyName = "FoodName";
            this.clmnFoodName.FillWeight = 5F;
            this.clmnFoodName.HeaderText = "نام محصول";
            this.clmnFoodName.Name = "clmnFoodName";
            // 
            // clmnQuantity
            // 
            this.clmnQuantity.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.clmnQuantity.DataPropertyName = "Quantity";
            this.clmnQuantity.FillWeight = 2F;
            this.clmnQuantity.HeaderText = "تعداد";
            this.clmnQuantity.Name = "clmnQuantity";
            // 
            // clmnFoodPrice
            // 
            this.clmnFoodPrice.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.clmnFoodPrice.DataPropertyName = "UnitPrice";
            this.clmnFoodPrice.FillWeight = 4F;
            this.clmnFoodPrice.HeaderText = "قیمت";
            this.clmnFoodPrice.Name = "clmnFoodPrice";
            // 
            // clmTotalPrice
            // 
            this.clmTotalPrice.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.clmTotalPrice.DataPropertyName = "TotalPrice";
            this.clmTotalPrice.FillWeight = 4F;
            this.clmTotalPrice.HeaderText = "جمع کل";
            this.clmTotalPrice.Name = "clmTotalPrice";
            // 
            // clmnEdit
            // 
            this.clmnEdit.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.clmnEdit.FillWeight = 2F;
            this.clmnEdit.HeaderText = "ویرایش";
            this.clmnEdit.Name = "clmnEdit";
            this.clmnEdit.ReadOnly = true;
            this.clmnEdit.Text = "ویرایش";
            this.clmnEdit.UseColumnTextForButtonValue = true;
            // 
            // clmnDelete
            // 
            this.clmnDelete.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.clmnDelete.FillWeight = 2F;
            this.clmnDelete.HeaderText = "حذف";
            this.clmnDelete.Name = "clmnDelete";
            this.clmnDelete.ReadOnly = true;
            this.clmnDelete.Text = "حذف";
            this.clmnDelete.UseColumnTextForButtonValue = true;
            // 
            // txtTotalPriceSum
            // 
            this.txtTotalPriceSum.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTotalPriceSum.Location = new System.Drawing.Point(16, 41);
            this.txtTotalPriceSum.Name = "txtTotalPriceSum";
            this.txtTotalPriceSum.ReadOnly = true;
            this.txtTotalPriceSum.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtTotalPriceSum.Size = new System.Drawing.Size(214, 26);
            this.txtTotalPriceSum.TabIndex = 11;
            this.txtTotalPriceSum.Text = "0";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(239, 109);
            this.label14.Name = "label14";
            this.label14.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label14.Size = new System.Drawing.Size(171, 20);
            this.label14.TabIndex = 0;
            this.label14.Text = "مالیات بر ارزش افزوده (%9):";
            // 
            // txtTotalTax
            // 
            this.txtTotalTax.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTotalTax.Location = new System.Drawing.Point(16, 106);
            this.txtTotalTax.Name = "txtTotalTax";
            this.txtTotalTax.ReadOnly = true;
            this.txtTotalTax.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtTotalTax.Size = new System.Drawing.Size(214, 26);
            this.txtTotalTax.TabIndex = 11;
            this.txtTotalTax.Text = "0";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.Transparent;
            this.label15.ForeColor = System.Drawing.Color.White;
            this.label15.Location = new System.Drawing.Point(239, 174);
            this.label15.Name = "label15";
            this.label15.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label15.Size = new System.Drawing.Size(77, 20);
            this.label15.TabIndex = 0;
            this.label15.Text = "قابل پرداخت:";
            // 
            // txtFinalPrice
            // 
            this.txtFinalPrice.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFinalPrice.Location = new System.Drawing.Point(16, 171);
            this.txtFinalPrice.Name = "txtFinalPrice";
            this.txtFinalPrice.ReadOnly = true;
            this.txtFinalPrice.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtFinalPrice.Size = new System.Drawing.Size(214, 26);
            this.txtFinalPrice.TabIndex = 11;
            this.txtFinalPrice.Text = "0";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.BackColor = System.Drawing.Color.Transparent;
            this.label16.ForeColor = System.Drawing.Color.White;
            this.label16.Location = new System.Drawing.Point(239, 44);
            this.label16.Name = "label16";
            this.label16.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label16.Size = new System.Drawing.Size(78, 20);
            this.label16.TabIndex = 0;
            this.label16.Text = "جمع کل اقلام:";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.BackColor = System.Drawing.Color.Transparent;
            this.label17.ForeColor = System.Drawing.Color.White;
            this.label17.Location = new System.Drawing.Point(1205, 7);
            this.label17.Name = "label17";
            this.label17.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label17.Size = new System.Drawing.Size(85, 20);
            this.label17.TabIndex = 0;
            this.label17.Text = "{اقلام سفارش}";
            // 
            // FrmOrderReportDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(40)))), ((int)(((byte)(49)))));
            this.ClientSize = new System.Drawing.Size(1346, 884);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.pnlOrder);
            this.Controls.Add(this.pnlOrderDetails);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "FrmOrderReportDetails";
            this.Text = "جزئیات سفارش";
            this.Load += new System.EventHandler(this.FrmOrderReportDetails_Load);
            this.pnlOrderDetails.ResumeLayout(false);
            this.pnlOrderDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nmrQuantity)).EndInit();
            this.pnlOrder.ResumeLayout(false);
            this.pnlOrder.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnlOrderDetails;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblTotalPrice;
        private System.Windows.Forms.NumericUpDown nmrQuantity;
        private System.Windows.Forms.Button btnAddFood;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cmbFood;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Panel pnlOrder;
        private FarsiLibrary.Win.Controls.FADatePicker faOrderDate;
        private System.Windows.Forms.TextBox txtAdress;
        private System.Windows.Forms.TextBox txtEmployee;
        private System.Windows.Forms.TextBox txtOrderID;
        private System.Windows.Forms.TextBox txtCustomerCode;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtTell;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtMobile;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.TextBox txtTotalPriceSum;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtTotalTax;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtFinalPrice;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmnOrderDetailsID;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmnOrderID;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmnFoodID;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmnFoodName;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmnQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmnFoodPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmTotalPrice;
        private System.Windows.Forms.DataGridViewButtonColumn clmnEdit;
        private System.Windows.Forms.DataGridViewButtonColumn clmnDelete;
    }
}