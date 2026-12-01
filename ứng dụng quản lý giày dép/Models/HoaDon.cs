using System;
using System.Collections.Generic;
using System.Linq;

namespace ứng_dụng_quản_lý_giày_dép.Models
{
    public class HoaDon
    {
        public decimal TienGiamTrucTiep { get; set; }
        public string TenChuongTrinhKhuyenMai { get; set; }
        public string QuaTangKem { get; set; }
        public string MaHD { get; set; }
        public DateTime NgayBan { get; set; }
        public string MaKH { get; set; }
        public string TenKH { get; set; }
        public string SoDienThoai { get; set; }
        public decimal TiLeGiamGiaMuaNhieu { get; set; } // % giảm thêm do mua nhiều
        public decimal TienGiamMuaNhieu { get; set; }
        public decimal TongTienGoc { get; set; } // Tổng tiền sau giảm từng mã, trước giảm đơn
        public decimal TongTienThanhToan { get; set; } // Tổng tiền thực thu
        public string TrangThai { get; set; } // "Đã thanh toán", "Chờ xử lý", "Đã hủy"
        public string PhuongThucThanhToan { get; set; } // "Tiền mặt", "Chuyển khoản", "Quẹt thẻ"
        public string GhiChu { get; set; }
        public List<ChiTietHoaDon> DanhSachChiTiet { get; set; }

        public int TongSoLuongSanPhan => DanhSachChiTiet?.Sum(x => x.SoLuong) ?? 0;

        public decimal TongGiaVon => DanhSachChiTiet?.Sum(x => x.GiaNhapLucBan * x.SoLuong) ?? 0;

        public decimal LoiNhuanRong => TrangThai == "Đã hủy" ? 0 : Math.Max(0, TongTienThanhToan - TongGiaVon);

        public HoaDon()
        {
            NgayBan = DateTime.Now;
            TrangThai = "Đã thanh toán";
            PhuongThucThanhToan = "Tiền mặt";
            DanhSachChiTiet = new List<ChiTietHoaDon>();
        }

        public void TinhLaiTongTien(bool tuDongApGiamMuaNhieu = false, decimal muc3Doi = 3, decimal muc5Doi = 5, decimal muc10Doi = 10)
        {
            if (DanhSachChiTiet == null || DanhSachChiTiet.Count == 0)
            {
                TongTienGoc = 0;
                TienGiamMuaNhieu = 0;
                TongTienThanhToan = 0;
                return;
            }

            TongTienGoc = DanhSachChiTiet.Sum(c => c.ThanhTien);

            if (tuDongApGiamMuaNhieu)
            {
                int totalQty = DanhSachChiTiet.Sum(c => c.SoLuong);
                if (totalQty >= 10)
                    TiLeGiamGiaMuaNhieu = muc10Doi;
                else if (totalQty >= 5)
                    TiLeGiamGiaMuaNhieu = muc5Doi;
                else if (totalQty >= 3)
                    TiLeGiamGiaMuaNhieu = muc3Doi;
                else
                    TiLeGiamGiaMuaNhieu = 0;
            }

            TienGiamMuaNhieu = Math.Round(TongTienGoc * (TiLeGiamGiaMuaNhieu / 100), 0);
            TongTienThanhToan = Math.Max(0, TongTienGoc - TienGiamMuaNhieu);
        }
    }
}
