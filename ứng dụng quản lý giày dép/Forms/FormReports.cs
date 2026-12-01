using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using ứng_dụng_quản_lý_giày_dép.Helpers;
using ứng_dụng_quản_lý_giày_dép.Models;
using ứng_dụng_quản_lý_giày_dép.Services;

namespace ứng_dụng_quản_lý_giày_dép.Forms
{
    public partial class FormReports : Form
    {
        private readonly CultureInfo _culture = new CultureInfo("vi-VN");
        private int _currentMode = 1; // 1: Category, 2: Price & Discount, 3: Low Stock Alert

        public FormReports()
        {
            InitializeComponent();
            InitControls();
            SwitchMode(1);
        }

        private void InitControls()
        {
            this.Text = "Báo Cáo & Thống Kê Giày Dép";
            lblTitle.Text = "📊 BÁO CÁO & THỐNG KÊ (YÊU CẦU 4 & 5)";

            UITheme.StyleGrid(dgvReport);

            // Columns
            dgvReport.Columns.Clear();
            dgvReport.Columns.Add("ColSKU", "Mã Giày (SKU)");
            dgvReport.Columns.Add("ColName", "Tên Giày Dép");
            dgvReport.Columns.Add("ColCat", "Thể Loại");
            dgvReport.Columns.Add("ColColor", "Màu Sắc");
            dgvReport.Columns.Add("ColSize", "Size");
            dgvReport.Columns.Add("ColStock", "Số Lượng Tồn");
            dgvReport.Columns.Add("ColPrice", "Giá Bán Gốc");
            dgvReport.Columns.Add("ColDiscount", "Tỉ Lệ Giảm");
            dgvReport.Columns.Add("ColFinalPrice", "Giá Sau Giảm");
            dgvReport.Columns.Add("ColStatus", "Trạng Thái");

            dgvReport.Columns["ColSKU"].Width = 110;
            dgvReport.Columns["ColName"].Width = 220;
            dgvReport.Columns["ColCat"].Width = 140;
            dgvReport.Columns["ColColor"].Width = 90;
            dgvReport.Columns["ColSize"].Width = 65;
            dgvReport.Columns["ColStock"].Width = 95;
            dgvReport.Columns["ColPrice"].Width = 120;
            dgvReport.Columns["ColDiscount"].Width = 90;
            dgvReport.Columns["ColFinalPrice"].Width = 120;
            dgvReport.Columns["ColStatus"].Width = 110;

            // Load Categories
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add(new ComboBoxItem { Text = "-- Tất Cả Thể Loại --", Value = "" });
            foreach (var cat in DatabaseService.Instance.LoaiGiayDeps)
            {
                cmbCategory.Items.Add(new ComboBoxItem { Text = cat.TenLoai, Value = cat.MaLoai });
            }
            cmbCategory.SelectedIndex = 0;
        }

        private void SwitchMode(int mode)
        {
            _currentMode = mode;
            btnTabCategory.BackColor = (mode == 1) ? Color.FromArgb(14, 165, 233) : Color.FromArgb(30, 41, 59);
            btnTabPriceDiscount.BackColor = (mode == 2) ? Color.FromArgb(14, 165, 233) : Color.FromArgb(30, 41, 59);
            btnTabLowStock.BackColor = (mode == 3) ? Color.FromArgb(14, 165, 233) : Color.FromArgb(30, 41, 59);

            pnlFilterCategory.Visible = (mode == 1);
            pnlFilterPrice.Visible = (mode == 2);

            ExecuteReportQuery();
        }

        private void ExecuteReportQuery()
        {
            List<GiayDep> results;

            if (_currentMode == 1)
            {
                // Yêu cầu 4: Liệt kê danh mục mã giày dép theo từng thể loại
                string catId = (cmbCategory.SelectedItem is ComboBoxItem item) ? item.Value : "";
                results = DatabaseService.Instance.LayGiayTheoTheLoai(catId);
                lblSummaryText.Text = $"Liệt kê danh mục theo thể loại: Tìm thấy {results.Count} mã giày | Tổng tồn kho: {results.Sum(x => x.SoLuongTon)} đôi";
            }
            else if (_currentMode == 2)
            {
                // Yêu cầu 5: Liệt kê danh mục mã giày dép theo giá bán, tỉ lệ giảm giá
                decimal? pMin = numPriceMin.Value > 0 ? numPriceMin.Value : (decimal?)null;
                decimal? pMax = numPriceMax.Value > 0 ? numPriceMax.Value : (decimal?)null;
                decimal? dMin = numDiscountMin.Value > 0 ? numDiscountMin.Value : (decimal?)null;

                results = DatabaseService.Instance.LayGiayTheoGiaVaGiamGia(pMin, pMax, dMin, null);
                lblSummaryText.Text = $"Liệt kê theo giá bán & giảm giá: Tìm thấy {results.Count} mã giày thỏa mãn";
            }
            else
            {
                // Báo cáo tồn kho cảnh báo (<= 10 đôi)
                results = DatabaseService.Instance.DanhSachGiay.Where(g => g.SoLuongTon <= 10).OrderBy(g => g.SoLuongTon).ToList();
                lblSummaryText.Text = $"Cảnh báo tồn kho thấp (<= 10 đôi): {results.Count} mã sản phẩm cần nhập thêm";
            }

            dgvReport.Rows.Clear();
            foreach (var g in results)
            {
                string catName = DatabaseService.Instance.LayTenLoai(g.MaLoai);
                dgvReport.Rows.Add(
                    g.MaGiay,
                    g.TenGiay,
                    catName,
                    g.MauSac,
                    g.Size,
                    g.SoLuongTon,
                    g.GiaBan.ToString("N0", _culture) + " đ",
                    g.TiLeGiamGia > 0 ? $"{g.TiLeGiamGia}%" : "0%",
                    g.GiaSauGiam.ToString("N0", _culture) + " đ",
                    g.TrangThai
                );
            }
        }

        private void btnTabCategory_Click(object sender, EventArgs e) => SwitchMode(1);
        private void btnTabPriceDiscount_Click(object sender, EventArgs e) => SwitchMode(2);
        private void btnTabLowStock_Click(object sender, EventArgs e) => SwitchMode(3);

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_currentMode == 1) ExecuteReportQuery();
        }

        private void btnFilterPrice_Click(object sender, EventArgs e)
        {
            if (_currentMode == 2) ExecuteReportQuery();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
