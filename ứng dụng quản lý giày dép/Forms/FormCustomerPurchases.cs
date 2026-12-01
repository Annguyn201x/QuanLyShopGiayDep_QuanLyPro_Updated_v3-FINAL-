using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using ứng_dụng_quản_lý_giày_dép.Helpers;
using ứng_dụng_quản_lý_giày_dép.Models;
using ứng_dụng_quản_lý_giày_dép.Services;

namespace ứng_dụng_quản_lý_giày_dép.Forms
{
    public partial class FormCustomerPurchases : Form
    {
        private readonly CultureInfo _culture = new CultureInfo("vi-VN");
        private string _selectedCustomerId;

        public FormCustomerPurchases(string initialCustomerId = null)
        {
            InitializeComponent();
            _selectedCustomerId = initialCustomerId;
            InitControls();
        }

        private void InitControls()
        {
            this.Text = "Lịch Sử Mua Hàng Của Khách Hàng";
            lblTitle.Text = "🛍️ CHI TIẾT MẶT HÀNG KHÁCH HÀNG ĐÃ MUA";

            UITheme.StyleGrid(dgvOrders);
            UITheme.StyleGrid(dgvItems);

            // Columns for Orders
            dgvOrders.Columns.Clear();
            dgvOrders.Columns.Add("ColOrderCode", "Mã Hóa Đơn");
            dgvOrders.Columns.Add("ColDate", "Ngày Mua");
            dgvOrders.Columns.Add("ColQty", "Tổng Đôi");
            dgvOrders.Columns.Add("ColDiscount", "Giảm Giá Đơn");
            dgvOrders.Columns.Add("ColTotal", "Tổng Tiền");
            dgvOrders.Columns.Add("ColNote", "Ghi Chú");

            dgvOrders.Columns["ColOrderCode"].Width = 140;
            dgvOrders.Columns["ColDate"].Width = 140;
            dgvOrders.Columns["ColQty"].Width = 90;
            dgvOrders.Columns["ColDiscount"].Width = 110;
            dgvOrders.Columns["ColTotal"].Width = 140;
            dgvOrders.Columns["ColNote"].Width = 180;

            // Columns for Order Items
            dgvItems.Columns.Clear();
            dgvItems.Columns.Add("ColSKU", "Mã Giày");
            dgvItems.Columns.Add("ColName", "Tên Giày Dép");
            dgvItems.Columns.Add("ColSize", "Size");
            dgvItems.Columns.Add("ColColor", "Màu Sắc");
            dgvItems.Columns.Add("ColQuantity", "Số Lượng");
            dgvItems.Columns.Add("ColPrice", "Đơn Giá Gốc");
            dgvItems.Columns.Add("ColItemDiscount", "Giảm Mã (%)");
            dgvItems.Columns.Add("ColFinalPrice", "Giá Sau Giảm");
            dgvItems.Columns.Add("ColTotal", "Thành Tiền");

            dgvItems.Columns["ColSKU"].Width = 110;
            dgvItems.Columns["ColName"].Width = 200;
            dgvItems.Columns["ColSize"].Width = 65;
            dgvItems.Columns["ColColor"].Width = 85;
            dgvItems.Columns["ColQuantity"].Width = 85;
            dgvItems.Columns["ColPrice"].Width = 120;
            dgvItems.Columns["ColItemDiscount"].Width = 100;
            dgvItems.Columns["ColFinalPrice"].Width = 120;
            dgvItems.Columns["ColTotal"].Width = 130;

            // Load Customer list
            cmbCustomer.Items.Clear();
            var customersWhoBought = DatabaseService.Instance.LayDanhSachKhachHangDaMua();
            foreach (var kh in customersWhoBought)
            {
                cmbCustomer.Items.Add(new ComboBoxItem { Text = $"{kh.TenKH} ({kh.SoDienThoai}) - Mã: {kh.MaKH}", Value = kh.MaKH });
            }

            if (cmbCustomer.Items.Count > 0)
            {
                if (!string.IsNullOrEmpty(_selectedCustomerId))
                {
                    for (int i = 0; i < cmbCustomer.Items.Count; i++)
                    {
                        if (((ComboBoxItem)cmbCustomer.Items[i]).Value == _selectedCustomerId)
                        {
                            cmbCustomer.SelectedIndex = i;
                            return;
                        }
                    }
                }
                cmbCustomer.SelectedIndex = 0;
            }
            else
            {
                lblCustomerInfo.Text = "Chưa có khách hàng nào thực hiện giao dịch mua hàng.";
            }
        }

