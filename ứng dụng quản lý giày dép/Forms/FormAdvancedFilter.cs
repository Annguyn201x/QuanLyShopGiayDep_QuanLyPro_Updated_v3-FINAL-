using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ứng_dụng_quản_lý_giày_dép.Models;
using ứng_dụng_quản_lý_giày_dép.Services;

namespace ứng_dụng_quản_lý_giày_dép.Forms
{
    public partial class FormAdvancedFilter : Form
    {
        public string FilterSKU { get; private set; }
        public string FilterCategory { get; private set; }
        public decimal? FilterPriceMin { get; private set; }
        public decimal? FilterPriceMax { get; private set; }
        public decimal? FilterDiscountMin { get; private set; }
        public int? FilterStockMin { get; private set; }
        public int? FilterStockMax { get; private set; }
        public int? FilterSize { get; private set; }
        public bool IsFiltered { get; private set; }

        public FormAdvancedFilter()
        {
            InitializeComponent();
            InitControls();
        }

        private void InitControls()
        {
            this.Text = "Tìm Kiếm & Lọc Nâng Cao";
            lblTitle.Text = "🔍 BỘ LỌC TÌM KIẾM CHI TIẾT (YÊU CẦU ĐỀ TÀI)";

            // Load categories
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add(new ComboBoxItem { Text = "-- Tất Cả Thể Loại --", Value = "" });
            foreach (var cat in DatabaseService.Instance.LoaiGiayDeps)
            {
                cmbCategory.Items.Add(new ComboBoxItem { Text = cat.TenLoai, Value = cat.MaLoai });
            }
            cmbCategory.SelectedIndex = 0;

            // Load sizes
            cmbSize.Items.Clear();
            cmbSize.Items.Add("-- Tất Cả Size --");
            for (int s = 35; s <= 46; s++)
            {
                cmbSize.Items.Add("Size " + s);
            }
            cmbSize.SelectedIndex = 0;
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            FilterSKU = txtSKU.Text.Trim();

            if (cmbCategory.SelectedItem is ComboBoxItem catItem && !string.IsNullOrEmpty(catItem.Value))
            {
                FilterCategory = catItem.Value;
            }
            else
            {
                FilterCategory = null;
            }

            if (numPriceMin.Value > 0) FilterPriceMin = numPriceMin.Value; else FilterPriceMin = null;
            if (numPriceMax.Value > 0) FilterPriceMax = numPriceMax.Value; else FilterPriceMax = null;

            if (chkOnlyDiscounted.Checked)
            {
                FilterDiscountMin = numDiscountMin.Value > 0 ? numDiscountMin.Value : 1;
            }
            else
            {
                FilterDiscountMin = numDiscountMin.Value > 0 ? (decimal?)numDiscountMin.Value : null;
            }

            if (chkStockFilter.Checked)
            {
                FilterStockMin = (int)numStockMin.Value;
                FilterStockMax = (int)numStockMax.Value;
            }
            else
            {
                FilterStockMin = null;
                FilterStockMax = null;
            }

            if (cmbSize.SelectedIndex > 0)
            {
                FilterSize = 35 + (cmbSize.SelectedIndex - 1);
            }
            else
            {
                FilterSize = null;
            }

            IsFiltered = true;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSKU.Text = "";
            cmbCategory.SelectedIndex = 0;
            numPriceMin.Value = 0;
            numPriceMax.Value = 0;
            chkOnlyDiscounted.Checked = false;
            numDiscountMin.Value = 0;
            chkStockFilter.Checked = false;
            numStockMin.Value = 0;
            numStockMax.Value = 100;
            cmbSize.SelectedIndex = 0;

            IsFiltered = false;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
