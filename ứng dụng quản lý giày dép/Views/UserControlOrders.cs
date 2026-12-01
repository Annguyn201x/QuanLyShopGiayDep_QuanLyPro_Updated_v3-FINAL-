using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using ứng_dụng_quản_lý_giày_dép.Forms;
using ứng_dụng_quản_lý_giày_dép.Helpers;
using ứng_dụng_quản_lý_giày_dép.Models;
using ứng_dụng_quản_lý_giày_dép.Services;

namespace ứng_dụng_quản_lý_giày_dép.Views
{
    public class UserControlOrders : UserControl
    {
        private readonly CultureInfo _culture = new CultureInfo("vi-VN");
        private DataGridView dgvOrders;
        private DataGridView dgvOrderDetails;
        private Label lblDetailsTitle;
        private Label lblOrdersTitle;
        private TextBox txtSearchOrder;
        private ComboBox cmbOrderStatusFilter;
        private Button btnCreateOrder;
        private Button btnUpdateOrder;
        private Button btnReturnExchange;
        private Button btnShowQr;
        private Button btnExportInvoice;
        private Button btnViewInvoice;
        private Button btnDeleteOrder;

        public event EventHandler OrdersUpdated;

        public UserControlOrders()
        {
            InitializeComponent();
            LoadOrders();
        }

        private void InitializeComponent()
        {
            this.BackColor = UITheme.BgDark;
            this.Dock = DockStyle.Fill;
            this.Font = UITheme.FontRegular;

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 95, BackColor = UITheme.BgDark };

            var lblHeader = new Label
            {
                Text = "🧾 QUẢN LÝ BÁN HÀNG, ĐỔI TRẢ, THANH TOÁN QR & HÓA ĐƠN (YÊU CẦU 3)",
                Font = UITheme.FontHeading,
                ForeColor = UITheme.TextWhite,
                Location = new Point(10, 10),
                AutoSize = true
            };

            var pnlToolbar = new Panel { Location = new Point(10, 45), Size = new Size(1060, 42) };

            btnCreateOrder = new Button { Text = "➕ Lập Phiếu", Size = new Size(112, 36), Location = new Point(0, 0) };
            UITheme.StyleButton(btnCreateOrder, UITheme.PrimaryAccent, Color.White);
            btnCreateOrder.Click += btnCreateOrder_Click;

            btnUpdateOrder = new Button { Text = "✏️ Cập Nhật", Size = new Size(105, 36), Location = new Point(117, 0) };
            UITheme.StyleButton(btnUpdateOrder, Color.FromArgb(245, 158, 11), Color.White);
            btnUpdateOrder.Click += btnUpdateOrder_Click;

            btnReturnExchange = new Button { Text = "🔁 Đổi / Trả", Size = new Size(105, 36), Location = new Point(227, 0) };
            UITheme.StyleButton(btnReturnExchange, Color.FromArgb(139, 92, 246), Color.White);
            btnReturnExchange.Click += btnReturnExchange_Click;

            btnShowQr = new Button { Text = "📱 QR Bill", Size = new Size(92, 36), Location = new Point(337, 0) };
            UITheme.StyleButton(btnShowQr, Color.FromArgb(2, 132, 199), Color.White);
            btnShowQr.Click += (s, e) =>
            {
                var order = GetSelectedOrder();
                if (order == null) return;
                InvoiceExportService.ShowDynamicQrDialog(order, this);
            };

            btnExportInvoice = new Button { Text = "📊 Excel", Size = new Size(88, 36), Location = new Point(434, 0) };
            UITheme.StyleButton(btnExportInvoice, Color.FromArgb(16, 185, 129), Color.White);
            btnExportInvoice.Click += btnExportInvoice_Click;

            btnViewInvoice = new Button { Text = "🖨️ Phiếu In", Size = new Size(95, 36), Location = new Point(527, 0) };
            UITheme.StyleButton(btnViewInvoice, UITheme.SecondaryDark, Color.White);
            btnViewInvoice.Click += btnViewInvoice_Click;

            btnDeleteOrder = new Button { Text = "🗑️ Xóa", Size = new Size(76, 36), Location = new Point(627, 0) };
            UITheme.StyleButton(btnDeleteOrder, UITheme.DangerRed, Color.White);
            btnDeleteOrder.Click += btnDeleteOrder_Click;