        private void cmbCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCustomer.SelectedItem is ComboBoxItem item && !string.IsNullOrEmpty(item.Value))
            {
                _selectedCustomerId = item.Value;
                LoadCustomerPurchases();
            }
        }

        private void LoadCustomerPurchases()
        {
            var kh = DatabaseService.Instance.DanhSachKhachHang.FirstOrDefault(k => k.MaKH == _selectedCustomerId);
            var orders = DatabaseService.Instance.LayHoaDonCuaKhach(_selectedCustomerId);

            if (kh != null)
            {
                int totalOrders = orders.Count;
                int totalShoes = orders.Sum(o => o.TongSoLuongSanPhan);
                decimal totalSpent = orders.Sum(o => o.TongTienThanhToan);

                lblCustomerInfo.Text = $"Khách hàng: {kh.TenKH} | SĐT: {kh.SoDienThoai} | Đ/C: {kh.DiaChi}\n" +
                                       $"Tổng đơn đã mua: {totalOrders} đơn | Tổng số lượng: {totalShoes} đôi | Tổng tiền đã mua: {totalSpent:N0} đ";
            }

            dgvOrders.Rows.Clear();
            dgvItems.Rows.Clear();

            foreach (var o in orders)
            {
                dgvOrders.Rows.Add(
                    o.MaHD,
                    o.NgayBan.ToString("dd/MM/yyyy HH:mm"),
                    $"{o.TongSoLuongSanPhan} đôi",
                    o.TiLeGiamGiaMuaNhieu > 0 ? $"{o.TiLeGiamGiaMuaNhieu}% ({o.TienGiamMuaNhieu:N0} đ)" : "0 đ",
                    o.TongTienThanhToan.ToString("N0", _culture) + " đ",
                    o.GhiChu
                );
            }

            if (dgvOrders.Rows.Count > 0)
            {
                dgvOrders.Rows[0].Selected = true;
                ShowOrderItems(orders[0]);
            }
            else
            {
                lblItemsTitle.Text = "Danh sách mặt hàng đã mua: (Không có dữ liệu)";
            }
        }

        private void dgvOrders_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count > 0)
            {
                string orderId = dgvOrders.SelectedRows[0].Cells["ColOrderCode"].Value?.ToString();
                var order = DatabaseService.Instance.DanhSachHoaDon.FirstOrDefault(h => h.MaHD == orderId);
                if (order != null)
                {
                    ShowOrderItems(order);
                }
            }
        }

        private void ShowOrderItems(HoaDon order)
        {
            lblItemsTitle.Text = $"Danh sách mặt hàng của hóa đơn [{order.MaHD}] - Ngày {order.NgayBan:dd/MM/yyyy}:";
            dgvItems.Rows.Clear();
            if (order.DanhSachChiTiet != null)
            {
                foreach (var item in order.DanhSachChiTiet)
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
        }

        private void btnShowAllItems_Click(object sender, EventArgs e)
        {
            // Hiển thị tất cả mặt hàng khách này đã từng mua qua mọi đơn hàng
            var allItems = DatabaseService.Instance.LayMatHangKhachDaMua(_selectedCustomerId);
            lblItemsTitle.Text = $"Tất cả các mặt hàng khách đã mua từ trước đến nay (Tổng: {allItems.Sum(x => x.SoLuong)} đôi):";
            dgvItems.Rows.Clear();
            foreach (var item in allItems)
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
