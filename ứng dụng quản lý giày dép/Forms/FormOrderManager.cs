using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using ứng_dụng_quản_lý_giày_dép.Helpers;
using ứng_dụng_quản_lý_giày_dép.Models;
using ứng_dụng_quản_lý_giày_dép.Services;

namespace ứng_dụng_quản_lý_giày_dép.Forms
{
    public partial class FormOrderManager : Form
    {
        private readonly CultureInfo _culture = new CultureInfo("vi-VN");

        public FormOrderManager()
        {
            InitializeComponent();
            InitControls();
            LoadOrders();
        }

        private void InitControls()
        {
            this.Text = "Quản Lý Bán Hàng & Hóa Đơn";
            lblTitle.Text = "🛒 QUẢN LÝ BÁN HÀNG & HÓA ĐƠN";

            UITheme.StyleGrid(dgvOrders);
            UITheme.StyleGrid(dgvOrderDetails);

            // Columns for Orders
            dgvOrders.Columns.Clear();
            dgvOrders.Columns.Add("ColOrderCode", "Mã Hóa Đơn");
            dgvOrders.Columns.Add("ColDate", "Ngày Bán");
            dgvOrders.Columns.Add("ColCustName", "Khách Hàng");
            dgvOrders.Columns.Add("ColCustPhone", "Số Điện Thoại");
            dgvOrders.Columns.Add("ColQty", "Tổng Đôi");
            dgvOrders.Columns.Add("ColBulkDiscount", "Giảm Giá Đơn");
            dgvOrders.Columns.Add("ColTotal", "Tổng Tiền");
            dgvOrders.Columns.Add("ColNote", "Ghi Chú");

            dgvOrders.Columns["ColOrderCode"].Width = 130;
            dgvOrders.Columns["ColDate"].Width = 140;
            dgvOrders.Columns["ColCustName"].Width = 160;
            dgvOrders.Columns["ColCustPhone"].Width = 110;
            dgvOrders.Columns["ColQty"].Width = 85;
            dgvOrders.Columns["ColBulkDiscount"].Width = 110;
            dgvOrders.Columns["ColTotal"].Width = 130;
            dgvOrders.Columns["ColNote"].Width = 160;

            // Columns for Order Details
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
            dgvOrderDetails.Columns["ColName"].Width = 200;
            dgvOrderDetails.Columns["ColSize"].Width = 65;
            dgvOrderDetails.Columns["ColColor"].Width = 85;
            dgvOrderDetails.Columns["ColQuantity"].Width = 85;
            dgvOrderDetails.Columns["ColPrice"].Width = 120;
            dgvOrderDetails.Columns["ColDiscount"].Width = 100;
            dgvOrderDetails.Columns["ColFinalPrice"].Width = 120;
            dgvOrderDetails.Columns["ColTotal"].Width = 130;
        }

        public void LoadOrders()
        {
            dgvOrders.Rows.Clear();
            var orders = DatabaseService.Instance.DanhSachHoaDon.OrderByDescending(o => o.NgayBan).ToList();

            foreach (var o in orders)
            {
                string discountStr = o.TiLeGiamGiaMuaNhieu > 0 ? $"{o.TiLeGiamGiaMuaNhieu}% (-{o.TienGiamMuaNhieu:N0} đ)" : "0 đ";
                dgvOrders.Rows.Add(
                    o.MaHD,
                    o.NgayBan.ToString("dd/MM/yyyy HH:mm"),
                    o.TenKH,
                    o.SoDienThoai,
                    $"{o.TongSoLuongSanPhan} đôi",
                    discountStr,
                    o.TongTienThanhToan.ToString("N0", _culture) + " đ",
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
                lblDetailsTitle.Text = "Chi tiết hóa đơn: (Chưa có đơn hàng nào)";
            }
        }

        private void dgvOrders_SelectionChanged(object sender, EventArgs e)
        {
            LoadSelectedOrderDetails();
        }

        private void LoadSelectedOrderDetails()
        {
            if (dgvOrders.SelectedRows.Count == 0) return;
            string orderCode = dgvOrders.SelectedRows[0].Cells["ColOrderCode"].Value?.ToString();

            var order = DatabaseService.Instance.DanhSachHoaDon.FirstOrDefault(h => h.MaHD == orderCode);
            if (order == null) return;

            lblDetailsTitle.Text = $"Chi tiết mặt hàng trong hóa đơn [{order.MaHD}] - Khách hàng: {order.TenKH}:";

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

        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            using (var dlg = new FormOrderCreate())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    LoadOrders();
                }
            }
        }

        private void btnDeleteOrder_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string orderCode = dgvOrders.SelectedRows[0].Cells["ColOrderCode"].Value?.ToString();
            var confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa hóa đơn [{orderCode}] không?\n(Số lượng giày trong hóa đơn sẽ được hoàn trả lại kho)",
                "Xác nhận xóa hóa đơn",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm == DialogResult.Yes)
            {
                string err;
                if (DatabaseService.Instance.XoaHoaDon(orderCode, out err))
                {
                    MessageBox.Show("Đã xóa hóa đơn thành công và hoàn trả tồn kho!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadOrders();
                }
                else
                {
                    MessageBox.Show(err, "Lỗi xóa hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnViewInvoice_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xem chi tiết!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string orderCode = dgvOrders.SelectedRows[0].Cells["ColOrderCode"].Value?.ToString();
            var order = DatabaseService.Instance.DanhSachHoaDon.FirstOrDefault(h => h.MaHD == orderCode);
            if (order == null) return;

            string receipt = "========================================\n" +
                             "       SHOP GIÀY DÉP - HÓA ĐƠN BÁN HÀNG \n" +
                             "========================================\n" +
                             $"Mã HĐ: {order.MaHD}\n" +
                             $"Ngày bán: {order.NgayBan:dd/MM/yyyy HH:mm:ss}\n" +
                             $"Khách hàng: {order.TenKH} (SĐT: {order.SoDienThoai})\n" +
                             "----------------------------------------\n" +
                             "Mặt hàng                  SL    Thành tiền\n" +
                             "----------------------------------------\n";

            if (order.DanhSachChiTiet != null)
            {
                foreach (var item in order.DanhSachChiTiet)
                {
                    string name = item.TenGiay.Length > 20 ? item.TenGiay.Substring(0, 20) : item.TenGiay.PadRight(20);
                    receipt += $"{name}  {item.SoLuong,2}  {item.ThanhTien,12:N0} đ\n";
                }
            }

            receipt += "----------------------------------------\n" +
                       $"Tổng tiền hàng:       {order.TongTienGoc,15:N0} đ\n" +
                       $"Giảm giá mua nhiều:  -{order.TienGiamMuaNhieu,15:N0} đ ({order.TiLeGiamGiaMuaNhieu}%)\n" +
                       "----------------------------------------\n" +
                       $"TỔNG THANH TOÁN:     {order.TongTienThanhToan,15:N0} đ\n" +
                       "========================================\n" +
                       "        Cảm ơn quý khách và hẹn gặp lại!";

            MessageBox.Show(receipt, "Hóa Đơn Bán Hàng", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
