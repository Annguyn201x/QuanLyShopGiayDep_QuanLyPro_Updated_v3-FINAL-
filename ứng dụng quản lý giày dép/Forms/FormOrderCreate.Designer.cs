namespace ứng_dụng_quản_lý_giày_dép.Forms
{
    partial class FormOrderCreate
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpOrderInfo = new System.Windows.Forms.GroupBox();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.lblNote = new System.Windows.Forms.Label();
            this.dtpOrderDate = new System.Windows.Forms.DateTimePicker();
            this.lblDate = new System.Windows.Forms.Label();
            this.txtOrderCode = new System.Windows.Forms.TextBox();
            this.lblOrderCode = new System.Windows.Forms.Label();
            this.grpCustomerInfo = new System.Windows.Forms.GroupBox();
            this.txtCustAddress = new System.Windows.Forms.TextBox();
            this.lblCustAddress = new System.Windows.Forms.Label();
            this.txtCustPhone = new System.Windows.Forms.TextBox();
            this.lblCustPhone = new System.Windows.Forms.Label();
            this.txtCustName = new System.Windows.Forms.TextBox();
            this.lblCustName = new System.Windows.Forms.Label();
            this.cmbCustomer = new System.Windows.Forms.ComboBox();
            this.lblSelectCustomer = new System.Windows.Forms.Label();
            this.grpAddItem = new System.Windows.Forms.GroupBox();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.cmbProduct = new System.Windows.Forms.ComboBox();
            this.lblProduct = new System.Windows.Forms.Label();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.btnRemoveItem = new System.Windows.Forms.Button();
            this.pnlSummary = new System.Windows.Forms.Panel();
            this.lblFinalTotalVal = new System.Windows.Forms.Label();
            this.lblFinalTotalTitle = new System.Windows.Forms.Label();
            this.lblBulkDiscountAmountVal = new System.Windows.Forms.Label();
            this.lblBulkDiscountTitle = new System.Windows.Forms.Label();
            this.numBulkDiscount = new System.Windows.Forms.NumericUpDown();
            this.lblBulkDiscount = new System.Windows.Forms.Label();
            this.lblSubTotalVal = new System.Windows.Forms.Label();
            this.lblSubTotalTitle = new System.Windows.Forms.Label();
            this.lblTotalQtyVal = new System.Windows.Forms.Label();
            this.lblTotalQtyTitle = new System.Windows.Forms.Label();
            this.btnSaveOrder = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.grpOrderInfo.SuspendLayout();
            this.grpCustomerInfo.SuspendLayout();
            this.grpAddItem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            this.pnlSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numBulkDiscount)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(980, 55);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.lblTitle.Location = new System.Drawing.Point(20, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(342, 31);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "🛒 LẬP HÓA ĐƠN BÁN HÀNG";
            // 
            // grpOrderInfo
            // 
            this.grpOrderInfo.Controls.Add(this.txtNote);
            this.grpOrderInfo.Controls.Add(this.lblNote);
            this.grpOrderInfo.Controls.Add(this.dtpOrderDate);
            this.grpOrderInfo.Controls.Add(this.lblDate);
            this.grpOrderInfo.Controls.Add(this.txtOrderCode);
            this.grpOrderInfo.Controls.Add(this.lblOrderCode);
            this.grpOrderInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpOrderInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.grpOrderInfo.Location = new System.Drawing.Point(15, 65);
            this.grpOrderInfo.Name = "grpOrderInfo";
            this.grpOrderInfo.Size = new System.Drawing.Size(460, 160);
            this.grpOrderInfo.TabIndex = 1;
            this.grpOrderInfo.TabStop = false;
            this.grpOrderInfo.Text = "Thông Tin Đơn Hàng";
            // 
            // txtNote
            // 
            this.txtNote.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtNote.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNote.ForeColor = System.Drawing.Color.White;
            this.txtNote.Location = new System.Drawing.Point(110, 110);
            this.txtNote.Name = "txtNote";
            this.txtNote.Size = new System.Drawing.Size(330, 27);
            this.txtNote.TabIndex = 5;
            // 
            // lblNote
            // 
            this.lblNote.AutoSize = true;
            this.lblNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblNote.Location = new System.Drawing.Point(15, 113);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(66, 20);
            this.lblNote.TabIndex = 4;
            this.lblNote.Text = "Ghi chú:";
            // 
            // dtpOrderDate
            // 
            this.dtpOrderDate.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpOrderDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpOrderDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpOrderDate.Location = new System.Drawing.Point(110, 70);
            this.dtpOrderDate.Name = "dtpOrderDate";
            this.dtpOrderDate.Size = new System.Drawing.Size(330, 27);
            this.dtpOrderDate.TabIndex = 3;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblDate.Location = new System.Drawing.Point(15, 73);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(81, 20);
            this.lblDate.TabIndex = 2;
            this.lblDate.Text = "Ngày bán:";
            // 
            // txtOrderCode
            // 
            this.txtOrderCode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtOrderCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOrderCode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOrderCode.ForeColor = System.Drawing.Color.White;
            this.txtOrderCode.Location = new System.Drawing.Point(110, 30);
            this.txtOrderCode.Name = "txtOrderCode";
            this.txtOrderCode.ReadOnly = true;
            this.txtOrderCode.TabStop = false;
            this.txtOrderCode.Size = new System.Drawing.Size(330, 27);
            this.txtOrderCode.TabIndex = 1;
            // 
            // lblOrderCode
            // 
            this.lblOrderCode.AutoSize = true;
            this.lblOrderCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblOrderCode.Location = new System.Drawing.Point(15, 33);
            this.lblOrderCode.Name = "lblOrderCode";
            this.lblOrderCode.Size = new System.Drawing.Size(96, 20);
            this.lblOrderCode.TabIndex = 0;
            this.lblOrderCode.Text = "Mã hóa đơn:";
            // 
            // grpCustomerInfo
            // 
            this.grpCustomerInfo.Controls.Add(this.txtCustAddress);
            this.grpCustomerInfo.Controls.Add(this.lblCustAddress);
            this.grpCustomerInfo.Controls.Add(this.txtCustPhone);
            this.grpCustomerInfo.Controls.Add(this.lblCustPhone);
            this.grpCustomerInfo.Controls.Add(this.txtCustName);
            this.grpCustomerInfo.Controls.Add(this.lblCustName);
            this.grpCustomerInfo.Controls.Add(this.cmbCustomer);
            this.grpCustomerInfo.Controls.Add(this.lblSelectCustomer);
            this.grpCustomerInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpCustomerInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.grpCustomerInfo.Location = new System.Drawing.Point(495, 65);
            this.grpCustomerInfo.Name = "grpCustomerInfo";
            this.grpCustomerInfo.Size = new System.Drawing.Size(470, 160);
            this.grpCustomerInfo.TabIndex = 2;
            this.grpCustomerInfo.TabStop = false;
            this.grpCustomerInfo.Text = "Thông Tin Khách Hàng";
            // 
            // txtCustAddress
            // 
            this.txtCustAddress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtCustAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCustAddress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustAddress.ForeColor = System.Drawing.Color.White;
            this.txtCustAddress.Location = new System.Drawing.Point(135, 120);
            this.txtCustAddress.Name = "txtCustAddress";
            this.txtCustAddress.Size = new System.Drawing.Size(320, 27);
            this.txtCustAddress.TabIndex = 7;
            // 
            // lblCustAddress
            // 
            this.lblCustAddress.AutoSize = true;
            this.lblCustAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblCustAddress.Location = new System.Drawing.Point(15, 123);
            this.lblCustAddress.Name = "lblCustAddress";
            this.lblCustAddress.Size = new System.Drawing.Size(60, 20);
            this.lblCustAddress.TabIndex = 6;
            this.lblCustAddress.Text = "Địa chỉ:";
            // 
            // txtCustPhone
            // 
            this.txtCustPhone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtCustPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCustPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustPhone.ForeColor = System.Drawing.Color.White;
            this.txtCustPhone.Location = new System.Drawing.Point(300, 75);
            this.txtCustPhone.Name = "txtCustPhone";
            this.txtCustPhone.Size = new System.Drawing.Size(155, 27);
            this.txtCustPhone.TabIndex = 5;
            // 
            // lblCustPhone
            // 
            this.lblCustPhone.AutoSize = true;
            this.lblCustPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblCustPhone.Location = new System.Drawing.Point(255, 78);
            this.lblCustPhone.Name = "lblCustPhone";
            this.lblCustPhone.Size = new System.Drawing.Size(42, 20);
            this.lblCustPhone.TabIndex = 4;
            this.lblCustPhone.Text = "SĐT:";
            // 
            // txtCustName
            // 
            this.txtCustName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtCustName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCustName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustName.ForeColor = System.Drawing.Color.White;
            this.txtCustName.Location = new System.Drawing.Point(90, 75);
            this.txtCustName.Name = "txtCustName";
            this.txtCustName.Size = new System.Drawing.Size(155, 27);
            this.txtCustName.TabIndex = 3;
            // 
            // lblCustName
            // 
            this.lblCustName.AutoSize = true;
            this.lblCustName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblCustName.Location = new System.Drawing.Point(15, 78);
            this.lblCustName.Name = "lblCustName";
            this.lblCustName.Size = new System.Drawing.Size(63, 20);
            this.lblCustName.TabIndex = 2;
            this.lblCustName.Text = "Tên KH:";
            // 
            // cmbCustomer
            // 
            this.cmbCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCustomer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCustomer.ForeColor = System.Drawing.Color.White;
            this.cmbCustomer.FormattingEnabled = true;
            this.cmbCustomer.Location = new System.Drawing.Point(135, 30);
            this.cmbCustomer.Name = "cmbCustomer";
            this.cmbCustomer.Size = new System.Drawing.Size(320, 28);
            this.cmbCustomer.TabIndex = 1;
            this.cmbCustomer.SelectedIndexChanged += new System.EventHandler(this.cmbCustomer_SelectedIndexChanged);
            // 
            // lblSelectCustomer
            // 
            this.lblSelectCustomer.AutoSize = true;
            this.lblSelectCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblSelectCustomer.Location = new System.Drawing.Point(15, 33);
            this.lblSelectCustomer.Name = "lblSelectCustomer";
            this.lblSelectCustomer.Size = new System.Drawing.Size(117, 20);
            this.lblSelectCustomer.TabIndex = 0;
            this.lblSelectCustomer.Text = "Chọn khách cũ:";
            // 
            // grpAddItem
            // 
            this.grpAddItem.Controls.Add(this.btnAddItem);
            this.grpAddItem.Controls.Add(this.numQuantity);
            this.grpAddItem.Controls.Add(this.lblQuantity);
            this.grpAddItem.Controls.Add(this.cmbProduct);
            this.grpAddItem.Controls.Add(this.lblProduct);
            this.grpAddItem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpAddItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.grpAddItem.Location = new System.Drawing.Point(15, 235);
            this.grpAddItem.Name = "grpAddItem";
            this.grpAddItem.Size = new System.Drawing.Size(950, 75);
            this.grpAddItem.TabIndex = 3;
            this.grpAddItem.TabStop = false;
            this.grpAddItem.Text = "Thêm Mặt Hàng Vào Hóa Đơn";
            // 
            // btnAddItem
            // 
            this.btnAddItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.btnAddItem.FlatAppearance.BorderSize = 0;
            this.btnAddItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddItem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddItem.ForeColor = System.Drawing.Color.White;
            this.btnAddItem.Location = new System.Drawing.Point(760, 26);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(175, 33);
            this.btnAddItem.TabIndex = 4;
            this.btnAddItem.Text = "➕ Thêm Vào Đơn";
            this.btnAddItem.UseVisualStyleBackColor = false;
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            // 
            // numQuantity
            // 
            this.numQuantity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.numQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numQuantity.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numQuantity.ForeColor = System.Drawing.Color.White;
            this.numQuantity.Location = new System.Drawing.Point(670, 30);
            this.numQuantity.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.Size = new System.Drawing.Size(75, 27);
            this.numQuantity.TabIndex = 3;
            this.numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblQuantity.Location = new System.Drawing.Point(595, 33);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(75, 20);
            this.lblQuantity.TabIndex = 2;
            this.lblQuantity.Text = "Số lượng:";
            // 
            // cmbProduct
            // 
            this.cmbProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbProduct.ForeColor = System.Drawing.Color.White;
            this.cmbProduct.FormattingEnabled = true;
            this.cmbProduct.Location = new System.Drawing.Point(135, 29);
            this.cmbProduct.Name = "cmbProduct";
            this.cmbProduct.Size = new System.Drawing.Size(445, 28);
            this.cmbProduct.TabIndex = 1;
            // 
            // lblProduct
            // 
            this.lblProduct.AutoSize = true;
            this.lblProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblProduct.Location = new System.Drawing.Point(15, 33);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(120, 20);
            this.lblProduct.TabIndex = 0;
            this.lblProduct.Text = "Chọn sản phẩm:";
            // 
            // dgvItems
            // 
            this.dgvItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItems.Location = new System.Drawing.Point(15, 320);
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.RowHeadersWidth = 51;
            this.dgvItems.RowTemplate.Height = 24;
            this.dgvItems.Size = new System.Drawing.Size(950, 180);
            this.dgvItems.TabIndex = 4;
            // 
            // btnRemoveItem
            // 
            this.btnRemoveItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnRemoveItem.FlatAppearance.BorderSize = 0;
            this.btnRemoveItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveItem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoveItem.ForeColor = System.Drawing.Color.White;
            this.btnRemoveItem.Location = new System.Drawing.Point(15, 510);
            this.btnRemoveItem.Name = "btnRemoveItem";
            this.btnRemoveItem.Size = new System.Drawing.Size(150, 32);
            this.btnRemoveItem.TabIndex = 5;
            this.btnRemoveItem.Text = "🗑️ Xóa dòng chọn";
            this.btnRemoveItem.UseVisualStyleBackColor = false;
            this.btnRemoveItem.Click += new System.EventHandler(this.btnRemoveItem_Click);
            // 
            // pnlSummary
            // 
            this.pnlSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlSummary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSummary.Controls.Add(this.lblFinalTotalVal);
            this.pnlSummary.Controls.Add(this.lblFinalTotalTitle);
            this.pnlSummary.Controls.Add(this.lblBulkDiscountAmountVal);
            this.pnlSummary.Controls.Add(this.lblBulkDiscountTitle);
            this.pnlSummary.Controls.Add(this.numBulkDiscount);
            this.pnlSummary.Controls.Add(this.lblBulkDiscount);
            this.pnlSummary.Controls.Add(this.lblSubTotalVal);
            this.pnlSummary.Controls.Add(this.lblSubTotalTitle);
            this.pnlSummary.Controls.Add(this.lblTotalQtyVal);
            this.pnlSummary.Controls.Add(this.lblTotalQtyTitle);
            this.pnlSummary.Location = new System.Drawing.Point(400, 508);
            this.pnlSummary.Name = "pnlSummary";
            this.pnlSummary.Size = new System.Drawing.Size(565, 145);
            this.pnlSummary.TabIndex = 6;
            // 
            // lblFinalTotalVal
            // 
            this.lblFinalTotalVal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFinalTotalVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.lblFinalTotalVal.Location = new System.Drawing.Point(350, 105);
            this.lblFinalTotalVal.Name = "lblFinalTotalVal";
            this.lblFinalTotalVal.Size = new System.Drawing.Size(200, 28);
            this.lblFinalTotalVal.TabIndex = 9;
            this.lblFinalTotalVal.Text = "0 đ";
            this.lblFinalTotalVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblFinalTotalTitle
            // 
            this.lblFinalTotalTitle.AutoSize = true;
            this.lblFinalTotalTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFinalTotalTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.lblFinalTotalTitle.Location = new System.Drawing.Point(15, 107);
            this.lblFinalTotalTitle.Name = "lblFinalTotalTitle";
            this.lblFinalTotalTitle.Size = new System.Drawing.Size(232, 25);
            this.lblFinalTotalTitle.TabIndex = 8;
            this.lblFinalTotalTitle.Text = "TỔNG TIỀN THANH TOÁN:";
            // 
            // lblBulkDiscountAmountVal
            // 
            this.lblBulkDiscountAmountVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBulkDiscountAmountVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.lblBulkDiscountAmountVal.Location = new System.Drawing.Point(375, 75);
            this.lblBulkDiscountAmountVal.Name = "lblBulkDiscountAmountVal";
            this.lblBulkDiscountAmountVal.Size = new System.Drawing.Size(175, 23);
            this.lblBulkDiscountAmountVal.TabIndex = 7;
            this.lblBulkDiscountAmountVal.Text = "0 đ";
            this.lblBulkDiscountAmountVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblBulkDiscountTitle
            // 
            this.lblBulkDiscountTitle.AutoSize = true;
            this.lblBulkDiscountTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBulkDiscountTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblBulkDiscountTitle.Location = new System.Drawing.Point(15, 75);
            this.lblBulkDiscountTitle.Name = "lblBulkDiscountTitle";
            this.lblBulkDiscountTitle.Size = new System.Drawing.Size(163, 20);
            this.lblBulkDiscountTitle.TabIndex = 6;
            this.lblBulkDiscountTitle.Text = "Giảm giá mua nhiều: %";
            // 
            // numBulkDiscount
            // 
            this.numBulkDiscount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.numBulkDiscount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numBulkDiscount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numBulkDiscount.ForeColor = System.Drawing.Color.White;
            this.numBulkDiscount.Location = new System.Drawing.Point(185, 73);
            this.numBulkDiscount.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            this.numBulkDiscount.Name = "numBulkDiscount";
            this.numBulkDiscount.Size = new System.Drawing.Size(60, 27);
            this.numBulkDiscount.TabIndex = 5;
            this.numBulkDiscount.ValueChanged += new System.EventHandler(this.numBulkDiscount_ValueChanged);
            // 
            // lblBulkDiscount
            // 
            this.lblBulkDiscount.AutoSize = true;
            this.lblBulkDiscount.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBulkDiscount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblBulkDiscount.Location = new System.Drawing.Point(250, 77);
            this.lblBulkDiscount.Name = "lblBulkDiscount";
            this.lblBulkDiscount.Size = new System.Drawing.Size(126, 19);
            this.lblBulkDiscount.TabIndex = 4;
            this.lblBulkDiscount.Text = "(>=3: 3%, >=5: 5%, >=10: 10%)";
            // 
            // lblSubTotalVal
            // 
            this.lblSubTotalVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubTotalVal.ForeColor = System.Drawing.Color.White;
            this.lblSubTotalVal.Location = new System.Drawing.Point(375, 42);
            this.lblSubTotalVal.Name = "lblSubTotalVal";
            this.lblSubTotalVal.Size = new System.Drawing.Size(175, 23);
            this.lblSubTotalVal.TabIndex = 3;
            this.lblSubTotalVal.Text = "0 đ";
            this.lblSubTotalVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSubTotalTitle
            // 
            this.lblSubTotalTitle.AutoSize = true;
            this.lblSubTotalTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubTotalTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblSubTotalTitle.Location = new System.Drawing.Point(15, 43);
            this.lblSubTotalTitle.Name = "lblSubTotalTitle";
            this.lblSubTotalTitle.Size = new System.Drawing.Size(155, 20);
            this.lblSubTotalTitle.TabIndex = 2;
            this.lblSubTotalTitle.Text = "Tổng tiền sản phẩm:";
            // 
            // lblTotalQtyVal
            // 
            this.lblTotalQtyVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalQtyVal.ForeColor = System.Drawing.Color.White;
            this.lblTotalQtyVal.Location = new System.Drawing.Point(375, 12);
            this.lblTotalQtyVal.Name = "lblTotalQtyVal";
            this.lblTotalQtyVal.Size = new System.Drawing.Size(175, 23);
            this.lblTotalQtyVal.TabIndex = 1;
            this.lblTotalQtyVal.Text = "0 đôi";
            this.lblTotalQtyVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTotalQtyTitle
            // 
            this.lblTotalQtyTitle.AutoSize = true;
            this.lblTotalQtyTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalQtyTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblTotalQtyTitle.Location = new System.Drawing.Point(15, 13);
            this.lblTotalQtyTitle.Name = "lblTotalQtyTitle";
            this.lblTotalQtyTitle.Size = new System.Drawing.Size(134, 20);
            this.lblTotalQtyTitle.TabIndex = 0;
            this.lblTotalQtyTitle.Text = "Tổng số lượng mua:";
            // 
            // btnSaveOrder
            // 
            this.btnSaveOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.btnSaveOrder.FlatAppearance.BorderSize = 0;
            this.btnSaveOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveOrder.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveOrder.ForeColor = System.Drawing.Color.White;
            this.btnSaveOrder.Location = new System.Drawing.Point(620, 665);
            this.btnSaveOrder.Name = "btnSaveOrder";
            this.btnSaveOrder.Size = new System.Drawing.Size(220, 44);
            this.btnSaveOrder.TabIndex = 7;
            this.btnSaveOrder.Text = "💳 Hoàn Tất & Thanh Toán";
            this.btnSaveOrder.UseVisualStyleBackColor = false;
            this.btnSaveOrder.Click += new System.EventHandler(this.btnSaveOrder_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(855, 665);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 44);
            this.btnCancel.TabIndex = 8;
            this.btnCancel.Text = "Đóng";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // FormOrderCreate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(34)))), ((int)(((byte)(52)))));
            this.ClientSize = new System.Drawing.Size(980, 720);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSaveOrder);
            this.Controls.Add(this.pnlSummary);
            this.Controls.Add(this.btnRemoveItem);
            this.Controls.Add(this.dgvItems);
            this.Controls.Add(this.grpAddItem);
            this.Controls.Add(this.grpCustomerInfo);
            this.Controls.Add(this.grpOrderInfo);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormOrderCreate";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Hóa Đơn Bán Hàng";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpOrderInfo.ResumeLayout(false);
            this.grpOrderInfo.PerformLayout();
            this.grpCustomerInfo.ResumeLayout(false);
            this.grpCustomerInfo.PerformLayout();
            this.grpAddItem.ResumeLayout(false);
            this.grpAddItem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            this.pnlSummary.ResumeLayout(false);
            this.pnlSummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numBulkDiscount)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpOrderInfo;
        private System.Windows.Forms.TextBox txtOrderCode;
        private System.Windows.Forms.Label lblOrderCode;
        private System.Windows.Forms.DateTimePicker dtpOrderDate;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.GroupBox grpCustomerInfo;
        private System.Windows.Forms.ComboBox cmbCustomer;
        private System.Windows.Forms.Label lblSelectCustomer;
        private System.Windows.Forms.TextBox txtCustName;
        private System.Windows.Forms.Label lblCustName;
        private System.Windows.Forms.TextBox txtCustPhone;
        private System.Windows.Forms.Label lblCustPhone;
        private System.Windows.Forms.TextBox txtCustAddress;
        private System.Windows.Forms.Label lblCustAddress;
        private System.Windows.Forms.GroupBox grpAddItem;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.ComboBox cmbProduct;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.Button btnRemoveItem;
        private System.Windows.Forms.Panel pnlSummary;
        private System.Windows.Forms.Label lblTotalQtyTitle;
        private System.Windows.Forms.Label lblTotalQtyVal;
        private System.Windows.Forms.Label lblSubTotalTitle;
        private System.Windows.Forms.Label lblSubTotalVal;
        private System.Windows.Forms.Label lblBulkDiscount;
        private System.Windows.Forms.NumericUpDown numBulkDiscount;
        private System.Windows.Forms.Label lblBulkDiscountTitle;
        private System.Windows.Forms.Label lblBulkDiscountAmountVal;
        private System.Windows.Forms.Label lblFinalTotalTitle;
        private System.Windows.Forms.Label lblFinalTotalVal;
        private System.Windows.Forms.Button btnSaveOrder;
        private System.Windows.Forms.Button btnCancel;
    }
}
