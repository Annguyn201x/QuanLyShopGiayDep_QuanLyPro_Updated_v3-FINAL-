using System;

namespace ứng_dụng_quản_lý_giày_dép.Models
{
    public class KhachHang
    {
        public string MaKH { get; set; }
        public string TenKH { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public string DiaChi { get; set; }
        public string GhiChu { get; set; }
        public DateTime NgayTao { get; set; }

        public KhachHang()
        {
            NgayTao = DateTime.Now;
        }

        public KhachHang(string maKH, string tenKH, string sdt, string email, string diaChi, string ghiChu = "")
        {
            MaKH = maKH;
            TenKH = tenKH;
            SoDienThoai = sdt;
            Email = email;
            DiaChi = diaChi;
            GhiChu = ghiChu;
            NgayTao = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{TenKH} ({SoDienThoai})";
        }
    }
}
