using System;

namespace ứng_dụng_quản_lý_giày_dép.Models
{
    public class ChuongTrinhKhuyenMai
    {
        public string MaChuongTrinh { get; set; }
        public string TenChuongTrinh { get; set; }
        public string LoaiApDung { get; set; } // "ToanDonPhanTram" hoặc "ToanDonTienMat"
        public decimal GiaTriGiam { get; set; }
        public decimal DonToiThieu { get; set; }
        public string QuaTangKem { get; set; }
        public bool DangKichHoat { get; set; } = true;

        public override string ToString()
        {
            string mucGiam = LoaiApDung == "ToanDonTienMat"
                ? $"-{GiaTriGiam:N0}đ"
                : $"-{GiaTriGiam:0.#}%";
            return $"{TenChuongTrinh} ({mucGiam})";
        }
    }
}