            cmbOrderStatusFilter = new ComboBox { Location = new Point(710, 5), Size = new Size(135, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            UITheme.StyleComboBox(cmbOrderStatusFilter);
            cmbOrderStatusFilter.Items.AddRange(new object[] { "Tất cả trạng thái", "Đã thanh toán", "Chờ xử lý", "Đã hủy" });
            cmbOrderStatusFilter.SelectedIndex = 0;
            cmbOrderStatusFilter.SelectedIndexChanged += (s, e) => LoadOrders();

            txtSearchOrder = new TextBox { Location = new Point(850, 5), Size = new Size(170, 28) };
            UITheme.StyleSearchBox(txtSearchOrder);
            txtSearchOrder.TextChanged += (s, e) => LoadOrders();

            pnlToolbar.Controls.AddRange(new Control[] { btnCreateOrder, btnUpdateOrder, btnReturnExchange, btnShowQr, btnExportInvoice, btnViewInvoice, btnDeleteOrder, cmbOrderStatusFilter, txtSearchOrder });
            pnlTop.Controls.AddRange(new Control[] { lblHeader, pnlToolbar });

            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 245,
                BackColor = Color.FromArgb(203, 213, 225)
            };

            var pnlOrderGrid = new Panel { Dock = DockStyle.Fill, BackColor = UITheme.BgDark, Padding = new Padding(10, 5, 10, 5) };
            lblOrdersTitle = new Label { Text = "Danh sách hóa đơn bán hàng:", Dock = DockStyle.Top, Height = 25, ForeColor = UITheme.TextMuted, Font = UITheme.FontBold };
            dgvOrders = new DataGridView { Dock = DockStyle.Fill };
            UITheme.StyleGrid(dgvOrders);
            SetupOrdersGrid();
            dgvOrders.SelectionChanged += (s, e) => LoadSelectedOrderDetails();
            pnlOrderGrid.Controls.Add(dgvOrders);
            pnlOrderGrid.Controls.Add(lblOrdersTitle);
            split.Panel1.Controls.Add(pnlOrderGrid);

            var pnlDetailGrid = new Panel { Dock = DockStyle.Fill, BackColor = UITheme.BgDark, Padding = new Padding(10, 5, 10, 5) };
            lblDetailsTitle = new Label { Text = "Chi tiết mặt hàng trong hóa đơn:", Dock = DockStyle.Top, Height = 25, ForeColor = UITheme.TextMuted, Font = UITheme.FontBold };
            dgvOrderDetails = new DataGridView { Dock = DockStyle.Fill };
            UITheme.StyleGrid(dgvOrderDetails);
            SetupOrderDetailsGrid();
            pnlDetailGrid.Controls.Add(dgvOrderDetails);
            pnlDetailGrid.Controls.Add(lblDetailsTitle);
            split.Panel2.Controls.Add(pnlDetailGrid);

            this.Controls.Add(split);
            this.Controls.Add(pnlTop);
        }

        private void SetupOrdersGrid()
        {
            dgvOrders.Columns.Clear();
            dgvOrders.Columns.Add("ColOrderCode", "Mã Hóa Đơn");
            dgvOrders.Columns.Add("ColDate", "Ngày Bán");
            dgvOrders.Columns.Add("ColCustName", "Khách Hàng");
            dgvOrders.Columns.Add("ColCustPhone", "Số Điện Thoại");
            dgvOrders.Columns.Add("ColQty", "Tổng Đôi");
            dgvOrders.Columns.Add("ColPromo", "Ưu Đãi / Quà");
            dgvOrders.Columns.Add("ColTotal", "Thực Thu");
            dgvOrders.Columns.Add("ColProfit", "Lợi Nhuận");
            dgvOrders.Columns.Add("ColStatus", "Trạng Thái");
            dgvOrders.Columns.Add("ColNote", "Ghi Chú");

            dgvOrders.Columns["ColOrderCode"].Width = 120;
            dgvOrders.Columns["ColDate"].Width = 120;
            dgvOrders.Columns["ColCustName"].Width = 135;
            dgvOrders.Columns["ColCustPhone"].Width = 100;
            dgvOrders.Columns["ColQty"].Width = 70;
            dgvOrders.Columns["ColPromo"].Width = 140;
            dgvOrders.Columns["ColTotal"].Width = 110;
            dgvOrders.Columns["ColProfit"].Width = 105;
            dgvOrders.Columns["ColStatus"].Width = 105;
            dgvOrders.Columns["ColNote"].Width = 145;
        }

