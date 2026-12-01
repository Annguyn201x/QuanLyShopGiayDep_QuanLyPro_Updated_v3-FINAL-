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
    public partial class FormOrderCreate : Form
    {
        private List<ChiTietHoaDon> _orderItems = new List<ChiTietHoaDon>();
        private readonly CultureInfo _culture = new CultureInfo("vi-VN");
        private bool _manualBulkDiscount = false;
        private bool _isCurrentCustomerVip = false;

        private ComboBox _cmbPaymentMethod;
        private ComboBox _cmbPromotion;
        private ComboBox _cmbGiftItem;
        private Label _lblProfitPreview;
        private Label _lblCustomerTier;
        private decimal _directCashDiscount = 0;

        public FormOrderCreate(IEnumerable<ChiTietHoaDon> initialItems = null)
        {
            InitializeComponent();
            InitControls();
            if (initialItems != null)
            {
                foreach (var item in initialItems)
                {
                    if (item == null) continue;
                    var sp = DatabaseService.Instance.DanhSachGiay.FirstOrDefault(g => g.MaGiay == item.MaGiay);
                    _orderItems.Add(new ChiTietHoaDon(
                        txtOrderCode.Text.Trim(), item.MaGiay, item.TenGiay, item.Size,
                        item.MauSac, item.SoLuong, item.DonGia, item.TiLeGiamGia, sp?.GiaNhap ?? item.GiaNhapLucBan));
                }
                RefreshGridItems();
                UpdateOrderSummary();
            }
        }

        private void InitControls()
        {
            this.Text = "Lập Phiếu Bán Hàng Tại Quầy (POS Quản Lý)";
            lblTitle.Text = "LẬP PHIẾU BÁN HÀNG & XUẤT KHO";
            txtOrderCode.Text = "HD" + DateTime.Now.ToString("yyyyMMddHHmmss");
            txtOrderCode.ReadOnly = true;
            txtOrderCode.TabStop = false;
            dtpOrderDate.Value = DateTime.Now;

            // Phương thức thanh toán + Chọn sự kiện khuyến mãi / Voucher + Quà tặng
            _cmbPaymentMethod = new ComboBox
            {
                Location = new Point(txtNote.Left, txtNote.Bottom + 5),
                Size = new Size(145, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cmbPaymentMethod.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản (QR)", "Quẹt thẻ" });
            _cmbPaymentMethod.SelectedIndex = 0;
            grpOrderInfo.Controls.Add(_cmbPaymentMethod);

            _cmbPromotion = new ComboBox
            {
                Location = new Point(_cmbPaymentMethod.Right + 6, txtNote.Bottom + 5),
                Size = new Size(179, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cmbPromotion.Items.Add("-- Tự động (VIP / Mua nhiều) --");
            if (DatabaseService.Instance.DanhSachKhuyenMai != null)
            {
                foreach (var km in DatabaseService.Instance.DanhSachKhuyenMai.Where(k => k.DangKichHoat))
                    _cmbPromotion.Items.Add(km);
            }
            _cmbPromotion.SelectedIndex = 0;
            _cmbPromotion.SelectedIndexChanged += (s, e) =>
            {
                _manualBulkDiscount = false;
                UpdateOrderSummary();
            };
            grpOrderInfo.Controls.Add(_cmbPromotion);

            _lblCustomerTier = new Label
            {
                Location = new Point(txtCustPhone.Left, txtCustPhone.Bottom + 4),
                Size = new Size(260, 20),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(16, 185, 129),
                Text = "Hạng khách: Khách mới / Vãng lai"
            };
            grpCustomerInfo.Controls.Add(_lblCustomerTier);

            // Đặt ở khoảng trống bên dưới nút "Xóa dòng chọn" (thẳng hàng ngang với pnlSummary)
            int leftPanelX = btnRemoveItem.Left; // Thường là ~16px
            int topPanelY = pnlSummary.Top + 10;

            _lblProfitPreview = new Label
            {
                Location = new Point(leftPanelX, topPanelY),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(16, 185, 129),
                Text = "Lãi gộp đơn: 0 đ"
            };
            this.Controls.Add(_lblProfitPreview);

            var lblGift = new Label
            {
                Text = "Quà tặng kèm (Kho):",
                Location = new Point(leftPanelX, topPanelY + 32),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(2, 132, 199)
            };
            _cmbGiftItem = new ComboBox
            {
                Location = new Point(leftPanelX, topPanelY + 55),
                Size = new Size(340, 28),
                Font = new Font("Segoe UI", 9F),
                DropDownStyle = ComboBoxStyle.DropDown
            };
            _cmbGiftItem.Items.Add("-- Không kèm quà --");
            if (DatabaseService.Instance.DanhSachQuaTang == null || DatabaseService.Instance.DanhSachQuaTang.Count == 0)
            {
                DatabaseService.Instance.LoadKhoQuaTang();
            }
            foreach (var qt in DatabaseService.Instance.DanhSachQuaTang.Where(q => q.SoLuongTon > 0))
            {
                _cmbGiftItem.Items.Add(qt);
            }
            _cmbGiftItem.SelectedIndex = 0;
            this.Controls.Add(lblGift);
            this.Controls.Add(_cmbGiftItem);

            // Load Customers
            cmbCustomer.Items.Clear();
            cmbCustomer.Items.Add(new ComboBoxItem { Text = "-- Khách Vãng Lai / Tạo Mới --", Value = "" });
            foreach (var kh in DatabaseService.Instance.DanhSachKhachHang)
            {
                cmbCustomer.Items.Add(new ComboBoxItem { Text = $"{kh.TenKH} - {kh.SoDienThoai}", Value = kh.MaKH });
            }
            cmbCustomer.SelectedIndex = 0;
            txtCustPhone.Leave += (s, e) => LookupCustomerByPhone();

            LoadProductDropdown();

            UITheme.StyleGrid(dgvItems);
            dgvItems.Columns.Clear();
            dgvItems.Columns.Add("ColSKU", "Mã Giày");
            dgvItems.Columns.Add("ColName", "Tên Sản Phẩm");
            dgvItems.Columns.Add("ColSize", "Size");
            dgvItems.Columns.Add("ColColor", "Màu Sắc");
            dgvItems.Columns.Add("ColQuantity", "Số Lượng");
            dgvItems.Columns.Add("ColPrice", "Đơn Giá Gốc");
            dgvItems.Columns.Add("ColDiscount", "Giảm Mã (%)");
            dgvItems.Columns.Add("ColFinalPrice", "Giá Sau Giảm");
            dgvItems.Columns.Add("ColTotal", "Thành Tiền");

            dgvItems.Columns["ColSKU"].Width = 105;
            dgvItems.Columns["ColName"].Width = 195;
            dgvItems.Columns["ColSize"].Width = 60;
            dgvItems.Columns["ColColor"].Width = 85;
            dgvItems.Columns["ColQuantity"].Width = 80;
            dgvItems.Columns["ColPrice"].Width = 115;
            dgvItems.Columns["ColDiscount"].Width = 105;
            dgvItems.Columns["ColFinalPrice"].Width = 115;
            dgvItems.Columns["ColTotal"].Width = 135;

            UpdateOrderSummary();
            ApplyLightTheme();
        }

        private void LookupCustomerByPhone()
        {
            string phone = txtCustPhone.Text.Trim();
            if (string.IsNullOrEmpty(phone)) return;
            var kh = DatabaseService.Instance.DanhSachKhachHang.FirstOrDefault(k => k.SoDienThoai == phone);
            if (kh != null)
            {
                txtCustName.Text = kh.TenKH;
                txtCustAddress.Text = kh.DiaChi;
                for (int i = 0; i < cmbCustomer.Items.Count; i++)
                {
                    if (cmbCustomer.Items[i] is ComboBoxItem ci && ci.Value == kh.MaKH)
                    {
                        cmbCustomer.SelectedIndex = i;
                        break;
                    }
                }
                UpdateCustomerTierBadge(kh.MaKH);
            }
        }

        private void UpdateCustomerTierBadge(string maKH)
        {
            _isCurrentCustomerVip = false;
            if (string.IsNullOrEmpty(maKH))
            {
                _lblCustomerTier.Text = "Hạng khách: Khách mới / Vãng lai";
                _lblCustomerTier.ForeColor = Color.FromArgb(100, 116, 139);
                UpdateOrderSummary();
                return;
            }
            decimal spent = DatabaseService.Instance.LayHoaDonCuaKhach(maKH)
                .Where(h => h.TrangThai != "Đã hủy")
                .Sum(h => h.TongTienThanhToan);
            string tier = DatabaseService.Instance.XepHangKhachHang(spent);
            if (spent >= StoreSettingsStorage.Settings.VipSpendThreshold)
            {
                _isCurrentCustomerVip = true;
                _lblCustomerTier.Text = $"{tier} ({StoreSettingsStorage.Settings.VipDiscountPercent:0.#}% ưu đãi) • Đã mua: {spent:N0} đ";
            }
            else
            {
                _lblCustomerTier.Text = $"{tier} • Đã mua: {spent:N0} đ";
            }
            _lblCustomerTier.ForeColor = Color.FromArgb(16, 185, 129);
            UpdateOrderSummary();
        }

        private void ApplyLightTheme()
        {
            Color canvas = Color.FromArgb(248, 250, 252);
            Color surface = Color.White;
            Color ink = Color.FromArgb(15, 23, 42);
            Color muted = Color.FromArgb(71, 85, 105);
            BackColor = canvas;
            pnlHeader.BackColor = surface;
            pnlSummary.BackColor = surface;
            pnlSummary.BorderStyle = BorderStyle.FixedSingle;
            lblTitle.ForeColor = Color.FromArgb(2, 132, 199);
            foreach (var group in new[] { grpOrderInfo, grpCustomerInfo, grpAddItem })
            {
                group.BackColor = surface;
                group.ForeColor = Color.FromArgb(2, 132, 199);
            }
            foreach (Control control in new Control[] { txtOrderCode, txtNote, txtCustName, txtCustPhone, txtCustAddress, cmbCustomer, cmbProduct, numQuantity, numBulkDiscount, _cmbPaymentMethod, _cmbPromotion, _cmbGiftItem})
            {
                control.BackColor = surface;
                control.ForeColor = ink;
            }
            foreach (Control control in new Control[] { lblNote, lblDate, lblOrderCode, lblCustAddress, lblCustPhone, lblCustName, lblSelectCustomer, lblQuantity, lblProduct, lblBulkDiscountTitle, lblSubTotalTitle, lblTotalQtyTitle })
                control.ForeColor = muted;
            lblSubTotalVal.ForeColor = ink;
            lblTotalQtyVal.ForeColor = ink;
            lblBulkDiscount.ForeColor = muted;
            UITheme.StyleGrid(dgvItems);
        }

        private void LoadProductDropdown()
        {
            cmbProduct.Items.Clear();
            var products = DatabaseService.Instance.DanhSachGiay.Where(g => g.SoLuongTon > 0).ToList();
            foreach (var p in products)
            {
                string info = $"{p.MaGiay} | {p.TenGiay} (Size {p.Size} - {p.MauSac}) | Tồn: {p.SoLuongTon} | {p.GiaBan:N0}đ";
                if (p.TiLeGiamGia > 0)
                    info += $" [-{p.TiLeGiamGia}%]";
                cmbProduct.Items.Add(new ProductComboItem { Product = p, Display = info });
            }
            if (cmbProduct.Items.Count > 0) cmbProduct.SelectedIndex = 0;
        }

        private void cmbCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCustomer.SelectedItem is ComboBoxItem item && !string.IsNullOrEmpty(item.Value))
            {
                var kh = DatabaseService.Instance.DanhSachKhachHang.FirstOrDefault(k => k.MaKH == item.Value);
                if (kh != null)
                {
                    txtCustName.Text = kh.TenKH;
                    txtCustPhone.Text = kh.SoDienThoai;
                    txtCustAddress.Text = kh.DiaChi;
                    UpdateCustomerTierBadge(kh.MaKH);
                    return;
                }
            }
            txtCustName.Text = "";
            txtCustPhone.Text = "";
            txtCustAddress.Text = "";
            UpdateCustomerTierBadge(null);
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xuất bán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedItem = (ProductComboItem)cmbProduct.SelectedItem;
            var prod = selectedItem.Product;
            int qty = (int)numQuantity.Value;

            if (qty <= 0)
            {
                MessageBox.Show("Số lượng bán phải lớn hơn 0!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int currentInCart = _orderItems.Where(i => i.MaGiay == prod.MaGiay).Sum(i => i.SoLuong);
            if (currentInCart + qty > prod.SoLuongTon)
            {
                MessageBox.Show($"Sản phẩm '{prod.TenGiay}' chỉ còn tồn {prod.SoLuongTon} đôi trong kho (đã chọn {currentInCart} đôi trong phiếu)!", "Cảnh báo tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var existingInOrder = _orderItems.FirstOrDefault(i => i.MaGiay == prod.MaGiay);
            if (existingInOrder != null)
                existingInOrder.SoLuong += qty;
            else
                _orderItems.Add(new ChiTietHoaDon(txtOrderCode.Text.Trim(), prod.MaGiay, prod.TenGiay, prod.Size, prod.MauSac, qty, prod.GiaBan, prod.TiLeGiamGia, prod.GiaNhap));

            RefreshGridItems();
            UpdateOrderSummary();
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvItems.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng sản phẩm cần gỡ khỏi phiếu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int index = dgvItems.SelectedRows[0].Index;
            if (index >= 0 && index < _orderItems.Count)
            {
                _orderItems.RemoveAt(index);
                RefreshGridItems();
                UpdateOrderSummary();
            }
        }

        private void RefreshGridItems()
        {
            dgvItems.Rows.Clear();
            foreach (var item in _orderItems)
            {
                dgvItems.Rows.Add(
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

        private void numBulkDiscount_ValueChanged(object sender, EventArgs e)
        {
            if (numBulkDiscount.Focused) _manualBulkDiscount = true;
            UpdateOrderSummary();
        }

        private void UpdateOrderSummary()
        {
            int totalQty = _orderItems.Sum(x => x.SoLuong);
            decimal subTotal = _orderItems.Sum(x => x.ThanhTien);
            decimal totalCost = _orderItems.Sum(x => x.GiaNhapLucBan * x.SoLuong);

            _directCashDiscount = 0;
            var selectedPromo = _cmbPromotion?.SelectedItem as ChuongTrinhKhuyenMai;

            if (!_manualBulkDiscount)
            {
                var rules = StoreSettingsStorage.Settings;
                decimal qtyDiscount = 0;
                if (totalQty >= 10) qtyDiscount = rules.BulkDiscount10Pairs;
                else if (totalQty >= 5) qtyDiscount = rules.BulkDiscount5Pairs;
                else if (totalQty >= 3) qtyDiscount = rules.BulkDiscount3Pairs;

                decimal vipDiscount = _isCurrentCustomerVip ? rules.VipDiscountPercent : 0;
                decimal eventPctDiscount = 0;

                if (selectedPromo != null && subTotal >= selectedPromo.DonToiThieu)
                {
                    if (selectedPromo.LoaiApDung == "ToanDonPhanTram")
                        eventPctDiscount = selectedPromo.GiaTriGiam;
                    else if (selectedPromo.LoaiApDung == "ToanDonTienMat")
                        _directCashDiscount = selectedPromo.GiaTriGiam;

                    if (!string.IsNullOrWhiteSpace(selectedPromo.QuaTangKem) && _cmbGiftItem.SelectedIndex <= 0)
                    {
                        var matchGift = DatabaseService.Instance.DanhSachQuaTang
                            .FirstOrDefault(q => q.TenQua.Equals(selectedPromo.QuaTangKem, StringComparison.OrdinalIgnoreCase));
                        if (matchGift != null)
                            _cmbGiftItem.SelectedItem = matchGift;
                        else
                            _cmbGiftItem.Text = selectedPromo.QuaTangKem;
                    }
                }

                // Quy tắc chống lỗ: Không cộng dồn các mức %, chỉ lấy mức ưu đãi % cao nhất
                decimal bestPct = Math.Max(qtyDiscount, Math.Max(vipDiscount, eventPctDiscount));
                numBulkDiscount.Value = Math.Min(100, bestPct);
            }

            decimal pctAmount = Math.Round(subTotal * (numBulkDiscount.Value / 100), 0);
            decimal totalDiscountAmount = Math.Min(subTotal, pctAmount + _directCashDiscount);
            decimal finalTotal = Math.Max(0, subTotal - totalDiscountAmount);
            decimal estProfit = finalTotal - totalCost;

            lblTotalQtyVal.Text = $"{totalQty} đôi";
            lblSubTotalVal.Text = subTotal.ToString("N0", _culture) + " đ";
            lblBulkDiscountAmountVal.Text = "-" + totalDiscountAmount.ToString("N0", _culture) + " đ";
            lblFinalTotalVal.Text = finalTotal.ToString("N0", _culture) + " đ";
            _lblProfitPreview.Text = estProfit >= 0
                ? $"Lãi gộp đơn: {estProfit.ToString("N0", _culture)} đ"
                : $"CẢNH BÁO LỖ: {estProfit.ToString("N0", _culture)} đ";
            _lblProfitPreview.ForeColor = estProfit >= 0 ? Color.FromArgb(16, 185, 129) : Color.FromArgb(220, 38, 38);
        }

        private void btnSaveOrder_Click(object sender, EventArgs e)
        {
            if (_orderItems.Count == 0)
            {
                MessageBox.Show("Phiếu bán hàng phải có ít nhất 1 mặt hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedGiftName = (_cmbGiftItem.SelectedItem is QuaTangItem qtItem)
        ? qtItem.TenQua
        : (_cmbGiftItem.SelectedIndex == 0 ? "" : _cmbGiftItem.Text.Trim());

            string giftErr;
            if (!DatabaseService.Instance.TruKhoQuaTang(selectedGiftName, out giftErr))
            {
                MessageBox.Show(giftErr, "Hết quà tặng trong kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string custName = string.IsNullOrWhiteSpace(txtCustName.Text) ? "Khách vãng lai" : txtCustName.Text.Trim();
            string custPhone = txtCustPhone.Text.Trim();
            string custId = "";

            if (cmbCustomer.SelectedItem is ComboBoxItem item && !string.IsNullOrEmpty(item.Value))
                custId = item.Value;
            else if (!string.IsNullOrEmpty(custPhone))
            {
                var found = DatabaseService.Instance.DanhSachKhachHang.FirstOrDefault(k => k.SoDienThoai == custPhone);
                custId = found != null ? found.MaKH : "KH" + DateTime.Now.ToString("yyMMddHHmmss");
            }
            else
                custId = "KH" + DateTime.Now.ToString("yyMMddHHmmss");

            var selectedPromo = _cmbPromotion?.SelectedItem as ChuongTrinhKhuyenMai;
            string promoName = selectedPromo != null
                ? selectedPromo.TenChuongTrinh
                : (numBulkDiscount.Value > 0 ? $"Ưu đãi hóa đơn ({numBulkDiscount.Value:0.#}%)" : "");


            HoaDon hd = new HoaDon
            {
                MaHD = txtOrderCode.Text.Trim(),
                NgayBan = dtpOrderDate.Value,
                MaKH = custId,
                TenKH = custName,
                SoDienThoai = custPhone,
                TiLeGiamGiaMuaNhieu = numBulkDiscount.Value,
                TienGiamTrucTiep = _directCashDiscount,
                TenChuongTrinhKhuyenMai = promoName,
                QuaTangKem = selectedGiftName,
                PhuongThucThanhToan = _cmbPaymentMethod.SelectedItem?.ToString() ?? "Tiền mặt",
                TrangThai = "Đã thanh toán",
                GhiChu = txtNote.Text.Trim(),
                DanhSachChiTiet = new List<ChiTietHoaDon>(_orderItems)
            };

            hd.TinhLaiTongTien(false);

            if (hd.LoiNhuanRong < 0)
            {
                var warn = MessageBox.Show(
                    $"⚠️ CẢNH BÁO CHỐNG LỖ:\nĐơn hàng này đang có lợi nhuận âm ({hd.LoiNhuanRong:N0} đ) do giảm giá sâu hơn giá vốn.\nBạn có chắc chắn muốn chốt đơn không?",
                    "Xác nhận bán dưới giá vốn",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );
                if (warn != DialogResult.Yes) return;
            }

            string err;
            if (!DatabaseService.Instance.TaoHoaDon(hd, out err))
            {
                MessageBox.Show(err, "Lỗi lập hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (hd.PhuongThucThanhToan.Contains("QR") || hd.PhuongThucThanhToan.Contains("Chuyển khoản"))
            {
                InvoiceExportService.ShowDynamicQrDialog(hd, this);
            }
            else
            {
                MessageBox.Show($"Đã chốt phiếu bán hàng '{hd.MaHD}' và tự động trừ kho!\nThực thu: {hd.TongTienThanhToan:N0} đ | Lợi nhuận gộp: {hd.LoiNhuanRong:N0} đ", "Chốt đơn thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();

            
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }

    public class ProductComboItem
    {
        public GiayDep Product { get; set; }
        public string Display { get; set; }
        public override string ToString() => Display;
    }
}