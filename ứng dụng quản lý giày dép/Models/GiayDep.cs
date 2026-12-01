using System;

namespace ứng_dụng_quản_lý_giày_dép.Models
{
    public class GiayDep
    {
        public string MaGiay { get; set; }
        public string TenGiay { get; set; }
        public string MaLoai { get; set; }
        public string MauSac { get; set; }
        public int Size { get; set; }
        public int SoLuongTon { get; set; }
        public int MucTonToiThieu { get; set; } = 10;
        public decimal GiaNhap { get; set; }
        public decimal GiaBan { get; set; }
        public decimal TiLeGiamGia { get; set; } // % giảm trực tiếp theo mã giày
        public string TrangThai { get; set; } // "Còn hàng", "Sắp hết", "Hết hàng"
        public string HinhAnh { get; set; }
        public string MoTa { get; set; }

        public decimal GiaSauGiam
        {
            get
            {
                if (TiLeGiamGia <= 0) return GiaBan;
                return Math.Round(GiaBan * (100 - TiLeGiamGia) / 100, 0);
            }
        }

        public decimal LoiNhuanDonVi => GiaSauGiam - GiaNhap;
        public decimal GiaTriTonKho => SoLuongTon * GiaNhap;

        public GiayDep()
        {
            TrangThai = "Còn hàng";
            MucTonToiThieu = 10;
        }

        public GiayDep(string maGiay, string tenGiay, string maLoai, string mauSac, int size, int soLuongTon, decimal giaNhap, decimal giaBan, decimal tiLeGiamGia = 0, string trangThai = "Còn hàng", string hinhAnh = "", string moTa = "", int mucTonToiThieu = 10)
        {
            MaGiay = maGiay;
            TenGiay = tenGiay;
            MaLoai = maLoai;
            MauSac = mauSac;
            Size = size;
            SoLuongTon = soLuongTon;
            MucTonToiThieu = mucTonToiThieu > 0 ? mucTonToiThieu : 10;
            GiaNhap = giaNhap;
            GiaBan = giaBan;
            TiLeGiamGia = tiLeGiamGia;
            HinhAnh = hinhAnh;
            MoTa = moTa;
            CapNhatTrangThai(MucTonToiThieu);
        }

        public void CapNhatTrangThai(int? nguongCanhBao = null)
        {
            int threshold = nguongCanhBao ?? (MucTonToiThieu > 0 ? MucTonToiThieu : 10);
            if (SoLuongTon <= 0)
                TrangThai = "Hết hàng";
            else if (SoLuongTon <= threshold)
                TrangThai = "Sắp hết";
            else
                TrangThai = "Còn hàng";
        }
    }
}
