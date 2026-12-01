namespace ứng_dụng_quản_lý_giày_dép.Forms
{
    partial class FormAdvancedFilter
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
            this.lblSKU = new System.Windows.Forms.Label();
            this.txtSKU = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblPriceRange = new System.Windows.Forms.Label();
            this.numPriceMin = new System.Windows.Forms.NumericUpDown();
            this.lblPriceTo = new System.Windows.Forms.Label();
            this.numPriceMax = new System.Windows.Forms.NumericUpDown();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.numDiscountMin = new System.Windows.Forms.NumericUpDown();
            this.chkOnlyDiscounted = new System.Windows.Forms.CheckBox();
            this.lblSize = new System.Windows.Forms.Label();
            this.cmbSize = new System.Windows.Forms.ComboBox();
            this.chkStockFilter = new System.Windows.Forms.CheckBox();
            this.numStockMin = new System.Windows.Forms.NumericUpDown();
            this.lblStockTo = new System.Windows.Forms.Label();
            this.numStockMax = new System.Windows.Forms.NumericUpDown();
            this.btnApply = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPriceMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPriceMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDiscountMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStockMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStockMax)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(560, 55);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.lblTitle.Location = new System.Drawing.Point(18, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(434, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "🔍 BỘ LỌC TÌM KIẾM CHI TIẾT (YÊU CẦU)";
            // 
            // lblSKU
            // 
            this.lblSKU.AutoSize = true;
            this.lblSKU.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSKU.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblSKU.Location = new System.Drawing.Point(30, 75);
            this.lblSKU.Name = "lblSKU";
            this.lblSKU.Size = new System.Drawing.Size(130, 20);
            this.lblSKU.TabIndex = 1;
            this.lblSKU.Text = "Mã / Tên giày dép:";
            // 
            // txtSKU
            // 
            this.txtSKU.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtSKU.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSKU.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSKU.ForeColor = System.Drawing.Color.White;
            this.txtSKU.Location = new System.Drawing.Point(30, 100);
            this.txtSKU.Name = "txtSKU";
            this.txtSKU.Size = new System.Drawing.Size(495, 29);
            this.txtSKU.TabIndex = 2;
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblCategory.Location = new System.Drawing.Point(30, 145);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(107, 20);
            this.lblCategory.TabIndex = 3;
            this.lblCategory.Text = "Loại giày dép:";
            // 
            // cmbCategory
            // 
            this.cmbCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCategory.ForeColor = System.Drawing.Color.White;
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(30, 170);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(235, 29);
            this.cmbCategory.TabIndex = 4;
            // 
            // lblPriceRange
            // 
            this.lblPriceRange.AutoSize = true;
            this.lblPriceRange.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPriceRange.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblPriceRange.Location = new System.Drawing.Point(30, 215);
            this.lblPriceRange.Name = "lblPriceRange";
            this.lblPriceRange.Size = new System.Drawing.Size(126, 20);
            this.lblPriceRange.TabIndex = 5;
            this.lblPriceRange.Text = "Khoảng giá bán:";
            // 
            // numPriceMin
            // 
            this.numPriceMin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.numPriceMin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numPriceMin.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numPriceMin.ForeColor = System.Drawing.Color.White;
            this.numPriceMin.Increment = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numPriceMin.Location = new System.Drawing.Point(30, 240);
            this.numPriceMin.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            this.numPriceMin.Name = "numPriceMin";
            this.numPriceMin.Size = new System.Drawing.Size(215, 29);
            this.numPriceMin.TabIndex = 6;
            this.numPriceMin.ThousandsSeparator = true;
            // 
            // lblPriceTo
            // 
            this.lblPriceTo.AutoSize = true;
            this.lblPriceTo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblPriceTo.Location = new System.Drawing.Point(255, 244);
            this.lblPriceTo.Name = "lblPriceTo";
            this.lblPriceTo.Size = new System.Drawing.Size(33, 20);
            this.lblPriceTo.TabIndex = 7;
            this.lblPriceTo.Text = "đến";
            // 
            // numPriceMax
            // 
            this.numPriceMax.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.numPriceMax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numPriceMax.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numPriceMax.ForeColor = System.Drawing.Color.White;
            this.numPriceMax.Increment = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numPriceMax.Location = new System.Drawing.Point(300, 240);
            this.numPriceMax.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            this.numPriceMax.Name = "numPriceMax";
            this.numPriceMax.Size = new System.Drawing.Size(225, 29);
            this.numPriceMax.TabIndex = 8;
            this.numPriceMax.ThousandsSeparator = true;
            // 
            // lblDiscount
            // 
            this.lblDiscount.AutoSize = true;
            this.lblDiscount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblDiscount.Location = new System.Drawing.Point(30, 285);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(183, 20);
            this.lblDiscount.TabIndex = 9;
            this.lblDiscount.Text = "Tỉ lệ giảm giá tối thiểu (%):";
            // 
            // numDiscountMin
            // 
            this.numDiscountMin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.numDiscountMin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numDiscountMin.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numDiscountMin.ForeColor = System.Drawing.Color.White;
            this.numDiscountMin.Location = new System.Drawing.Point(30, 310);
            this.numDiscountMin.Name = "numDiscountMin";
            this.numDiscountMin.Size = new System.Drawing.Size(140, 29);
            this.numDiscountMin.TabIndex = 10;
            // 
            // chkOnlyDiscounted
            // 
            this.chkOnlyDiscounted.AutoSize = true;
            this.chkOnlyDiscounted.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkOnlyDiscounted.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.chkOnlyDiscounted.Location = new System.Drawing.Point(200, 312);
            this.chkOnlyDiscounted.Name = "chkOnlyDiscounted";
            this.chkOnlyDiscounted.Size = new System.Drawing.Size(209, 24);
            this.chkOnlyDiscounted.TabIndex = 11;
            this.chkOnlyDiscounted.Text = "Chỉ xem hàng có giảm giá";
            this.chkOnlyDiscounted.UseVisualStyleBackColor = true;
            // 
            // lblSize
            // 
            this.lblSize.AutoSize = true;
            this.lblSize.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSize.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblSize.Location = new System.Drawing.Point(285, 145);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(120, 20);
            this.lblSize.TabIndex = 12;
            this.lblSize.Text = "Kích thước (Size):";
            // 
            // cmbSize
            // 
            this.cmbSize.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbSize.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSize.ForeColor = System.Drawing.Color.White;
            this.cmbSize.FormattingEnabled = true;
            this.cmbSize.Location = new System.Drawing.Point(285, 170);
            this.cmbSize.Name = "cmbSize";
            this.cmbSize.Size = new System.Drawing.Size(240, 29);
            this.cmbSize.TabIndex = 13;
            // 
            // chkStockFilter
            // 
            this.chkStockFilter.AutoSize = true;
            this.chkStockFilter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkStockFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.chkStockFilter.Location = new System.Drawing.Point(30, 360);
            this.chkStockFilter.Name = "chkStockFilter";
            this.chkStockFilter.Size = new System.Drawing.Size(182, 24);
            this.chkStockFilter.TabIndex = 14;
            this.chkStockFilter.Text = "Lọc theo tồn kho: từ";
            this.chkStockFilter.UseVisualStyleBackColor = true;
            // 
            // numStockMin
            // 
            this.numStockMin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.numStockMin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numStockMin.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numStockMin.ForeColor = System.Drawing.Color.White;
            this.numStockMin.Location = new System.Drawing.Point(220, 358);
            this.numStockMin.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numStockMin.Name = "numStockMin";
            this.numStockMin.Size = new System.Drawing.Size(100, 29);
            this.numStockMin.TabIndex = 15;
            // 
            // lblStockTo
            // 
            this.lblStockTo.AutoSize = true;
            this.lblStockTo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblStockTo.Location = new System.Drawing.Point(335, 362);
            this.lblStockTo.Name = "lblStockTo";
            this.lblStockTo.Size = new System.Drawing.Size(33, 20);
            this.lblStockTo.TabIndex = 16;
            this.lblStockTo.Text = "đến";
            // 
            // numStockMax
            // 
            this.numStockMax.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.numStockMax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numStockMax.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numStockMax.ForeColor = System.Drawing.Color.White;
            this.numStockMax.Location = new System.Drawing.Point(380, 358);
            this.numStockMax.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numStockMax.Name = "numStockMax";
            this.numStockMax.Size = new System.Drawing.Size(100, 29);
            this.numStockMax.TabIndex = 17;
            this.numStockMax.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // btnApply
            // 
            this.btnApply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.btnApply.FlatAppearance.BorderSize = 0;
            this.btnApply.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApply.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnApply.ForeColor = System.Drawing.Color.White;
            this.btnApply.Location = new System.Drawing.Point(180, 420);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(160, 42);
            this.btnApply.TabIndex = 18;
            this.btnApply.Text = "🔍 Áp Dụng Lọc";
            this.btnApply.UseVisualStyleBackColor = false;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnReset.FlatAppearance.BorderSize = 0;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(350, 420);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(100, 42);
            this.btnReset.TabIndex = 19;
            this.btnReset.Text = "Đặt Lại";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(460, 420);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(80, 42);
            this.btnCancel.TabIndex = 20;
            this.btnCancel.Text = "Đóng";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // FormAdvancedFilter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(34)))), ((int)(((byte)(52)))));
            this.ClientSize = new System.Drawing.Size(560, 485);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.numStockMax);
            this.Controls.Add(this.lblStockTo);
            this.Controls.Add(this.numStockMin);
            this.Controls.Add(this.chkStockFilter);
            this.Controls.Add(this.cmbSize);
            this.Controls.Add(this.lblSize);
            this.Controls.Add(this.chkOnlyDiscounted);
            this.Controls.Add(this.numDiscountMin);
            this.Controls.Add(this.lblDiscount);
            this.Controls.Add(this.numPriceMax);
            this.Controls.Add(this.lblPriceTo);
            this.Controls.Add(this.numPriceMin);
            this.Controls.Add(this.lblPriceRange);
            this.Controls.Add(this.cmbCategory);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.txtSKU);
            this.Controls.Add(this.lblSKU);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormAdvancedFilter";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Bộ Lọc Nâng Cao";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPriceMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPriceMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDiscountMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStockMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStockMax)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSKU;
        private System.Windows.Forms.TextBox txtSKU;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblPriceRange;
        private System.Windows.Forms.NumericUpDown numPriceMin;
        private System.Windows.Forms.Label lblPriceTo;
        private System.Windows.Forms.NumericUpDown numPriceMax;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.NumericUpDown numDiscountMin;
        private System.Windows.Forms.CheckBox chkOnlyDiscounted;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.ComboBox cmbSize;
        private System.Windows.Forms.CheckBox chkStockFilter;
        private System.Windows.Forms.NumericUpDown numStockMin;
        private System.Windows.Forms.Label lblStockTo;
        private System.Windows.Forms.NumericUpDown numStockMax;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnCancel;
    }
}