        private void SetupOrderDetailsGrid()
        {
            dgvOrderDetails.Columns.Clear();
            dgvOrderDetails.Columns.Add("ColSKU", "Mã Giày");
            dgvOrderDetails.Columns.Add("ColName", "Tên Giày Dép");
            dgvOrderDetails.Columns.Add("ColSize", "Size");
            dgvOrderDetails.Columns.Add("ColColor", "Màu Sắc");
            dgvOrderDetails.Columns.Add("ColQuantity", "Số Lượng");
            dgvOrderDetails.Columns.Add("ColPrice", "Đơn Giá Gốc");
            dgvOrderDetails.Columns.Add("ColDiscount", "Giảm Mã (%)");
            dgvOrderDetails.Columns.Add("ColFinalPrice", "Giá Sau Giảm");
            dgvOrderDetails.Columns.Add("ColTotal", "Thành Tiền");

            dgvOrderDetails.Columns["ColSKU"].Width = 110;
            dgvOrderDetails.Columns["ColName"].Width = 220;
            dgvOrderDetails.Columns["ColSize"].Width = 70;
            dgvOrderDetails.Columns["ColColor"].Width = 90;
            dgvOrderDetails.Columns["ColQuantity"].Width = 85;
            dgvOrderDetails.Columns["ColPrice"].Width = 120;
            dgvOrderDetails.Columns["ColDiscount"].Width = 100;
            dgvOrderDetails.Columns["ColFinalPrice"].Width = 120;
            dgvOrderDetails.Columns["ColTotal"].Width = 140;
        }

