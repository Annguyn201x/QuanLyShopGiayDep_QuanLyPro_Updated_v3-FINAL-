using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ứng_dụng_quản_lý_giày_dép.Forms;
using ứng_dụng_quản_lý_giày_dép.Helpers;
using ứng_dụng_quản_lý_giày_dép.Models;
using ứng_dụng_quản_lý_giày_dép.Services;

namespace ứng_dụng_quản_lý_giày_dép.Views
{
    public class UserControlReports : UserControl
    {
        private readonly CultureInfo _culture = new CultureInfo("vi-VN");
        private int _currentMode = 1;

        private Button btnTabCategory;
        private Button btnTabPriceDiscount;
        private Button btnTabLowStock;
        private Panel pnlFilterCategory;
        private Panel pnlFilterPrice;
        private ComboBox cmbCategory;
        private NumericUpDown numPriceMin;
        private NumericUpDown numPriceMax;
        private NumericUpDown numDiscountMin;
        private Button btnFilterPrice;
        private Label lblSummary;
        private DataGridView dgvReport;
        private Button btnExportReport;
        private List<GiayDep> _lastResults = new List<GiayDep>();

        public UserControlReports()
        {
            InitializeComponent();
            PopulateCategories();
            SwitchMode(1);
        }

        private void InitializeComponent()
        {
            this.BackColor = UITheme.BgDark;
            this.Dock = DockStyle.Fill;
            this.Font = UITheme.FontRegular;

            // Top Header
            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = UITheme.BgDark };

            var lblHeader = new Label
            {
                Text = "📊 BÁO CÁO & THỐNG KÊ (YÊU CẦU 4 & 5)",
                Font = UITheme.FontHeading,
                ForeColor = UITheme.TextWhite,
                Location = new Point(10, 10),
                AutoSize = true
            };

            // Mode Tabs
            var pnlTabs = new Panel { Location = new Point(10, 45), Size = new Size(1020, 42) };

            btnTabCategory = new Button { Text = "🏷️ Liệt Kê Theo Thể Loại", Size = new Size(230, 36), Location = new Point(0, 0) };
            UITheme.StyleButton(btnTabCategory, UITheme.PrimaryAccent, Color.White);
            btnTabCategory.Click += (s, e) => SwitchMode(1);

            btnTabPriceDiscount = new Button { Text = "💰 Liệt Kê Theo Giá & Giảm Giá", Size = new Size(250, 36), Location = new Point(240, 0) };
            UITheme.StyleButton(btnTabPriceDiscount, UITheme.SecondaryDark, Color.White);
            btnTabPriceDiscount.Click += (s, e) => SwitchMode(2);

            btnTabLowStock = new Button { Text = "⚠️ Cảnh Báo Hàng Sắp Hết", Size = new Size(230, 36), Location = new Point(500, 0) };
            UITheme.StyleButton(btnTabLowStock, UITheme.SecondaryDark, Color.White);
            btnTabLowStock.Click += (s, e) => SwitchMode(3);

            btnExportReport = new Button { Text = "📄 Xuất Báo Cáo", Size = new Size(150, 36), Location = new Point(740, 0) };
            UITheme.StyleButton(btnExportReport, Color.FromArgb(16, 185, 129), Color.White);
            btnExportReport.Click += btnExportReport_Click;

            pnlTabs.Controls.AddRange(new Control[] { btnTabCategory, btnTabPriceDiscount, btnTabLowStock, btnExportReport });
            pnlTop.Controls.AddRange(new Control[] { lblHeader, pnlTabs });

            // Filter Bars Container
            var pnlFilterContainer = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = UITheme.BgDark, Padding = new Padding(10, 0, 10, 0) };

