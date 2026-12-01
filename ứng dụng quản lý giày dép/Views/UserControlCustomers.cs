using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using ứng_dụng_quản_lý_giày_dép.Helpers;
using ứng_dụng_quản_lý_giày_dép.Models;
using ứng_dụng_quản_lý_giày_dép.Services;

namespace ứng_dụng_quản_lý_giày_dép.Views
{
    public class UserControlCustomers : UserControl
    {
        private readonly CultureInfo _culture = new CultureInfo("vi-VN");
        private DataGridView dgvCustomers;
        private DataGridView dgvCustomerPurchasedItems;
        private Label lblCustTitle;
        private Label lblItemsTitle;
        private TextBox txtSearchCust;
        private Button btnShowAllItems;
        private Label lblSelectedCustSummary;

        public UserControlCustomers()
        {
            InitializeComponent();
            LoadCustomers();
        }

        private void InitializeComponent()
        {
            this.BackColor = UITheme.BgDark;
            this.Dock = DockStyle.Fill;
            this.Font = UITheme.FontRegular;

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 95, BackColor = UITheme.BgDark };

            var lblHeader = new Label
            {
                Text = "👥 QUẢN LÝ KHÁCH HÀNG ĐÃ MUA & PHÂN TÍCH HÀNH VI MUA SẮM (YÊU CẦU 6 & 7)",
                Font = UITheme.FontHeading,
                ForeColor = UITheme.TextWhite,
                Location = new Point(10, 10),
                AutoSize = true
            };

            var pnlToolbar = new Panel { Location = new Point(10, 45), Size = new Size(1050, 42) };

            var lblSearch = new Label { Text = "Tìm khách hàng:", ForeColor = UITheme.TextMuted, Location = new Point(0, 8), AutoSize = true, Font = UITheme.FontBold };
            txtSearchCust = new TextBox { Location = new Point(125, 6), Size = new Size(240, 28) };
            UITheme.StyleSearchBox(txtSearchCust);
            txtSearchCust.TextChanged += (s, e) => LoadCustomers();

            btnShowAllItems = new Button { Text = "📊 Phân Tích Gu & Size Khách", Size = new Size(235, 36), Location = new Point(380, 0) };
            UITheme.StyleButton(btnShowAllItems, UITheme.PrimaryAccent, Color.White);
            btnShowAllItems.Click += btnShowAllItems_Click;

            lblSelectedCustSummary = new Label
            {
                ForeColor = Color.FromArgb(5, 150, 105),
                Font = UITheme.FontBold,
                Location = new Point(625, 8),
                Size = new Size(415, 26),
                TextAlign = ContentAlignment.MiddleRight
            };

            pnlToolbar.Controls.AddRange(new Control[] { lblSearch, txtSearchCust, btnShowAllItems, lblSelectedCustSummary });
            pnlTop.Controls.AddRange(new Control[] { lblHeader, pnlToolbar });

            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 240,
                BackColor = Color.FromArgb(203, 213, 225)
            };

            var pnlCustGrid = new Panel { Dock = DockStyle.Fill, BackColor = UITheme.BgDark, Padding = new Padding(10, 5, 10, 5) };
            lblCustTitle = new Label { Text = "Danh sách khách hàng đã mua hàng (Yêu cầu 6):", Dock = DockStyle.Top, Height = 25, ForeColor = UITheme.TextMuted, Font = UITheme.FontBold };
            dgvCustomers = new DataGridView { Dock = DockStyle.Fill };
            UITheme.StyleGrid(dgvCustomers);
            SetupCustomersGrid();
            dgvCustomers.SelectionChanged += (s, e) => LoadCustomerItems();
            pnlCustGrid.Controls.Add(dgvCustomers);
            pnlCustGrid.Controls.Add(lblCustTitle);
            split.Panel1.Controls.Add(pnlCustGrid);

            var pnlItemGrid = new Panel { Dock = DockStyle.Fill, BackColor = UITheme.BgDark, Padding = new Padding(10, 5, 10, 5) };
            lblItemsTitle = new Label { Text = "Chi tiết các mặt hàng khách đã mua (Yêu cầu 7):", Dock = DockStyle.Top, Height = 25, ForeColor = UITheme.TextMuted, Font = UITheme.FontBold };
            dgvCustomerPurchasedItems = new DataGridView { Dock = DockStyle.Fill };
            UITheme.StyleGrid(dgvCustomerPurchasedItems);
            SetupPurchasedItemsGrid();
            pnlItemGrid.Controls.Add(dgvCustomerPurchasedItems);
            pnlItemGrid.Controls.Add(lblItemsTitle);
            split.Panel2.Controls.Add(pnlItemGrid);

