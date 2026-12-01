using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using ứng_dụng_quản_lý_giày_dép.Forms;
using ứng_dụng_quản_lý_giày_dép.Helpers;
using ứng_dụng_quản_lý_giày_dép.Models;
using ứng_dụng_quản_lý_giày_dép.Services;

namespace ứng_dụng_quản_lý_giày_dép.Views
{
    public class UserControlDashboard : UserControl
    {
        private readonly CultureInfo _culture = new CultureInfo("vi-VN");

        // Top controls & KPI filters
        private ComboBox cmbKpiTimeFilter;
        private Button btnQuickAddProduct;
        private Button btnRefresh;

        // 4 KPI Cards
        private Label lblRevenueVal;
        private Label lblRevenueSub;
        private Label lblProfitVal;
        private Label lblProfitSub;
        private Label lblStockVal;
        private Label lblStockSub;
        private Label lblAlertVal;
        private Label lblAlertSub;

        // Top 2 Tables
        private DataGridView dgvLowStockProducts;
        private DataGridView dgvRecentOrders;
        private Label lblLowStockTitle;
        private Label lblRecentOrdersTitle;

        // Bottom Visuals: Revenue/Profit Chart + Top 5 Best Selling Shoes
        private ComboBox cmbChartPeriod;
        private Chart chartRevenueProfit;
        private DataGridView dgvTopSelling;
        private Label lblTopSellingTitle;

        public event EventHandler RequestNavigateOrders;
        public event EventHandler RequestNavigateProducts;
        public event Action<string> RequestQuickRestockProduct;

        public UserControlDashboard()
        {
            InitializeComponent();
            RefreshDashboard();
        }

        private void InitializeComponent()
        {
            this.BackColor = UITheme.BgDark;
            this.Dock = DockStyle.Fill;
            this.Font = UITheme.FontRegular;

            // 1. Header Bar (Đã bỏ nút Lập Phiếu Bán bị trùng với tab Đơn Hàng)
            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = UITheme.BgDark };
            var lblTitle = new Label
            {
                Text = "📊 TRUNG TÂM ĐIỀU HÀNH QUẢN LÝ SHOP GIÀY DÉP",
                Font = UITheme.FontHeading,
                ForeColor = UITheme.TextWhite,
                Location = new Point(8, 13),
                AutoSize = true
            };

            var lblFilterKpi = new Label
            {
                Text = "Mốc KPI:",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = UITheme.TextMuted,
                Location = new Point(545, 16),
                AutoSize = true
            };