            // Filter Bar 1: Category
            pnlFilterCategory = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(20, 29, 44), BorderStyle = BorderStyle.FixedSingle };
            var lblCat = new Label { Text = "Chọn thể loại giày:", ForeColor = UITheme.TextMuted, Location = new Point(15, 14), AutoSize = true, Font = UITheme.FontBold };
            cmbCategory = new ComboBox { Location = new Point(160, 10), Size = new Size(340, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            UITheme.StyleComboBox(cmbCategory);
            cmbCategory.SelectedIndexChanged += (s, e) => { if (_currentMode == 1) ExecuteQuery(); };
            pnlFilterCategory.Controls.AddRange(new Control[] { lblCat, cmbCategory });

            // Filter Bar 2: Price & Discount
            pnlFilterPrice = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(20, 29, 44), BorderStyle = BorderStyle.FixedSingle, Visible = false };
            var lblP1 = new Label { Text = "Giá bán từ:", ForeColor = UITheme.TextMuted, Location = new Point(15, 14), AutoSize = true, Font = UITheme.FontBold };
            numPriceMin = new NumericUpDown { Location = new Point(105, 11), Size = new Size(150, 27), Maximum = 100000000, Increment = 100000, ThousandsSeparator = true };
            var lblP2 = new Label { Text = "đến:", ForeColor = UITheme.TextMuted, Location = new Point(265, 14), AutoSize = true };
            numPriceMax = new NumericUpDown { Location = new Point(300, 11), Size = new Size(150, 27), Maximum = 100000000, Increment = 100000, ThousandsSeparator = true };
            var lblD = new Label { Text = "Giảm giá tối thiểu (%):", ForeColor = UITheme.TextMuted, Location = new Point(470, 14), AutoSize = true, Font = UITheme.FontBold };
            numDiscountMin = new NumericUpDown { Location = new Point(640, 11), Size = new Size(80, 27), Maximum = 100 };
            btnFilterPrice = new Button { Text = "🔍 Xem Báo Cáo", Location = new Point(740, 8), Size = new Size(140, 32) };
            UITheme.StyleButton(btnFilterPrice, UITheme.PrimaryAccent, Color.White);
            btnFilterPrice.Click += (s, e) => { if (_currentMode == 2) ExecuteQuery(); };
            pnlFilterPrice.Controls.AddRange(new Control[] { lblP1, numPriceMin, lblP2, numPriceMax, lblD, numDiscountMin, btnFilterPrice });

            pnlFilterContainer.Controls.Add(pnlFilterPrice);
            pnlFilterContainer.Controls.Add(pnlFilterCategory);

            // Summary Label
            lblSummary = new Label
            {
                Dock = DockStyle.Top,
                Height = 35,
                ForeColor = UITheme.PrimaryAccent,
                Font = UITheme.FontBold,
                Padding = new Padding(12, 10, 0, 0)
            };

            // Report DataGridView
            dgvReport = new DataGridView { Dock = DockStyle.Fill };
            UITheme.StyleGrid(dgvReport);
            SetupReportGrid();

            var pnlGrid = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10, 5, 10, 10) };
            pnlGrid.Controls.Add(dgvReport);

            this.Controls.Add(pnlGrid);
            this.Controls.Add(lblSummary);
            this.Controls.Add(pnlFilterContainer);
            this.Controls.Add(pnlTop);
        }

        private void SetupReportGrid()
        {
            dgvReport.Columns.Clear();
            dgvReport.Columns.Add("SKU", "Mã Giày (SKU)");
            dgvReport.Columns.Add("Name", "Tên Giày Dép");
            dgvReport.Columns.Add("Category", "Thể Loại");
            dgvReport.Columns.Add("Color", "Màu Sắc");
            dgvReport.Columns.Add("Size", "Size");
            dgvReport.Columns.Add("Stock", "Số Lượng Tồn");
            dgvReport.Columns.Add("Price", "Giá Bán Gốc");
            dgvReport.Columns.Add("Discount", "Tỉ Lệ Giảm");
            dgvReport.Columns.Add("FinalPrice", "Giá Sau Giảm");
            dgvReport.Columns.Add("Status", "Trạng Thái");

            dgvReport.Columns["SKU"].Width = 110;
            dgvReport.Columns["Name"].Width = 230;
            dgvReport.Columns["Category"].Width = 160;
            dgvReport.Columns["Color"].Width = 95;
            dgvReport.Columns["Size"].Width = 65;
            dgvReport.Columns["Stock"].Width = 105;
            dgvReport.Columns["Price"].Width = 125;
            dgvReport.Columns["Discount"].Width = 95;
            dgvReport.Columns["FinalPrice"].Width = 125;
            dgvReport.Columns["Status"].Width = 115;
        }

        public void PopulateCategories()
        {
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add(new ComboBoxItem { Text = "-- Tất Cả Thể Loại --", Value = "" });
            foreach (var cat in DatabaseService.Instance.LoaiGiayDeps)
            {
                cmbCategory.Items.Add(new ComboBoxItem { Text = cat.TenLoai, Value = cat.MaLoai });
            }
            if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
        }

        private void SwitchMode(int mode)
        {
            _currentMode = mode;
            btnTabCategory.BackColor = (mode == 1) ? UITheme.PrimaryAccent : UITheme.SecondaryDark;
            btnTabPriceDiscount.BackColor = (mode == 2) ? UITheme.PrimaryAccent : UITheme.SecondaryDark;
            btnTabLowStock.BackColor = (mode == 3) ? UITheme.PrimaryAccent : UITheme.SecondaryDark;

            pnlFilterCategory.Visible = (mode == 1);
            pnlFilterPrice.Visible = (mode == 2);

            ExecuteQuery();
        }

        public void ExecuteQuery()
        {
            if (_currentMode == 1)
            {
                // Yêu cầu 4: Liệt kê danh mục mã giày theo từng thể loại
                string catId = (cmbCategory.SelectedItem is ComboBoxItem item) ? item.Value : "";
                _lastResults = DatabaseService.Instance.LayGiayTheoTheLoai(catId);
                lblSummary.Text = $"Liệt kê theo thể loại: Tìm thấy {_lastResults.Count} sản phẩm | Tổng số lượng tồn: {_lastResults.Sum(x => x.SoLuongTon):N0} đôi";
            }
            else if (_currentMode == 2)
            {
                // Yêu cầu 5: Liệt kê theo giá bán & giảm giá
                decimal? pMin = numPriceMin.Value > 0 ? numPriceMin.Value : (decimal?)null;
                decimal? pMax = numPriceMax.Value > 0 ? numPriceMax.Value : (decimal?)null;
                decimal? dMin = numDiscountMin.Value > 0 ? numDiscountMin.Value : (decimal?)null;

                _lastResults = DatabaseService.Instance.LayGiayTheoGiaVaGiamGia(pMin, pMax, dMin, null);
                lblSummary.Text = $"Liệt kê theo giá bán & giảm giá: Tìm thấy {_lastResults.Count} sản phẩm thỏa mãn";
            }
            else
            {
                // Cảnh báo tồn kho thấp theo từng Size
                int th = StoreSettingsStorage.Settings.LowStockThreshold;
                _lastResults = DatabaseService.Instance.DanhSachGiay.Where(g => g.SoLuongTon <= th).OrderBy(g => g.SoLuongTon).ToList();
                lblSummary.Text = $"Cảnh báo tồn kho thấp theo từng Size (<= {th} đôi/size): {_lastResults.Count} size cần nhập thêm hàng!";
            }

            dgvReport.Rows.Clear();
            foreach (var g in _lastResults)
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

        private void btnExportReport_Click(object sender, EventArgs e)
        {
            if (_lastResults == null || _lastResults.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu báo cáo để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Tập tin CSV (*.csv)|*.csv|Trang Web HTML (*.html)|*.html";
                sfd.FileName = $"BaoCaoGiayDep_{DateTime.Now:yyyyMMdd_HHmm}.csv";
                sfd.Title = "Chọn nơi lưu file báo cáo";

                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        var sb = new StringBuilder();
                        if (sfd.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                        {
                            sb.AppendLine("Mã Giày (SKU),Tên Giày Dép,Thể Loại,Màu Sắc,Size,Số Lượng Tồn,Giá Bán Gốc,Tỉ Lệ Giảm Giá (%),Giá Sau Giảm,Trạng Thái");
                            foreach (var g in _lastResults)
                            {
                                string catName = DatabaseService.Instance.LayTenLoai(g.MaLoai);
                                sb.AppendLine($"\"{g.MaGiay}\",\"{g.TenGiay}\",\"{catName}\",\"{g.MauSac}\",{g.Size},{g.SoLuongTon},{g.GiaBan},{g.TiLeGiamGia},{g.GiaSauGiam},\"{g.TrangThai}\"");
                            }
                        }
                        else
                        {
                            sb.AppendLine("<html><head><meta charset='utf-8'><title>Báo Cáo Giày Dép</title></head><body>");
                            sb.AppendLine($"<h2>BÁO CÁO THỐNG KÊ SHOP GIÀY DÉP</h2><p>Ngày lập: {DateTime.Now:dd/MM/yyyy HH:mm:ss}</p>");
                            sb.AppendLine("<table border='1' cellpadding='8' style='border-collapse:collapse;width:100%;font-family:sans-serif;'>");
                            sb.AppendLine("<tr style='background:#0f172a;color:#fff;'><th>Mã Giày</th><th>Tên Giày</th><th>Thể Loại</th><th>Màu</th><th>Size</th><th>Tồn</th><th>Giá Bán</th><th>Giảm</th><th>Giá Sau Giảm</th><th>Trạng Thái</th></tr>");
                            foreach (var g in _lastResults)
                            {
                                string catName = DatabaseService.Instance.LayTenLoai(g.MaLoai);
                                sb.AppendLine($"<tr><td>{g.MaGiay}</td><td>{g.TenGiay}</td><td>{catName}</td><td>{g.MauSac}</td><td>{g.Size}</td><td>{g.SoLuongTon}</td><td>{g.GiaBan:N0} đ</td><td>{g.TiLeGiamGia}%</td><td>{g.GiaSauGiam:N0} đ</td><td>{g.TrangThai}</td></tr>");
                            }
                            sb.AppendLine("</table></body></html>");
                        }

                        File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);

                        var confirm = MessageBox.Show(
                            $"Đã xuất báo cáo thành công tại:\n{sfd.FileName}\n\nBạn có muốn mở file ngay không?",
                            "Thành công",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Information
                        );

                        if (confirm == DialogResult.Yes)
                        {
                            Process.Start(sfd.FileName);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xuất file báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