            this.Controls.Add(split);
            this.Controls.Add(pnlTop);
        }

        private void SetupCustomersGrid()
        {
            dgvCustomers.Columns.Clear();
            dgvCustomers.Columns.Add("MaKH", "Mã Khách");
            dgvCustomers.Columns.Add("TenKH", "Họ Tên Khách Hàng");
            dgvCustomers.Columns.Add("Tier", "Hạng Khách");
            dgvCustomers.Columns.Add("Phone", "Số Điện Thoại");
            dgvCustomers.Columns.Add("OrdersCount", "Số Đơn");
            dgvCustomers.Columns.Add("TotalSpent", "Tổng Chi Tiêu");
            dgvCustomers.Columns.Add("LastOrder", "Mua Gần Nhất");
            dgvCustomers.Columns.Add("Address", "Địa Chỉ");

            dgvCustomers.Columns["MaKH"].Width = 95;
            dgvCustomers.Columns["TenKH"].Width = 165;
            dgvCustomers.Columns["Tier"].Width = 115;
            dgvCustomers.Columns["Phone"].Width = 110;
            dgvCustomers.Columns["OrdersCount"].Width = 80;
            dgvCustomers.Columns["TotalSpent"].Width = 135;
            dgvCustomers.Columns["LastOrder"].Width = 110;
            dgvCustomers.Columns["Address"].Width = 210;
        }

        private void SetupPurchasedItemsGrid()
        {
            dgvCustomerPurchasedItems.Columns.Clear();
            dgvCustomerPurchasedItems.Columns.Add("OrderCode", "Mã Hóa Đơn");
            dgvCustomerPurchasedItems.Columns.Add("Date", "Ngày Mua");
            dgvCustomerPurchasedItems.Columns.Add("SKU", "Mã Giày");
            dgvCustomerPurchasedItems.Columns.Add("ProdName", "Tên Mặt Hàng");
            dgvCustomerPurchasedItems.Columns.Add("Size", "Size");
            dgvCustomerPurchasedItems.Columns.Add("Color", "Màu Sắc");
            dgvCustomerPurchasedItems.Columns.Add("Qty", "Số Lượng");
            dgvCustomerPurchasedItems.Columns.Add("Price", "Đơn Giá Sau Giảm");
            dgvCustomerPurchasedItems.Columns.Add("Total", "Thành Tiền");

            dgvCustomerPurchasedItems.Columns["OrderCode"].Width = 125;
            dgvCustomerPurchasedItems.Columns["Date"].Width = 105;
            dgvCustomerPurchasedItems.Columns["SKU"].Width = 100;
            dgvCustomerPurchasedItems.Columns["ProdName"].Width = 215;
            dgvCustomerPurchasedItems.Columns["Size"].Width = 60;
            dgvCustomerPurchasedItems.Columns["Color"].Width = 85;
            dgvCustomerPurchasedItems.Columns["Qty"].Width = 80;
            dgvCustomerPurchasedItems.Columns["Price"].Width = 120;
            dgvCustomerPurchasedItems.Columns["Total"].Width = 130;
        }

        public void LoadCustomers()
        {
            dgvCustomers.Rows.Clear();
            var customers = DatabaseService.Instance.LayDanhSachKhachHangDaMua();
            string kw = txtSearchCust.Text.Trim();

            if (!string.IsNullOrEmpty(kw))
            {
                customers = customers.Where(k => k.TenKH.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                                 k.SoDienThoai.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                                 k.MaKH.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            }

            lblCustTitle.Text = $"Danh sách khách hàng đã phát sinh mua hàng (Yêu cầu 6) - {customers.Count} khách:";

            foreach (var k in customers)
            {
                var orders = DatabaseService.Instance.LayHoaDonCuaKhach(k.MaKH).Where(o => o.TrangThai != "Đã hủy").ToList();
                int orderCount = orders.Count;
                decimal totalSpent = orders.Sum(o => o.TongTienThanhToan);
                string tier = DatabaseService.Instance.XepHangKhachHang(totalSpent);
                string lastDate = orders.Count > 0 ? orders.Max(o => o.NgayBan).ToString("dd/MM/yyyy") : "—";

                dgvCustomers.Rows.Add(
                    k.MaKH,
                    k.TenKH,
                    tier,
                    k.SoDienThoai,
                    $"{orderCount} đơn",
                    totalSpent.ToString("N0", _culture) + " đ",
                    lastDate,
                    k.DiaChi
                );
            }

            if (dgvCustomers.Rows.Count > 0)
            {
                dgvCustomers.Rows[0].Selected = true;
                LoadCustomerItems();
            }
            else
            {
                dgvCustomerPurchasedItems.Rows.Clear();
                lblItemsTitle.Text = "Chi tiết mặt hàng: (Chưa có khách hàng nào)";
                lblSelectedCustSummary.Text = "";
            }
        }

        private void LoadCustomerItems()
        {
            if (dgvCustomers.SelectedRows.Count == 0) return;
            string custId = dgvCustomers.SelectedRows[0].Cells["MaKH"].Value?.ToString();
            string custName = dgvCustomers.SelectedRows[0].Cells["TenKH"].Value?.ToString();

            var orders = DatabaseService.Instance.LayHoaDonCuaKhach(custId).Where(o => o.TrangThai != "Đã hủy").ToList();
            var allItems = orders.Where(o => o.DanhSachChiTiet != null).SelectMany(o => o.DanhSachChiTiet).ToList();

            int totalShoes = allItems.Sum(i => i.SoLuong);
            decimal totalMoney = orders.Sum(o => o.TongTienThanhToan);
            var favSize = allItems.GroupBy(i => i.Size).OrderByDescending(g => g.Sum(x => x.SoLuong)).FirstOrDefault()?.Key;

            lblItemsTitle.Text = $"Mặt hàng khách [{custName}] đã mua ({totalShoes} đôi qua {orders.Count} đơn):";
            lblSelectedCustSummary.Text = favSize.HasValue
                ? $"Size hay đi: {favSize.Value} | Tổng: {totalShoes} đôi | {totalMoney:N0} đ"
                : $"Tổng: {totalShoes} đôi | {totalMoney:N0} đ";

            dgvCustomerPurchasedItems.Rows.Clear();
            foreach (var o in orders)
            {
                if (o.DanhSachChiTiet != null)
                {
                    foreach (var item in o.DanhSachChiTiet)
                    {
                        dgvCustomerPurchasedItems.Rows.Add(
                            o.MaHD,
                            o.NgayBan.ToString("dd/MM/yyyy"),
                            item.MaGiay,
                            item.TenGiay,
                            item.Size,
                            item.MauSac,
                            item.SoLuong,
                            item.DonGiaSauGiam.ToString("N0", _culture) + " đ",
                            item.ThanhTien.ToString("N0", _culture) + " đ"
                        );
                    }
                }
            }
        }

        private void btnShowAllItems_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count == 0) return;
            string custId = dgvCustomers.SelectedRows[0].Cells["MaKH"].Value?.ToString();
            string custName = dgvCustomers.SelectedRows[0].Cells["TenKH"].Value?.ToString();

            var allItems = DatabaseService.Instance.LayMatHangKhachDaMua(custId);
            if (allItems.Count == 0)
            {
                MessageBox.Show("Khách hàng này chưa có mặt hàng hợp lệ nào.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var topSizes = string.Join(", ", allItems.GroupBy(i => i.Size).OrderByDescending(g => g.Sum(x => x.SoLuong)).Select(g => $"Size {g.Key} ({g.Sum(x => x.SoLuong)} đôi)"));
            var topShoes = string.Join("\n- ", allItems.GroupBy(i => i.TenGiay).OrderByDescending(g => g.Sum(x => x.SoLuong)).Take(3).Select(g => $"{g.Key}: {g.Sum(x => x.SoLuong)} đôi"));
                                                                                                                                                                                                                                                                                                                                            
            MessageBox.Show(
                $"HỒ SƠ CHĂM SÓC KHÁCH HÀNG: {custName}" +
                $"• Tổng số lượng đã mua: {allItems.Sum(x => x.SoLuong)} đôi" +
                $"• Phân bố Size hay mua: {topSizes}" +
                $"• Các dòng giày ưa chuộng:\n- {topShoes}",
                "Gợi Ý Chăm Sóc & Chào Hàng",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