            cmbKpiTimeFilter = new ComboBox
            {
                Location = new Point(610, 11),
                Size = new Size(135, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            UITheme.StyleComboBox(cmbKpiTimeFilter);
            cmbKpiTimeFilter.Items.AddRange(new object[] { "Tháng này", "Hôm nay", "7 ngày qua", "Năm nay", "Toàn thời gian" });
            cmbKpiTimeFilter.SelectedIndex = 0;
            cmbKpiTimeFilter.SelectedIndexChanged += (s, e) => RefreshDashboard();

            btnRefresh = new Button { Text = "🔄 Làm Mới", Size = new Size(105, 34), Location = new Point(755, 8) };
            UITheme.StyleButton(btnRefresh, UITheme.SecondaryDark, Color.White);
            btnRefresh.Click += (s, e) => RefreshDashboard();

            btnQuickAddProduct = new Button { Text = "➕ Nhập Mã Mới", Size = new Size(145, 34), Location = new Point(868, 8) };
            UITheme.StyleButton(btnQuickAddProduct, Color.FromArgb(14, 116, 144), Color.White);
            btnQuickAddProduct.Click += (s, e) =>
            {
                using (var dlg = new FormProductEdit())
                {
                    if (dlg.ShowDialog(this) == DialogResult.OK)
                    {
                        RefreshDashboard();
                        RequestNavigateProducts?.Invoke(this, EventArgs.Empty);
                    }
                }
            };

            pnlTop.Controls.AddRange(new Control[] { lblTitle, lblFilterKpi, cmbKpiTimeFilter, btnRefresh, btnQuickAddProduct });

            // 2. 4 Thẻ KPI trên cùng (Có mốc thời gian, so sánh %, biên lãi %, sửa && và đếm theo Size)
            var pnlCardsContainer = new Panel { Dock = DockStyle.Top, Height = 104, BackColor = UITheme.BgDark };

            var cardRevenue = CreateKpiCard("💰 DOANH THU THỰC THU", "0 đ", "So với kỳ trước: --", Color.FromArgb(14, 165, 233), out lblRevenueVal, out lblRevenueSub, 0);
            var cardProfit = CreateKpiCard("📈 LỢI NHUẬN GỘP", "0 đ", "Biên lãi gộp: 0%", Color.FromArgb(16, 185, 129), out lblProfitVal, out lblProfitSub, 1);
            var cardStock = CreateKpiCard("📦 TỒN KHO && VỐN HÀNG", "0 đôi", "Giá trị tồn thực tế", Color.FromArgb(139, 92, 246), out lblStockVal, out lblStockSub, 2);
            var cardAlert = CreateKpiCard("⚠️ CẦN NHẬP HÀNG GẤP", "0 size", "Dưới ngưỡng tối thiểu/size", Color.FromArgb(239, 68, 68), out lblAlertVal, out lblAlertSub, 3);

            pnlCardsContainer.Controls.AddRange(new Control[] { cardRevenue, cardProfit, cardStock, cardAlert });

            // 3. Khu vực nội dung chính chia 2 tầng: Tầng trên 2 bảng dữ liệu (thu gọn 5-6 dòng), Tầng dưới Biểu đồ & Top 5 bán chạy
            var mainSplit = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = UITheme.BgDark,
                Padding = new Padding(0, 4, 0, 0)
            };
            mainSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 46F));
            mainSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 54F));

            // Tầng trên: 2 bảng dữ liệu (Trái: Cảnh báo nhập kho theo Size | Phải: Nhật ký giao dịch gần nhất)
            var pnlTopTables = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = UITheme.BgDark
            };
            pnlTopTables.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            pnlTopTables.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));

            var pnlLeft = new Panel { Dock = DockStyle.Fill, Padding = new Padding(6, 0, 6, 4) };
            lblLowStockTitle = new Label
            {
                Text = "🚨 Size Giày Sắp Hết / Hết Hàng (Double-click để nhập kho):",
                Font = UITheme.FontBold,
                ForeColor = Color.FromArgb(220, 38, 38),
                Dock = DockStyle.Top,
                Height = 24
            };
            dgvLowStockProducts = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true };
            UITheme.StyleGrid(dgvLowStockProducts);
            dgvLowStockProducts.RowTemplate.Height = 32;
            dgvLowStockProducts.ColumnHeadersHeight = 34;
            SetupLowStockGrid();
            dgvLowStockProducts.CellDoubleClick += DgvLowStockProducts_CellDoubleClick;
            pnlLeft.Controls.Add(dgvLowStockProducts);
            pnlLeft.Controls.Add(lblLowStockTitle);

            var pnlRight = new Panel { Dock = DockStyle.Fill, Padding = new Padding(6, 0, 6, 4) };
            lblRecentOrdersTitle = new Label
            {
                Text = "🕒 Nhật Ký Giao Dịch Gần Nhất (Click / Double-click xem chi tiết):",
                Font = UITheme.FontBold,
                ForeColor = UITheme.TextMuted,
                Dock = DockStyle.Top,
                Height = 24
            };
            dgvRecentOrders = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true };
            UITheme.StyleGrid(dgvRecentOrders);
            dgvRecentOrders.RowTemplate.Height = 32;
            dgvRecentOrders.ColumnHeadersHeight = 34;
            SetupRecentOrdersGrid();
            dgvRecentOrders.CellDoubleClick += DgvRecentOrders_CellDoubleClick;
            pnlRight.Controls.Add(dgvRecentOrders);
            pnlRight.Controls.Add(lblRecentOrdersTitle);

            pnlTopTables.Controls.Add(pnlLeft, 0, 0);
            pnlTopTables.Controls.Add(pnlRight, 1, 0);

            // Tầng dưới: Trái = Biểu đồ Doanh thu & Lợi nhuận (tùy chọn Ngày/Tuần/Tháng/Năm) | Phải = Top 5 mẫu giày bán chạy nhất
            var pnlBottomVisuals = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = UITheme.BgDark,
                Padding = new Padding(0, 4, 0, 0)
            };
            pnlBottomVisuals.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            pnlBottomVisuals.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));

            // Panel Biểu đồ
            var pnlChartCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(6, 2, 6, 4),
                Padding = new Padding(8)
            };

            var pnlChartHeader = new Panel { Dock = DockStyle.Top, Height = 32, BackColor = Color.White };
            var lblChartTitle = new Label
            {
                Text = "📈 BIỂU ĐỒ DOANH THU && LỢI NHUẬN",
                Font = UITheme.FontBold,
                ForeColor = UITheme.TextWhite,
                Location = new Point(4, 6),
                AutoSize = true
            };

            var lblPeriodLabel = new Label
            {
                Text = "Xem theo:",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = UITheme.TextMuted,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(375, 7),
                AutoSize = true
            };

            cmbChartPeriod = new ComboBox
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(445, 3),
                Size = new Size(145, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold)
            };
            UITheme.StyleComboBox(cmbChartPeriod);
            cmbChartPeriod.Items.AddRange(new object[]
            {
                "7 ngày gần nhất",
                "Theo tuần (4 tuần)",
                "Theo tháng (6 tháng)",
                "Theo năm"
            });
            cmbChartPeriod.SelectedIndex = 0;
            cmbChartPeriod.SelectedIndexChanged += (s, e) => UpdateRevenueChart();

            pnlChartHeader.Controls.AddRange(new Control[] { lblChartTitle, lblPeriodLabel, cmbChartPeriod });

            chartRevenueProfit = new Chart { Dock = DockStyle.Fill, BackColor = Color.White };
            SetupChartControl();

            pnlChartCard.Controls.Add(chartRevenueProfit);
            pnlChartCard.Controls.Add(pnlChartHeader);

            // Panel Top 5 mẫu giày bán chạy nhất
            var pnlTopSellingCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(6, 2, 6, 4),
                Padding = new Padding(8)
            };

            lblTopSellingTitle = new Label
            {
                Text = "🏆 TOP 5 MẪU GIÀY BÁN CHẠY NHẤT THÁNG",
                Font = UITheme.FontBold,
                ForeColor = Color.FromArgb(2, 132, 199),
                Dock = DockStyle.Top,
                Height = 28
            };

            dgvTopSelling = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true };
            UITheme.StyleGrid(dgvTopSelling);
            dgvTopSelling.RowTemplate.Height = 32;
            dgvTopSelling.ColumnHeadersHeight = 34;
            SetupTopSellingGrid();

            pnlTopSellingCard.Controls.Add(dgvTopSelling);
            pnlTopSellingCard.Controls.Add(lblTopSellingTitle);

            pnlBottomVisuals.Controls.Add(pnlChartCard, 0, 0);
            pnlBottomVisuals.Controls.Add(pnlTopSellingCard, 1, 0);

            mainSplit.Controls.Add(pnlTopTables, 0, 0);
            mainSplit.Controls.Add(pnlBottomVisuals, 0, 1);

            this.Controls.Add(mainSplit);
            this.Controls.Add(pnlCardsContainer);
            this.Controls.Add(pnlTop);
        }

        private Panel CreateKpiCard(string title, string initialValue, string initialSub, Color accentColor, out Label lblVal, out Label lblSub, int index)
        {
            var pnl = new Panel
            {
                Width = 248,
                Height = 94,
                BackColor = UITheme.BgCard,
                Location = new Point(index * 256 + 6, 4),
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblT = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 8.3F, FontStyle.Bold),
                ForeColor = UITheme.TextMuted,
                Location = new Point(12, 8),
                AutoSize = true
            };

            lblVal = new Label
            {
                Text = initialValue,
                Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
                ForeColor = accentColor,
                Location = new Point(12, 32),
                AutoSize = true
            };

            lblSub = new Label
            {
                Text = initialSub,
                Font = new Font("Segoe UI", 8.2F, FontStyle.Regular),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(12, 64),
                Size = new Size(226, 20),
                AutoEllipsis = true
            };

            pnl.Controls.Add(lblT);
            pnl.Controls.Add(lblVal);
            pnl.Controls.Add(lblSub);
            return pnl;
        }

        private void SetupLowStockGrid()
        {
            dgvLowStockProducts.Columns.Clear();
            dgvLowStockProducts.Columns.Add("SKU", "Mã SKU");
            dgvLowStockProducts.Columns.Add("Name", "Tên Giày Dép");
            dgvLowStockProducts.Columns.Add("Size", "Size");
            dgvLowStockProducts.Columns.Add("Stock", "Tồn");
            dgvLowStockProducts.Columns.Add("Status", "Trạng Thái");

            dgvLowStockProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLowStockProducts.Columns["SKU"].FillWeight = 20;
            dgvLowStockProducts.Columns["Name"].FillWeight = 40;
            dgvLowStockProducts.Columns["Size"].FillWeight = 12;
            dgvLowStockProducts.Columns["Stock"].FillWeight = 11;
            dgvLowStockProducts.Columns["Status"].FillWeight = 17;
        }

        private void SetupRecentOrdersGrid()
        {
            dgvRecentOrders.Columns.Clear();
            dgvRecentOrders.Columns.Add("Code", "Mã HĐ");
            dgvRecentOrders.Columns.Add("Date", "Thời Gian");
            dgvRecentOrders.Columns.Add("Cust", "Khách Hàng");
            dgvRecentOrders.Columns.Add("Total", "Thực Thu");
            dgvRecentOrders.Columns.Add("Status", "Trạng Thái");

            // Tự giãn đều các cột để chữ "Đã thanh toán" hiển thị trọn vẹn không bị cắt
            dgvRecentOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecentOrders.Columns["Code"].FillWeight = 21;
            dgvRecentOrders.Columns["Date"].FillWeight = 18;
            dgvRecentOrders.Columns["Cust"].FillWeight = 24;
            dgvRecentOrders.Columns["Total"].FillWeight = 19;
            dgvRecentOrders.Columns["Status"].FillWeight = 18;
        }

        private void SetupTopSellingGrid()
        {
            dgvTopSelling.Columns.Clear();
            dgvTopSelling.Columns.Add("Rank", "#");
            dgvTopSelling.Columns.Add("Name", "Mẫu Giày Dép");
            dgvTopSelling.Columns.Add("SoldQty", "Đã Bán");
            dgvTopSelling.Columns.Add("Revenue", "Doanh Thu");

            dgvTopSelling.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTopSelling.Columns["Rank"].FillWeight = 10;
            dgvTopSelling.Columns["Name"].FillWeight = 46;
            dgvTopSelling.Columns["SoldQty"].FillWeight = 18;
            dgvTopSelling.Columns["Revenue"].FillWeight = 26;
        }

        private void SetupChartControl()
        {
            chartRevenueProfit.ChartAreas.Clear();
            chartRevenueProfit.Series.Clear();
            chartRevenueProfit.Legends.Clear();

            var area = new ChartArea("MainArea")
            {
                BackColor = Color.White
            };
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.LineColor = Color.FromArgb(203, 213, 225);
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8.2F);
            area.AxisX.LabelStyle.ForeColor = Color.FromArgb(71, 85, 105);

            area.AxisY.MajorGrid.LineColor = Color.FromArgb(241, 245, 249);
            area.AxisY.LineColor = Color.FromArgb(203, 213, 225);
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8F);
            area.AxisY.LabelStyle.ForeColor = Color.FromArgb(71, 85, 105);
            area.AxisY.LabelStyle.Format = "#,##0";

            chartRevenueProfit.ChartAreas.Add(area);

            var legend = new Legend("MainLegend")
            {
                Docking = Docking.Top,
                Alignment = StringAlignment.Far,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
            };
            chartRevenueProfit.Legends.Add(legend);

            var sRev = new Series("Doanh thu")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(14, 165, 233),
                IsValueShownAsLabel = false
            };
            sRev["PointWidth"] = "0.48";

            var sProfit = new Series("Lợi nhuận gộp")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(16, 185, 129),
                IsValueShownAsLabel = false
            };
            sProfit["PointWidth"] = "0.48";

            chartRevenueProfit.Series.Add(sRev);
            chartRevenueProfit.Series.Add(sProfit);
        }

        private void DgvLowStockProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string sku = dgvLowStockProducts.Rows[e.RowIndex].Cells["SKU"].Value?.ToString();
            if (string.IsNullOrEmpty(sku)) return;

            if (RequestQuickRestockProduct != null)
            {
                RequestQuickRestockProduct.Invoke(sku);
            }
            else
            {
                RequestNavigateProducts?.Invoke(this, EventArgs.Empty);
            }
        }

        private void DgvRecentOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string orderCode = dgvRecentOrders.Rows[e.RowIndex].Cells["Code"].Value?.ToString();
            if (string.IsNullOrEmpty(orderCode)) return;

            var hd = DatabaseService.Instance.DanhSachHoaDon.FirstOrDefault(h => h.MaHD == orderCode);
            if (hd == null) return;

            var itemsDesc = hd.DanhSachChiTiet != null && hd.DanhSachChiTiet.Count > 0
                ? string.Join("\n", hd.DanhSachChiTiet.Select(c =>
                    $"• [{c.MaGiay}] {c.TenGiay} (Size {c.Size}, {c.MauSac}) x{c.SoLuong} = {c.ThanhTien.ToString("N0", _culture)} đ"))
                : "(Không có chi tiết sản phẩm)";

            string discountNote = hd.TiLeGiamGiaMuaNhieu > 0
                ? $"Giảm giá đơn / VIP: {hd.TiLeGiamGiaMuaNhieu:0.#}% (-{hd.TienGiamMuaNhieu.ToString("N0", _culture)} đ)"
                : "Giảm giá đơn / VIP: Không áp dụng (0%)";

            MessageBox.Show(
                this,
                $"MÃ HÓA ĐƠN: {hd.MaHD}\n" +
                $"Thời gian: {hd.NgayBan:dd/MM/yyyy HH:mm}\n" +
                $"Khách hàng: {hd.TenKH} ({(string.IsNullOrEmpty(hd.SoDienThoai) ? "Khách lẻ" : hd.SoDienThoai)})\n" +
                $"Trạng thái: {hd.TrangThai} | Thanh toán: {hd.PhuongThucThanhToan}\n\n" +
                $"DANH SÁCH SẢN PHẨM ĐÃ MUA:\n{itemsDesc}\n\n" +
                $"Tổng tiền hàng: {hd.TongTienGoc.ToString("N0", _culture)} đ\n" +
                $"{discountNote}\n" +
                $"THỰC THU: {hd.TongTienThanhToan.ToString("N0", _culture)} đ",
                $"Chi Tiết Hóa Đơn - {hd.MaHD}",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        public void RefreshDashboard()
        {
            int threshold = StoreSettingsStorage.Settings.LowStockThreshold;
            DateTime now = DateTime.Now;
            string kpiMode = cmbKpiTimeFilter?.SelectedItem?.ToString() ?? "Tháng này";

            var allValidOrders = DatabaseService.Instance.DanhSachHoaDon
                .Where(h => h.TrangThai != "Đã hủy")
                .ToList();

            List<HoaDon> currentOrders;
            List<HoaDon> prevOrders;
            string compareLabel;

            if (kpiMode == "Hôm nay")
            {
                currentOrders = allValidOrders.Where(h => h.NgayBan.Date == now.Date).ToList();
                prevOrders = allValidOrders.Where(h => h.NgayBan.Date == now.Date.AddDays(-1)).ToList();
                compareLabel = "so với hôm qua";
            }
            else if (kpiMode == "7 ngày qua")
            {
                currentOrders = allValidOrders.Where(h => h.NgayBan.Date >= now.Date.AddDays(-6)).ToList();
                prevOrders = allValidOrders.Where(h => h.NgayBan.Date >= now.Date.AddDays(-13) && h.NgayBan.Date <= now.Date.AddDays(-7)).ToList();
                compareLabel = "so với 7 ngày trước";
            }
            else if (kpiMode == "Năm nay")
            {
                currentOrders = allValidOrders.Where(h => h.NgayBan.Year == now.Year).ToList();
                prevOrders = allValidOrders.Where(h => h.NgayBan.Year == now.Year - 1).ToList();
                compareLabel = "so với năm trước";
            }
            else if (kpiMode == "Toàn thời gian")
            {
                currentOrders = allValidOrders;
                prevOrders = new List<HoaDon>();
                compareLabel = "toàn bộ lịch sử";
            }
            else // Tháng này
            {
                currentOrders = allValidOrders.Where(h => h.NgayBan.Year == now.Year && h.NgayBan.Month == now.Month).ToList();
                var lastMonth = now.AddMonths(-1);
                prevOrders = allValidOrders.Where(h => h.NgayBan.Year == lastMonth.Year && h.NgayBan.Month == lastMonth.Month).ToList();
                compareLabel = "so với tháng trước";
            }

            decimal totalRevenue = currentOrders.Sum(h => h.TongTienThanhToan);
            decimal totalProfit = currentOrders.Sum(h => h.LoiNhuanRong);
            int validOrdersCount = currentOrders.Count;

            // So sánh % với kỳ trước
            string revCompareText;
            if (kpiMode == "Toàn thời gian")
            {
                revCompareText = $"Tổng hợp {validOrdersCount} đơn hàng thành công";
            }
            else
            {
                decimal prevRev = prevOrders.Sum(h => h.TongTienThanhToan);
                if (prevRev > 0)
                {
                    decimal pct = ((totalRevenue - prevRev) / prevRev) * 100M;
                    string sign = pct >= 0 ? "+" : "";
                    revCompareText = $"{sign}{pct:0.#}% {compareLabel}";
                }
                else
                {
                    revCompareText = totalRevenue > 0 ? $"Tăng trưởng mới ({compareLabel})" : $"Chưa phát sinh ({compareLabel})";
                }
            }

            // Biên lợi nhuận gộp (%)
            decimal marginPct = totalRevenue > 0 ? (totalProfit / totalRevenue) * 100M : 0M;

            // Tồn kho & Cảnh báo theo từng Size
            int totalStock = DatabaseService.Instance.TongSoLuongTonKho();
            decimal stockCapital = DatabaseService.Instance.TongGiaTriVonTonKho();
            var lowSizeItems = DatabaseService.Instance.DanhSachGiay
                .Where(g => g.SoLuongTon <= threshold)
                .OrderBy(g => g.SoLuongTon)
                .ToList();
            int lowSizeCount = lowSizeItems.Count;
            int outOfStockSizeCount = lowSizeItems.Count(g => g.SoLuongTon <= 0);

            lblRevenueVal.Text = $"{totalRevenue.ToString("N0", _culture)} đ ({validOrdersCount} đơn)";
            lblRevenueSub.Text = revCompareText;

            lblProfitVal.Text = $"{totalProfit.ToString("N0", _culture)} đ (~{marginPct:0.#}%)";
            lblProfitSub.Text = totalRevenue > 0 ? $"Tỷ suất lợi nhuận gộp: {marginPct:0.#}%" : "Chưa có doanh thu trong kỳ";

            lblStockVal.Text = $"{totalStock:N0} đôi • {(stockCapital / 1000000M):N1}tr vốn";
            lblStockSub.Text = $"Tổng {DatabaseService.Instance.DanhSachGiay.Count} phân loại size đang quản lý";

            lblAlertVal.Text = $"{lowSizeCount} size sắp hết / hết hàng";
            lblAlertSub.Text = $"Ngưỡng <= {threshold} đôi/size ({outOfStockSizeCount} size đã hết sạch)";

            // Bảng trái: Cảnh báo nhập kho theo Size
            dgvLowStockProducts.Rows.Clear();
            foreach (var g in lowSizeItems)
            {
                dgvLowStockProducts.Rows.Add(g.MaGiay, g.TenGiay, g.Size, g.SoLuongTon, g.TrangThai);
            }

            // Bảng phải: Nhật ký giao dịch gần nhất
            dgvRecentOrders.Rows.Clear();
            var recentOrders = DatabaseService.Instance.DanhSachHoaDon
                .OrderByDescending(h => h.NgayBan)
                .Take(8)
                .ToList();
            foreach (var h in recentOrders)
            {
                dgvRecentOrders.Rows.Add(
                    h.MaHD,
                    h.NgayBan.ToString("dd/MM HH:mm"),
                    h.TenKH,
                    h.TongTienThanhToan.ToString("N0", _culture) + " đ",
                    h.TrangThai ?? "Đã thanh toán"
                );
            }

            // Bảng Top 5 mẫu giày bán chạy nhất tháng
            RefreshTopSellingShoes(allValidOrders, now);

            // Biểu đồ Doanh thu & Lợi nhuận
            UpdateRevenueChart();
        }

        private void RefreshTopSellingShoes(List<HoaDon> validOrders, DateTime now)
        {
            dgvTopSelling.Rows.Clear();
            var monthOrders = validOrders
                .Where(h => h.NgayBan.Year == now.Year && h.NgayBan.Month == now.Month && h.DanhSachChiTiet != null)
                .ToList();

            string titleSuffix = "THÁNG NÀY";
            if (monthOrders.Count == 0)
            {
                monthOrders = validOrders.Where(h => h.DanhSachChiTiet != null).ToList();
                titleSuffix = "TOÀN KỲ";
            }
            lblTopSellingTitle.Text = $"🏆 TOP 5 MẪU GIÀY BÁN CHẠY NHẤT ({titleSuffix})";

            var top5 = monthOrders
                .SelectMany(h => h.DanhSachChiTiet)
                .GroupBy(c => c.TenGiay)
                .Select(g => new
                {
                    TenGiay = g.Key,
                    SoLuong = g.Sum(x => x.SoLuong),
                    DoanhThu = g.Sum(x => x.ThanhTien)
                })
                .OrderByDescending(x => x.SoLuong)
                .ThenByDescending(x => x.DoanhThu)
                .Take(5)
                .ToList();

            int rank = 1;
            foreach (var item in top5)
            {
                dgvTopSelling.Rows.Add(
                    $"#{rank++}",
                    item.TenGiay,
                    $"{item.SoLuong} đôi",
                    item.DoanhThu.ToString("N0", _culture) + " đ"
                );
            }
        }

        private void UpdateRevenueChart()
        {
            if (chartRevenueProfit == null || chartRevenueProfit.Series.Count < 2) return;

            var sRev = chartRevenueProfit.Series["Doanh thu"];
            var sProfit = chartRevenueProfit.Series["Lợi nhuận gộp"];
            sRev.Points.Clear();
            sProfit.Points.Clear();

            var validOrders = DatabaseService.Instance.DanhSachHoaDon
                .Where(h => h.TrangThai != "Đã hủy")
                .ToList();

            string mode = cmbChartPeriod?.SelectedItem?.ToString() ?? "7 ngày gần nhất";
            DateTime now = DateTime.Now;

            if (mode == "7 ngày gần nhất")
            {
                for (int i = 6; i >= 0; i--)
                {
                    DateTime day = now.Date.AddDays(-i);
                    var dayOrders = validOrders.Where(h => h.NgayBan.Date == day).ToList();
                    decimal rev = dayOrders.Sum(h => h.TongTienThanhToan);
                    decimal prof = dayOrders.Sum(h => h.LoiNhuanRong);

                    string label = day.ToString("dd/MM");
                    int idx1 = sRev.Points.AddXY(label, (double)rev);
                    sRev.Points[idx1].ToolTip = $"Ngày {day:dd/MM/yyyy}\nDoanh thu: {rev:N0} đ";

                    int idx2 = sProfit.Points.AddXY(label, (double)prof);
                    sProfit.Points[idx2].ToolTip = $"Ngày {day:dd/MM/yyyy}\nLợi nhuận: {prof:N0} đ";
                }
            }
            else if (mode == "Theo tuần (4 tuần)")
            {
                // 4 tuần gần nhất (tính từ thứ 2 đầu tuần)
                int diffToMonday = ((int)now.DayOfWeek + 6) % 7;
                DateTime currentMonday = now.Date.AddDays(-diffToMonday);

                for (int w = 3; w >= 0; w--)
                {
                    DateTime startWeek = currentMonday.AddDays(-7 * w);
                    DateTime endWeek = startWeek.AddDays(6);
                    var weekOrders = validOrders.Where(h => h.NgayBan.Date >= startWeek && h.NgayBan.Date <= endWeek).ToList();
                    decimal rev = weekOrders.Sum(h => h.TongTienThanhToan);
                    decimal prof = weekOrders.Sum(h => h.LoiNhuanRong);

                    string label = $"{startWeek:dd/MM}-{endWeek:dd/MM}";
                    int idx1 = sRev.Points.AddXY(label, (double)rev);
                    sRev.Points[idx1].ToolTip = $"Tuần {label}\nDoanh thu: {rev:N0} đ";

                    int idx2 = sProfit.Points.AddXY(label, (double)prof);
                    sProfit.Points[idx2].ToolTip = $"Tuần {label}\nLợi nhuận: {prof:N0} đ";
                }
            }
            else if (mode == "Theo tháng (6 tháng)")
            {
                for (int m = 5; m >= 0; m--)
                {
                    DateTime targetMonth = new DateTime(now.Year, now.Month, 1).AddMonths(-m);
                    var monthOrders = validOrders.Where(h => h.NgayBan.Year == targetMonth.Year && h.NgayBan.Month == targetMonth.Month).ToList();
                    decimal rev = monthOrders.Sum(h => h.TongTienThanhToan);
                    decimal prof = monthOrders.Sum(h => h.LoiNhuanRong);

                    string label = $"T{targetMonth.Month}/{targetMonth.Year % 100:D2}";
                    int idx1 = sRev.Points.AddXY(label, (double)rev);
                    sRev.Points[idx1].ToolTip = $"Tháng {targetMonth:MM/yyyy}\nDoanh thu: {rev:N0} đ";

                    int idx2 = sProfit.Points.AddXY(label, (double)prof);
                    sProfit.Points[idx2].ToolTip = $"Tháng {targetMonth:MM/yyyy}\nLợi nhuận: {prof:N0} đ";
                }
            }
            else // Theo năm
            {
                for (int y = now.Year - 3; y <= now.Year; y++)
                {
                    var yearOrders = validOrders.Where(h => h.NgayBan.Year == y).ToList();
                    decimal rev = yearOrders.Sum(h => h.TongTienThanhToan);
                    decimal prof = yearOrders.Sum(h => h.LoiNhuanRong);

                    string label = $"Năm {y}";
                    int idx1 = sRev.Points.AddXY(label, (double)rev);
                    sRev.Points[idx1].ToolTip = $"Năm {y}\nDoanh thu: {rev:N0} đ";

                    int idx2 = sProfit.Points.AddXY(label, (double)prof);
                    sProfit.Points[idx2].ToolTip = $"Năm {y}\nLợi nhuận: {prof:N0} đ";
                }
            }
        }
    }
}
