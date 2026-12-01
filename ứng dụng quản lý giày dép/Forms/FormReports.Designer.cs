namespace ứng_dụng_quản_lý_giày_dép.Forms
{
    partial class FormReports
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
            this.pnlTabs = new System.Windows.Forms.Panel();
            this.btnTabLowStock = new System.Windows.Forms.Button();
            this.btnTabPriceDiscount = new System.Windows.Forms.Button();
            this.btnTabCategory = new System.Windows.Forms.Button();
            this.pnlFilterCategory = new System.Windows.Forms.Panel();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblSelectCategory = new System.Windows.Forms.Label();
            this.pnlFilterPrice = new System.Windows.Forms.Panel();
            this.btnFilterPrice = new System.Windows.Forms.Button();
            this.numDiscountMin = new System.Windows.Forms.NumericUpDown();
            this.lblDiscountMin = new System.Windows.Forms.Label();
            this.numPriceMax = new System.Windows.Forms.NumericUpDown();
            this.lblPriceTo = new System.Windows.Forms.Label();
            this.numPriceMin = new System.Windows.Forms.NumericUpDown();
            this.lblPriceFrom = new System.Windows.Forms.Label();
            this.lblSummaryText = new System.Windows.Forms.Label();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlTabs.SuspendLayout();
            this.pnlFilterCategory.SuspendLayout();
            this.pnlFilterPrice.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDiscountMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPriceMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPriceMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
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
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.lblTitle.Location = new System.Drawing.Point(20, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(434, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "📊 BÁO CÁO & THỐNG KÊ (YÊU CẦU 4 & 5)";
            // 
            // pnlTabs
            // 
            this.pnlTabs.Controls.Add(this.btnTabLowStock);
            this.pnlTabs.Controls.Add(this.btnTabPriceDiscount);
            this.pnlTabs.Controls.Add(this.btnTabCategory);
            this.pnlTabs.Location = new System.Drawing.Point(15, 65);
            this.pnlTabs.Name = "pnlTabs";
            this.pnlTabs.Size = new System.Drawing.Size(950, 45);
            this.pnlTabs.TabIndex = 1;
            // 
            // btnTabLowStock
            // 
            this.btnTabLowStock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnTabLowStock.FlatAppearance.BorderSize = 0;
            this.btnTabLowStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabLowStock.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTabLowStock.ForeColor = System.Drawing.Color.White;
            this.btnTabLowStock.Location = new System.Drawing.Point(540, 3);
            this.btnTabLowStock.Name = "btnTabLowStock";
            this.btnTabLowStock.Size = new System.Drawing.Size(260, 38);
            this.btnTabLowStock.TabIndex = 2;
            this.btnTabLowStock.Text = "⚠️ Cảnh Báo Tồn Kho Thấp";
            this.btnTabLowStock.UseVisualStyleBackColor = false;
            this.btnTabLowStock.Click += new System.EventHandler(this.btnTabLowStock_Click);
            // 
            // btnTabPriceDiscount
            // 
            this.btnTabPriceDiscount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnTabPriceDiscount.FlatAppearance.BorderSize = 0;
            this.btnTabPriceDiscount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabPriceDiscount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTabPriceDiscount.ForeColor = System.Drawing.Color.White;
            this.btnTabPriceDiscount.Location = new System.Drawing.Point(265, 3);
            this.btnTabPriceDiscount.Name = "btnTabPriceDiscount";
            this.btnTabPriceDiscount.Size = new System.Drawing.Size(265, 38);
            this.btnTabPriceDiscount.TabIndex = 1;
            this.btnTabPriceDiscount.Text = "💰 Liệt Kê Theo Giá & Giảm Giá";
            this.btnTabPriceDiscount.UseVisualStyleBackColor = false;
            this.btnTabPriceDiscount.Click += new System.EventHandler(this.btnTabPriceDiscount_Click);
            // 
            // btnTabCategory
            // 
            this.btnTabCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.btnTabCategory.FlatAppearance.BorderSize = 0;
            this.btnTabCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTabCategory.ForeColor = System.Drawing.Color.White;
            this.btnTabCategory.Location = new System.Drawing.Point(0, 3);
            this.btnTabCategory.Name = "btnTabCategory";
            this.btnTabCategory.Size = new System.Drawing.Size(255, 38);
            this.btnTabCategory.TabIndex = 0;
            this.btnTabCategory.Text = "🏷️ Liệt Kê Theo Thể Loại";
            this.btnTabCategory.UseVisualStyleBackColor = false;
            this.btnTabCategory.Click += new System.EventHandler(this.btnTabCategory_Click);
            // 
            // pnlFilterCategory
            // 
            this.pnlFilterCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlFilterCategory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFilterCategory.Controls.Add(this.cmbCategory);
            this.pnlFilterCategory.Controls.Add(this.lblSelectCategory);
            this.pnlFilterCategory.Location = new System.Drawing.Point(15, 115);
            this.pnlFilterCategory.Name = "pnlFilterCategory";
            this.pnlFilterCategory.Size = new System.Drawing.Size(950, 48);
            this.pnlFilterCategory.TabIndex = 2;
            // 
            // cmbCategory
            // 
            this.cmbCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCategory.ForeColor = System.Drawing.Color.White;
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(170, 9);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(320, 29);
            this.cmbCategory.TabIndex = 1;
            this.cmbCategory.SelectedIndexChanged += new System.EventHandler(this.cmbCategory_SelectedIndexChanged);
            // 
            // lblSelectCategory
            // 
            this.lblSelectCategory.AutoSize = true;
            this.lblSelectCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblSelectCategory.Location = new System.Drawing.Point(15, 12);
            this.lblSelectCategory.Name = "lblSelectCategory";
            this.lblSelectCategory.Size = new System.Drawing.Size(149, 21);
            this.lblSelectCategory.TabIndex = 0;
            this.lblSelectCategory.Text = "Chọn thể loại giày:";
            // 
            // pnlFilterPrice
            // 
            this.pnlFilterPrice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlFilterPrice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFilterPrice.Controls.Add(this.btnFilterPrice);
            this.pnlFilterPrice.Controls.Add(this.numDiscountMin);
            this.pnlFilterPrice.Controls.Add(this.lblDiscountMin);
            this.pnlFilterPrice.Controls.Add(this.numPriceMax);
            this.pnlFilterPrice.Controls.Add(this.lblPriceTo);
            this.pnlFilterPrice.Controls.Add(this.numPriceMin);
            this.pnlFilterPrice.Controls.Add(this.lblPriceFrom);
            this.pnlFilterPrice.Location = new System.Drawing.Point(15, 115);
            this.pnlFilterPrice.Name = "pnlFilterPrice";
            this.pnlFilterPrice.Size = new System.Drawing.Size(950, 48);
            this.pnlFilterPrice.TabIndex = 3;
            this.pnlFilterPrice.Visible = false;
            // 
            // btnFilterPrice
            // 
            this.btnFilterPrice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.btnFilterPrice.FlatAppearance.BorderSize = 0;
            this.btnFilterPrice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFilterPrice.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFilterPrice.ForeColor = System.Drawing.Color.White;
            this.btnFilterPrice.Location = new System.Drawing.Point(820, 8);
            this.btnFilterPrice.Name = "btnFilterPrice";
            this.btnFilterPrice.Size = new System.Drawing.Size(115, 30);
            this.btnFilterPrice.TabIndex = 6;
            this.btnFilterPrice.Text = "🔍 Xem Báo Cáo";
            this.btnFilterPrice.UseVisualStyleBackColor = false;
            this.btnFilterPrice.Click += new System.EventHandler(this.btnFilterPrice_Click);
            // 
            // numDiscountMin
            // 
            this.numDiscountMin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.numDiscountMin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numDiscountMin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numDiscountMin.ForeColor = System.Drawing.Color.White;
            this.numDiscountMin.Location = new System.Drawing.Point(700, 10);
            this.numDiscountMin.Name = "numDiscountMin";
            this.numDiscountMin.Size = new System.Drawing.Size(70, 27);
            this.numDiscountMin.TabIndex = 5;
            // 
            // lblDiscountMin
            // 
            this.lblDiscountMin.AutoSize = true;
            this.lblDiscountMin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblDiscountMin.Location = new System.Drawing.Point(545, 13);
            this.lblDiscountMin.Name = "lblDiscountMin";
            this.lblDiscountMin.Size = new System.Drawing.Size(148, 20);
            this.lblDiscountMin.TabIndex = 4;
            this.lblDiscountMin.Text = "Giảm giá từ tối thiểu:";
            // 
            // numPriceMax
            // 
            this.numPriceMax.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.numPriceMax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numPriceMax.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numPriceMax.ForeColor = System.Drawing.Color.White;
            this.numPriceMax.Increment = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numPriceMax.Location = new System.Drawing.Point(340, 10);
            this.numPriceMax.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            this.numPriceMax.Name = "numPriceMax";
            this.numPriceMax.Size = new System.Drawing.Size(160, 27);
            this.numPriceMax.TabIndex = 3;
            this.numPriceMax.ThousandsSeparator = true;
            // 
            // lblPriceTo
            // 
            this.lblPriceTo.AutoSize = true;
            this.lblPriceTo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblPriceTo.Location = new System.Drawing.Point(295, 13);
            this.lblPriceTo.Name = "lblPriceTo";
            this.lblPriceTo.Size = new System.Drawing.Size(33, 20);
            this.lblPriceTo.TabIndex = 2;
            this.lblPriceTo.Text = "đến";
            // 
            // numPriceMin
            // 
            this.numPriceMin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.numPriceMin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numPriceMin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numPriceMin.ForeColor = System.Drawing.Color.White;
            this.numPriceMin.Increment = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numPriceMin.Location = new System.Drawing.Point(125, 10);
            this.numPriceMin.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            this.numPriceMin.Name = "numPriceMin";
            this.numPriceMin.Size = new System.Drawing.Size(160, 27);
            this.numPriceMin.TabIndex = 1;
            this.numPriceMin.ThousandsSeparator = true;
            // 
            // lblPriceFrom
            // 
            this.lblPriceFrom.AutoSize = true;
            this.lblPriceFrom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblPriceFrom.Location = new System.Drawing.Point(15, 13);
            this.lblPriceFrom.Name = "lblPriceFrom";
            this.lblPriceFrom.Size = new System.Drawing.Size(103, 20);
            this.lblPriceFrom.TabIndex = 0;
            this.lblPriceFrom.Text = "Giá bán bán từ:";
            // 
            // lblSummaryText
            // 
            this.lblSummaryText.AutoSize = true;
            this.lblSummaryText.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSummaryText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.lblSummaryText.Location = new System.Drawing.Point(15, 175);
            this.lblSummaryText.Name = "lblSummaryText";
            this.lblSummaryText.Size = new System.Drawing.Size(155, 23);
            this.lblSummaryText.TabIndex = 4;
            this.lblSummaryText.Text = "Kết quả báo cáo...";
            // 
            // dgvReport
            // 
            this.dgvReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReport.Location = new System.Drawing.Point(15, 205);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.RowHeadersWidth = 51;
            this.dgvReport.RowTemplate.Height = 24;
            this.dgvReport.Size = new System.Drawing.Size(950, 380);
            this.dgvReport.TabIndex = 5;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(855, 600);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(110, 38);
            this.btnClose.TabIndex = 6;
            this.btnClose.Text = "Đóng";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // FormReports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(34)))), ((int)(((byte)(52)))));
            this.ClientSize = new System.Drawing.Size(980, 650);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.dgvReport);
            this.Controls.Add(this.lblSummaryText);
            this.Controls.Add(this.pnlFilterPrice);
            this.Controls.Add(this.pnlFilterCategory);
            this.Controls.Add(this.pnlTabs);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormReports";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Báo Cáo & Thống Kê";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlTabs.ResumeLayout(false);
            this.pnlFilterCategory.ResumeLayout(false);
            this.pnlFilterCategory.PerformLayout();
            this.pnlFilterPrice.ResumeLayout(false);
            this.pnlFilterPrice.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDiscountMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPriceMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPriceMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlTabs;
        private System.Windows.Forms.Button btnTabCategory;
        private System.Windows.Forms.Button btnTabPriceDiscount;
        private System.Windows.Forms.Button btnTabLowStock;
        private System.Windows.Forms.Panel pnlFilterCategory;
        private System.Windows.Forms.Label lblSelectCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Panel pnlFilterPrice;
        private System.Windows.Forms.Label lblPriceFrom;
        private System.Windows.Forms.NumericUpDown numPriceMin;
        private System.Windows.Forms.Label lblPriceTo;
        private System.Windows.Forms.NumericUpDown numPriceMax;
        private System.Windows.Forms.Label lblDiscountMin;
        private System.Windows.Forms.NumericUpDown numDiscountMin;
        private System.Windows.Forms.Button btnFilterPrice;
        private System.Windows.Forms.Label lblSummaryText;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Button btnClose;
    }
}
