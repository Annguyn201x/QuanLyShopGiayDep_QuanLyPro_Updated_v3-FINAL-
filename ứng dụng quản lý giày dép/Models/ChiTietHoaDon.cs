using System;

namespace ứng_dụng_quản_lý_giày_dép.Models
{
    public class ChiTietHoaDon
    {
        public string MaHD { get; set; }
        public string MaGiay { get; set; }
        public string TenGiay { get; set; }
        public int Size { get; set; }
        public string MauSac { get; set; }
        public int SoLuong { get; set; }
        public decimal GiaNhapLucBan { get; set; }
        public decimal DonGia { get; set; }
        public decimal TiLeGiamGia { get; set; } // % giảm theo mã giày

        public decimal DonGiaSauGiam
        {
            get
            {
                if (TiLeGiamGia <= 0) return DonGia;
                return Math.Round(DonGia * (100 - TiLeGiamGia) / 100, 0);
            }
        }

        public decimal ThanhTien => SoLuong * DonGiaSauGiam;
        public decimal LoiNhuanUocTinh => SoLuong * (DonGiaSauGiam - GiaNhapLucBan);

        public ChiTietHoaDon() { }

        public ChiTietHoaDon(string maHD, string maGiay, string tenGiay, int size, string mauSac, int soLuong, decimal donGia, decimal tiLeGiamGia = 0, decimal giaNhapLucBan = 0)
        {
            MaHD = maHD;
            MaGiay = maGiay;
            TenGiay = tenGiay;
            Size = size;
            MauSac = mauSac;
            SoLuong = soLuong;
            DonGia = donGia;
            TiLeGiamGia = tiLeGiamGia;
            GiaNhapLucBan = giaNhapLucBan;
        }
    }
}