        public void LoadOrders()
        {
            dgvOrders.Rows.Clear();
            var orders = DatabaseService.Instance.DanhSachHoaDon.OrderByDescending(o => o.NgayBan).AsQueryable();

            if (cmbOrderStatusFilter != null && cmbOrderStatusFilter.SelectedIndex > 0)
            {
                string st = cmbOrderStatusFilter.SelectedItem.ToString();
                orders = orders.Where(o => (o.TrangThai ?? "Đã thanh toán").Equals(st, StringComparison.OrdinalIgnoreCase));
            }

            string kw = txtSearchOrder.Text.Trim();
            if (!string.IsNullOrEmpty(kw))
            {
                orders = orders.Where(o => o.MaHD.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                           o.TenKH.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                           o.SoDienThoai.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            var list = orders.ToList();
            decimal totalRev = list.Where(x => x.TrangThai != "Đã hủy").Sum(x => x.TongTienThanhToan);
            lblOrdersTitle.Text = $"Danh sách hóa đơn ({list.Count} đơn) • Tổng thực thu nhóm này: {totalRev.ToString("N0", _culture)} đ";

            foreach (var o in list)
            {
                string promoText = !string.IsNullOrWhiteSpace(o.TenChuongTrinhKhuyenMai)
                    ? o.TenChuongTrinhKhuyenMai
                    : (o.TiLeGiamGiaMuaNhieu > 0 ? $"Giảm {o.TiLeGiamGiaMuaNhieu}%" : "—");
                if (!string.IsNullOrWhiteSpace(o.QuaTangKem))
                    promoText += $" + 🎁";

                dgvOrders.Rows.Add(
                    o.MaHD,
                    o.NgayBan.ToString("dd/MM/yyyy HH:mm"),
                    o.TenKH,
                    o.SoDienThoai,
                    $"{o.TongSoLuongSanPhan} đôi",
                    promoText,
                    o.TongTienThanhToan.ToString("N0", _culture) + " đ",
                    o.LoiNhuanRong.ToString("N0", _culture) + " đ",
                    o.TrangThai ?? "Đã thanh toán",
                    o.GhiChu
                );
            }

            if (dgvOrders.Rows.Count > 0)
            {
                dgvOrders.Rows[0].Selected = true;
                LoadSelectedOrderDetails();
            }
            else
            {
                dgvOrderDetails.Rows.Clear();
                lblDetailsTitle.Text = "Chi tiết mặt hàng: (Không có dữ liệu)";
            }
        }

        private void LoadSelectedOrderDetails()
        {
            if (dgvOrders.SelectedRows.Count == 0) return;
            string orderCode = dgvOrders.SelectedRows[0].Cells["ColOrderCode"].Value?.ToString();

            var order = DatabaseService.Instance.DanhSachHoaDon.FirstOrDefault(h => h.MaHD == orderCode);
            if (order == null) return;

            string giftNote = string.IsNullOrWhiteSpace(order.QuaTangKem) ? "" : $" | 🎁 {order.QuaTangKem}";
            lblDetailsTitle.Text = $"Chi tiết hóa đơn [{order.MaHD}] - Khách: {order.TenKH} ({order.PhuongThucThanhToan ?? "Tiền mặt"}){giftNote}:";

            dgvOrderDetails.Rows.Clear();
            if (order.DanhSachChiTiet != null)
            {
                foreach (var item in order.DanhSachChiTiet)
                {
                    dgvOrderDetails.Rows.Add(
                        item.MaGiay,
                        item.TenGiay,
                        item.Size,
                        item.MauSac,
                        item.SoLuong,
                        item.DonGia.ToString("N0", _culture) + " đ",
                        item.TiLeGiamGia > 0 ? $"{item.TiLeGiamGia}%" : "0%",
                        item.DonGiaSauGiam.ToString("N0", _culture) + " đ",
                        item.ThanhTien.ToString("N0", _culture) + " đ"
                    );
                }
            }
        }

        private HoaDon GetSelectedOrder()
        {
            if (dgvOrders.SelectedRows.Count == 0) return null;
            string code = dgvOrders.SelectedRows[0].Cells["ColOrderCode"].Value?.ToString();
            return DatabaseService.Instance.DanhSachHoaDon.FirstOrDefault(h => h.MaHD == code);
        }

        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            using (var dlg = new FormOrderCreate())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    LoadOrders();
                    OrdersUpdated?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        // Nghiệp vụ Đổi Size / Đổi Mẫu / Trả Hàng Hoàn Tiền
        private void btnReturnExchange_Click(object sender, EventArgs e)
        {
            var order = GetSelectedOrder();
            if (order == null || order.DanhSachChiTiet == null || order.DanhSachChiTiet.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn 1 hóa đơn hợp lệ cần xử lý đổi/trả hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (order.TrangThai == "Đã hủy")
            {
                MessageBox.Show("Hóa đơn đã hủy không thể thực hiện đổi/trả!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var dlg = new Form
            {
                Text = $"Xử Lý Đổi Size / Trả Hàng - Hóa Đơn [{order.MaHD}]",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ClientSize = new Size(490, 355),
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9.5F)
            })
            {
                var lblOld = new Label { Text = "1. Chọn sản phẩm khách mang đổi / trả:", Location = new Point(20, 16), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
                var cmbOldItem = new ComboBox { Location = new Point(20, 38), Size = new Size(445, 28), DropDownStyle = ComboBoxStyle.DropDownList };
                foreach (var ct in order.DanhSachChiTiet)
                {
                    cmbOldItem.Items.Add(new ComboBoxItem
                    {
                        Text = $"{ct.MaGiay} | {ct.TenGiay} (Size {ct.Size} - {ct.MauSac}) • Đã mua: {ct.SoLuong} đôi",
                        Value = ct.MaGiay
                    });
                }
                cmbOldItem.SelectedIndex = 0;

                var lblQty = new Label { Text = "Số lượng đổi/trả:", Location = new Point(20, 76), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
                var numQty = new NumericUpDown { Location = new Point(150, 72), Size = new Size(90, 28), Minimum = 1, Maximum = 100, Value = 1 };

                var lblNew = new Label { Text = "2. Chọn mẫu / Size mới đổi sang (Để trống nếu khách Trả hàng hoàn tiền):", Location = new Point(20, 112), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
                var cmbNewItem = new ComboBox { Location = new Point(20, 134), Size = new Size(445, 28), DropDownStyle = ComboBoxStyle.DropDownList };
                cmbNewItem.Items.Add(new ComboBoxItem { Text = "-- KHÔNG ĐỔI MẪU (Trả hàng nhập lại kho & hoàn tiền) --", Value = "" });
                foreach (var g in DatabaseService.Instance.DanhSachGiay.Where(x => x.SoLuongTon > 0))
                {
                    cmbNewItem.Items.Add(new ComboBoxItem
                    {
                        Text = $"{g.MaGiay} | {g.TenGiay} (Size {g.Size} - {g.MauSac}) | Tồn: {g.SoLuongTon} | {g.GiaSauGiam:N0}đ",
                        Value = g.MaGiay
                    });
                }
                cmbNewItem.SelectedIndex = 0;

                var lblReason = new Label { Text = "Lý do đổi / trả:", Location = new Point(20, 174), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
                var txtReason = new TextBox { Location = new Point(20, 196), Size = new Size(445, 28), Text = "Khách đổi size vừa chân hơn" };

                var lblPolicy = new Label
                {
                    Text = $"* Chính sách cửa hàng: {StoreSettingsStorage.Settings.InvoiceFooterNote}",
                    Location = new Point(20, 232),
                    Size = new Size(445, 36),
                    Font = new Font("Segoe UI", 8.3F, FontStyle.Italic),
                    ForeColor = Color.FromArgb(100, 116, 139)
                };

                var btnConfirm = new Button
                {
                    Text = "✓ Xác Nhận Đổi / Trả & Cập Nhật Kho",
                    Location = new Point(195, 286),
                    Size = new Size(270, 40),
                    BackColor = Color.FromArgb(139, 92, 246),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
                };
                btnConfirm.FlatAppearance.BorderSize = 0;

                btnConfirm.Click += (s, ev) =>
                {
                    string oldSku = ((ComboBoxItem)cmbOldItem.SelectedItem).Value;
                    string newSku = ((ComboBoxItem)cmbNewItem.SelectedItem).Value;
                    decimal diff;
                    string err;
                    if (DatabaseService.Instance.XuLyDoiTraHang(order.MaHD, oldSku, (int)numQty.Value, newSku, txtReason.Text.Trim(), out diff, out err))
                    {
                        string msgDiff = diff > 0
                            ? $"Khách cần thanh toán thêm chênh lệch: +{diff:N0} đ"
                            : (diff < 0 ? $"Cửa hàng hoàn lại tiền cho khách: {Math.Abs(diff):N0} đ" : "Đổi ngang giá (Chênh lệch: 0 đ)");
                        MessageBox.Show($"Đã xử lý đổi/trả hàng thành công và cập nhật tồn kho!\n\n{msgDiff}", "Hoàn tất đổi/trả", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dlg.DialogResult = DialogResult.OK;
                        dlg.Close();
                    }
                    else
                    {
                        MessageBox.Show(err, "Không thể đổi/trả", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                dlg.Controls.AddRange(new Control[] { lblOld, cmbOldItem, lblQty, numQty, lblNew, cmbNewItem, lblReason, txtReason, lblPolicy, btnConfirm });
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    LoadOrders();
                    OrdersUpdated?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        private void btnUpdateOrder_Click(object sender, EventArgs e)
        {
            var order = GetSelectedOrder();
            if (order == null)
            {
                MessageBox.Show("Vui lòng chọn 1 hóa đơn cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dlg = new Form
            {
                Text = $"Cập Nhật Hóa Đơn [{order.MaHD}]",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ClientSize = new Size(440, 320),
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9.5F)
            })
            {
                var lblInfo = new Label { Text = $"Khách hàng: {order.TenKH} ({order.SoDienThoai})\nNếu chuyển sang 'Đã hủy', tồn kho sẽ tự động hoàn lại.", Location = new Point(20, 16), Size = new Size(400, 42), ForeColor = Color.FromArgb(71, 85, 105) };
                var lblSt = new Label { Text = "Trạng thái đơn hàng:", Location = new Point(20, 68), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
                var cmbSt = new ComboBox { Location = new Point(20, 90), Size = new Size(395, 28), DropDownStyle = ComboBoxStyle.DropDownList };
                cmbSt.Items.AddRange(new object[] { "Đã thanh toán", "Chờ xử lý", "Đã hủy" });
                cmbSt.SelectedItem = order.TrangThai ?? "Đã thanh toán";

                var lblPm = new Label { Text = "Phương thức thanh toán:", Location = new Point(20, 126), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
                var cmbPm = new ComboBox { Location = new Point(20, 148), Size = new Size(190, 28), DropDownStyle = ComboBoxStyle.DropDownList };
                cmbPm.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản (QR)", "Quẹt thẻ" });
                cmbPm.SelectedItem = order.PhuongThucThanhToan ?? "Tiền mặt";
                if (cmbPm.SelectedIndex < 0) cmbPm.SelectedIndex = 0;

                var lblDisc = new Label { Text = "Chiết khấu đơn (%):", Location = new Point(225, 126), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
                var numDisc = new NumericUpDown { Location = new Point(225, 148), Size = new Size(190, 28), Maximum = 100, Value = Math.Min(100, Math.Max(0, order.TiLeGiamGiaMuaNhieu)) };

                var lblNote = new Label { Text = "Ghi chú quản lý:", Location = new Point(20, 186), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
                var txtNote = new TextBox { Location = new Point(20, 208), Size = new Size(395, 28), Text = order.GhiChu ?? "" };

                var btnSave = new Button { Text = "💾 Lưu Cập Nhật", Location = new Point(200, 260), Size = new Size(130, 36), BackColor = Color.FromArgb(14, 165, 233), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
                btnSave.FlatAppearance.BorderSize = 0;
                var btnCancel = new Button { Text = "Đóng", Location = new Point(338, 260), Size = new Size(77, 36), DialogResult = DialogResult.Cancel, BackColor = Color.FromArgb(226, 232, 240), FlatStyle = FlatStyle.Flat };
                btnCancel.FlatAppearance.BorderSize = 0;

                btnSave.Click += (s, ev) =>
                {
                    string err;
                    if (DatabaseService.Instance.CapNhatHoaDon(
                        order.MaHD,
                        cmbSt.SelectedItem.ToString(),
                        cmbPm.SelectedItem.ToString(),
                        numDisc.Value,
                        txtNote.Text.Trim(),
                        out err))
                    {
                        dlg.DialogResult = DialogResult.OK;
                        dlg.Close();
                    }
                    else
                    {
                        MessageBox.Show(err, "Lỗi cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                dlg.Controls.AddRange(new Control[] { lblInfo, lblSt, cmbSt, lblPm, cmbPm, lblDisc, numDisc, lblNote, txtNote, btnSave, btnCancel });
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    MessageBox.Show("Đã cập nhật thông tin hóa đơn và đồng bộ tồn kho!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadOrders();
                    OrdersUpdated?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        private void btnExportInvoice_Click(object sender, EventArgs e)
        {
            var order = GetSelectedOrder();
            if (order == null)
            {
                MessageBox.Show("Vui lòng chọn 1 đơn hàng cần xuất hóa đơn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            InvoiceExportService.ExportAndOpenInvoice(order, this);
        }

        private void btnViewInvoice_Click(object sender, EventArgs e)
        {
            var order = GetSelectedOrder();
            if (order == null)
            {
                MessageBox.Show("Vui lòng chọn 1 đơn hàng để xem phiếu in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string receipt = InvoiceExportService.GenerateInvoiceText(order);
            MessageBox.Show(receipt, $"Phiếu Hóa Đơn - {order.MaHD}", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDeleteOrder_Click(object sender, EventArgs e)
        {
            var order = GetSelectedOrder();
            if (order == null)
            {
                MessageBox.Show("Vui lòng chọn 1 đơn hàng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn XÓA VĨNH VIỄN đơn hàng [{order.MaHD}] không?\n(Nếu đơn chưa hủy, tồn kho sẽ tự động hoàn trả. Nếu chỉ muốn hủy giữ lịch sử, hãy dùng nút 'Cập Nhật' -> 'Đã hủy')",
                "Xác nhận xóa hóa đơn",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                string err;
                if (DatabaseService.Instance.XoaHoaDon(order.MaHD, out err))
                {
                    MessageBox.Show("Đã xóa đơn hàng và hoàn trả tồn kho!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadOrders();
                    OrdersUpdated?.Invoke(this, EventArgs.Empty);
                }
                else
                {
                    MessageBox.Show(err, "Lỗi xóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}