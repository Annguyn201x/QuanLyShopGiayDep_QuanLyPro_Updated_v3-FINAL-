using System;

namespace ứng_dụng_quản_lý_giày_dép.Models
{
    public class LoaiGiayDep
    {
        public string MaLoai { get; set; }
        public string TenLoai { get; set; }
        public string MoTa { get; set; }

        public LoaiGiayDep() { }

        public LoaiGiayDep(string maLoai, string tenLoai, string moTa = "")
        {
            MaLoai = maLoai;
            TenLoai = tenLoai;
            MoTa = moTa;
        }

        public override string ToString()
        {
            return TenLoai;
        }
    }
}
