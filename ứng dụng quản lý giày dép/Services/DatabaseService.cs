using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;
using ứng_dụng_quản_lý_giày_dép.Forms;
using ứng_dụng_quản_lý_giày_dép.Models;

namespace ứng_dụng_quản_lý_giày_dép.Services
{

    public class NhatKyKho
    {
        public DateTime ThoiGian { get; set; } = DateTime.Now;
        public string MaGiay { get; set; }
        public string TenGiay { get; set; }
        public string LoaiThaoTac { get; set; } // "Nhập kho", "Xuất bán", "Hoàn tồn hủy đơn", "Điều chỉnh kiểm kê"
        public int ThayDoi { get; set; }
        public int TonSauCung { get; set; }
        public string LyDo { get; set; }
    }

    public class StoreData
    {
        public List<LoaiGiayDep> LoaiGiayDeps { get; set; } = new List<LoaiGiayDep>();
        public List<GiayDep> DanhSachGiay { get; set; } = new List<GiayDep>();
        public List<KhachHang> DanhSachKhachHang { get; set; } = new List<KhachHang>();
        public List<HoaDon> DanhSachHoaDon { get; set; } = new List<HoaDon>();
        public List<NhatKyKho> LichSuKho { get; set; } = new List<NhatKyKho>();
    }

    public class DatabaseService
    {
        private static DatabaseService _instance;
        public static DatabaseService Instance => _instance ?? (_instance = new DatabaseService());

        private readonly string _filePath;
        private StoreData _data;

        public List<LoaiGiayDep> LoaiGiayDeps => _data.LoaiGiayDeps;
        public List<GiayDep> DanhSachGiay => _data.DanhSachGiay;
        public List<KhachHang> DanhSachKhachHang => _data.DanhSachKhachHang;
        public List<HoaDon> DanhSachHoaDon => _data.DanhSachHoaDon;
        public List<NhatKyKho> LichSuKho => _data.LichSuKho;
        private readonly string _giftFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "qua_tang.txt");
        public List<QuaTangItem> DanhSachQuaTang { get; set; } = new List<QuaTangItem>();

        // Gọi hàm LoadKhoQuaTang() này bên trong constructor của DatabaseService()
        public void LoadKhoQuaTang()
        {
            DanhSachQuaTang.Clear();
            if (!System.IO.File.Exists(_giftFilePath))
            {
                // Tự tạo file mặc định nếu chưa có trong bin\Debug
                System.IO.File.WriteAllLines(_giftFilePath, new[]
                {
            "QT01|Tất thể thao cao cổ|50|Đôi",
            "QT02|Dây giày phản quang cao cấp|35|Cặp",
            "QT03|Bình xịt vệ sinh giày Sneaker|20|Chai",
            "QT04|Túi rút đựng giày chống nước|40|Cái",
            "QT05|Đế lót giày khử mùi|25|Đôi"
        });
            }

            foreach (var line in System.IO.File.ReadAllLines(_giftFilePath))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split('|');
                if (parts.Length >= 4 && int.TryParse(parts[2], out int ton))
                {
                    DanhSachQuaTang.Add(new QuaTangItem
                    {
                        MaQua = parts[0].Trim(),
                        TenQua = parts[1].Trim(),
                        SoLuongTon = ton,
                        DonViTinh = parts[3].Trim()
                    });
                }
            }
        }

        public void SaveKhoQuaTang()
        {
            var lines = DanhSachQuaTang.Select(q => $"{q.MaQua}|{q.TenQua}|{q.SoLuongTon}|{q.DonViTinh}");
            System.IO.File.WriteAllLines(_giftFilePath, lines);
        }

        public bool TruKhoQuaTang(string tenQua, out string error)
        {
            error = "";
            if (string.IsNullOrWhiteSpace(tenQua)) return true;

            var gift = DanhSachQuaTang.FirstOrDefault(q => q.TenQua.Equals(tenQua.Trim(), StringComparison.OrdinalIgnoreCase));
            if (gift == null) return true; // Quà nhập tay ngoài danh mục thì bỏ qua trừ kho

            if (gift.SoLuongTon <= 0)
            {
                error = $"Quà tặng '{gift.TenQua}' trong kho đã hết (Tồn: 0)! Vui lòng chọn quà khác.";
                return false;
            }

            gift.SoLuongTon -= 1;
            SaveKhoQuaTang();
            return true;
        }

        public List<ChuongTrinhKhuyenMai> DanhSachKhuyenMai { get; set; } = new List<ChuongTrinhKhuyenMai>
{
    new ChuongTrinhKhuyenMai
    {
        MaChuongTrinh = "KM01",
        TenChuongTrinh = "Black Friday - Giảm 15%",
        LoaiApDung = "ToanDonPhanTram",
        GiaTriGiam = 15,
        DonToiThieu = 500000,
        QuaTangKem = "Tất thể thao cao cổ",
        DangKichHoat = true
    },
    new ChuongTrinhKhuyenMai
    {
        MaChuongTrinh = "KM02",
        TenChuongTrinh = "Voucher Khai Trương - Giảm 50K",
        LoaiApDung = "ToanDonTienMat",
        GiaTriGiam = 50000,
        DonToiThieu = 300000,
        QuaTangKem = "",
        DangKichHoat = true
    }
};
        public bool XuLyDoiTraHang(string maHD, string oldSku, int soLuongDoiTra, string newSku, string lyDo, out decimal chenhLechTien, out string errorMessage)
        {
            chenhLechTien = 0;
            errorMessage = string.Empty;

            if (soLuongDoiTra <= 0)
            {
                errorMessage = "Số lượng đổi/trả phải lớn hơn 0!";
                return false;
            }

            var hd = DanhSachHoaDon.FirstOrDefault(h => h.MaHD == maHD);
            if (hd == null || hd.DanhSachChiTiet == null)
            {
                errorMessage = "Không tìm thấy hóa đơn!";
                return false;
            }

            var oldDetail = hd.DanhSachChiTiet.FirstOrDefault(c => c.MaGiay == oldSku);
            if (oldDetail == null)
            {
                errorMessage = "Sản phẩm cần đổi/trả không có trong hóa đơn!";
                return false;
            }

            if (soLuongDoiTra > oldDetail.SoLuong)
            {
                errorMessage = $"Khách chỉ mua {oldDetail.SoLuong} đôi '{oldDetail.TenGiay}', không thể đổi/trả {soLuongDoiTra} đôi!";
                return false;
            }

            var oldProduct = DanhSachGiay.FirstOrDefault(g => g.MaGiay == oldSku);
            decimal giaTriTraLai = oldDetail.DonGiaSauGiam * soLuongDoiTra;

            // Trường hợp 1: Khách trả hàng hoàn tiền (không chọn mẫu mới)
            if (string.IsNullOrWhiteSpace(newSku))
            {
                if (oldProduct != null)
                    oldProduct.SoLuongTon += soLuongDoiTra;

                oldDetail.SoLuong -= soLuongDoiTra;
                if (oldDetail.SoLuong == 0)
                    hd.DanhSachChiTiet.Remove(oldDetail);

                chenhLechTien = -giaTriTraLai; // Số âm = cửa hàng hoàn tiền cho khách
                string ghiChuMoi = $"[Trả {soLuongDoiTra}x {oldSku}: {lyDo}]";
                hd.GhiChu = string.IsNullOrWhiteSpace(hd.GhiChu) ? ghiChuMoi : $"{hd.GhiChu} | {ghiChuMoi}";
            }
            // Trường hợp 2: Khách đổi sang size/mẫu khác
            else
            {
                if (oldSku == newSku)
                {
                    errorMessage = "Mã sản phẩm mới đang trùng với sản phẩm cũ!";
                    return false;
                }

                var newProduct = DanhSachGiay.FirstOrDefault(g => g.MaGiay == newSku);
                if (newProduct == null)
                {
                    errorMessage = "Không tìm thấy sản phẩm mới trong kho!";
                    return false;
                }

                if (newProduct.SoLuongTon < soLuongDoiTra)
                {
                    errorMessage = $"Mẫu mới '{newProduct.TenGiay}' (Size {newProduct.Size}) chỉ còn tồn {newProduct.SoLuongTon} đôi!";
                    return false;
                }

                // Hoàn kho mẫu cũ & trừ kho mẫu mới
                if (oldProduct != null)
                    oldProduct.SoLuongTon += soLuongDoiTra;
                newProduct.SoLuongTon -= soLuongDoiTra;

                // Cập nhật dòng chi tiết cũ
                oldDetail.SoLuong -= soLuongDoiTra;
                if (oldDetail.SoLuong == 0)
                    hd.DanhSachChiTiet.Remove(oldDetail);

                // Thêm hoặc cộng dồn dòng chi tiết mới vào hóa đơn
                var existingNewDetail = hd.DanhSachChiTiet.FirstOrDefault(c => c.MaGiay == newSku);
                if (existingNewDetail != null)
                {
                    existingNewDetail.SoLuong += soLuongDoiTra;
                }
                else
                {
                    hd.DanhSachChiTiet.Add(new ChiTietHoaDon(
                        hd.MaHD,
                        newProduct.MaGiay,
                        newProduct.TenGiay,
                        newProduct.Size,
                        newProduct.MauSac,
                        soLuongDoiTra,
                        newProduct.GiaBan,
                        newProduct.TiLeGiamGia,
                        newProduct.GiaNhap
                    ));
                }

                decimal giaTriMauMoi = newProduct.GiaSauGiam * soLuongDoiTra;
                chenhLechTien = giaTriMauMoi - giaTriTraLai;

                string ghiChuMoi = $"[Đổi {soLuongDoiTra}x {oldSku} -> {newSku}: {lyDo}]";
                hd.GhiChu = string.IsNullOrWhiteSpace(hd.GhiChu) ? ghiChuMoi : $"{hd.GhiChu} | {ghiChuMoi}";
            }

            // Nếu trả hết toàn bộ hàng trong đơn thì chuyển trạng thái sang Đã hủy
            if (hd.DanhSachChiTiet.Count == 0)
            {
                hd.TrangThai = "Đã hủy";
            }

            hd.TinhLaiTongTien(false);
            // Nếu DatabaseService của bạn có hàm lưu file JSON/XML (ví dụ SaveData()), hãy gọi lại ở đây:
            // SaveData();

            return true;
        }
        private DatabaseService()
        {
            string appData = AppDomain.CurrentDomain.BaseDirectory;
            _filePath = Path.Combine(appData, "shoestore_manager_data.json");
            LoadData();
        }

        public void SaveData()
        {
            try
            {
                var serializer = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
                string json = serializer.Serialize(_data);
                File.WriteAllText(_filePath, json, System.Text.Encoding.UTF8);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error saving data: " + ex.Message);
            }
        }

        public void LoadData()
        {
            if (File.Exists(_filePath))
            {
                try
                {
                    string json = File.ReadAllText(_filePath, System.Text.Encoding.UTF8);
                    var serializer = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
                    _data = serializer.Deserialize<StoreData>(json);
                    if (_data != null)
                    {
                        if (_data.LichSuKho == null) _data.LichSuKho = new List<NhatKyKho>();
                        SyncAllStockStatuses();
                        return;
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error loading data: " + ex.Message);
                }
            }

            _data = new StoreData();
            InitSampleData();
            SaveData();
        }

        public void SyncAllStockStatuses()
        {
            int threshold = StoreSettingsStorage.Settings.LowStockThreshold;
            foreach (var g in _data.DanhSachGiay)
            {
                g.MucTonToiThieu = threshold;
                g.CapNhatTrangThai(threshold);
            }
        }

        private void GhiNhatKyKho(GiayDep sp, string loaiThaoTac, int thayDoi, string lyDo)
        {
            if (_data.LichSuKho == null) _data.LichSuKho = new List<NhatKyKho>();
            _data.LichSuKho.Insert(0, new NhatKyKho
            {
                ThoiGian = DateTime.Now,
                MaGiay = sp.MaGiay,
                TenGiay = sp.TenGiay,
                LoaiThaoTac = loaiThaoTac,
                ThayDoi = thayDoi,
                TonSauCung = sp.SoLuongTon,
                LyDo = lyDo
            });
            if (_data.LichSuKho.Count > 500)
                _data.LichSuKho = _data.LichSuKho.Take(500).ToList();
        }

        private void InitSampleData()
        {
            int threshold = StoreSettingsStorage.Settings.LowStockThreshold;

            _data.LoaiGiayDeps = new List<LoaiGiayDep>
            {
                new LoaiGiayDep("L01", "Sneaker & Thể thao", "Giày thể thao, năng động, chạy bộ"),
                new LoaiGiayDep("L02", "Giày Da & Công sở", "Giày da nam trang trọng, lịch lãm"),
                new LoaiGiayDep("L03", "Giày Cao Gót", "Giày cao gót nữ thời trang, dạ tiệc"),
                new LoaiGiayDep("L04", "Dép & Sandal", "Sandal thoải mái, đi chơi dạo phố"),
                new LoaiGiayDep("L05", "Giày Boot & Cổ cao", "Boot cá tính mùa đông và phượt"),
                new LoaiGiayDep("L06", "Giày Lười (Loafer)", "Tiện dụng, không cần buộc dây")
            };

            _data.DanhSachGiay = new List<GiayDep>
            {
                new GiayDep("SKU-001", "Nike Air Max 90", "L01", "Blue", 41, 12, 1500000, 2200000, 10, "Còn hàng", "", "Phiên bản Air Max kinh điển đệm êm ái", threshold),
                new GiayDep("SKU-002", "Adidas Ultraboost 21", "L01", "White", 42, 8, 2100000, 3100000, 15, "Sắp hết", "", "Dòng running cao cấp hoàn trả năng lượng tối đa", threshold),
                new GiayDep("SKU-003", "Puma Suede Classic", "L01", "Yellow", 40, 14, 1100000, 1650000, 5, "Còn hàng", "", "Phong cách đường phố kinh điển thập niên 70", threshold),
                new GiayDep("SKU-004", "Converse Chuck 70 High", "L01", "Black", 39, 19, 1200000, 1800000, 0, "Còn hàng", "", "Vải canvas cao cấp đế vintage kem", threshold),
                new GiayDep("SKU-005", "Converse Chuck 70 Low", "L01", "Navy", 41, 11, 1100000, 1600000, 10, "Còn hàng", "", "Cổ thấp năng động dễ phối đồ", threshold),
                new GiayDep("SKU-006", "Converse All Star Monochrome", "L01", "White", 38, 16, 950000, 1400000, 20, "Còn hàng", "", "Sắc trắng tinh khôi thanh lịch", threshold),
                new GiayDep("SKU-007", "Giày Oxford Da Bò Nam", "L02", "Brown", 42, 12, 1800000, 2700000, 0, "Còn hàng", "", "Da bò Ý thật 100%, đế cao su đúc", threshold),
                new GiayDep("SKU-008", "Giày Derby Đen Lịch Lãm", "L02", "Black", 41, 5, 1600000, 2400000, 5, "Sắp hết", "", "Thiết kế hở mui trẻ trung phối âu phục", threshold),
                new GiayDep("SKU-009", "Giày Cao Gót Mũi Nhọn 7cm", "L03", "Nude", 37, 14, 600000, 950000, 15, "Còn hàng", "", "Tôn dáng đôi chân phái đẹp", threshold),
                new GiayDep("SKU-010", "Sandal Quai Hậu Học Sinh", "L04", "Black", 38, 25, 250000, 420000, 0, "Còn hàng", "", "Đế êm chống trượt bền bỉ", threshold),
                new GiayDep("SKU-011", "Dép Quai Ngang Đúc Nguyên Khối", "L04", "Grey", 40, 30, 150000, 280000, 10, "Còn hàng", "", "Siêu nhẹ chống nước đi mưa", threshold),
                new GiayDep("SKU-012", "Chelsea Boot Da Lộn", "L05", "Beige", 42, 3, 1900000, 2900000, 0, "Sắp hết", "", "Phong cách bụi bặm lãng tử", threshold),
                new GiayDep("SKU-013", "Penny Loafer Da Bóng", "L06", "Burgundy", 40, 0, 1700000, 2550000, 10, "Hết hàng", "", "Thoải mái xỏ chân chuẩn quý ông", threshold),
                new GiayDep("SKU-014", "Biti's Hunter X Dentsu", "L01", "Orange", 42, 18, 700000, 1050000, 15, "Còn hàng", "", "Tự hào bước chân Việt Nam", threshold),
                new GiayDep("SKU-015", "New Balance 574 Core", "L01", "Grey", 43, 9, 1400000, 2100000, 5, "Sắp hết", "", "Biểu tượng phong cách casual cổ điển", threshold)
            };

            _data.DanhSachKhachHang = new List<KhachHang>
            {
                new KhachHang("KH001", "Nguyễn Văn An", "0901234567", "an.nguyen@gmail.com", "123 Lê Lợi, Q.1, TP.HCM", "Khách quen hay lấy size 41"),
                new KhachHang("KH002", "Trần Thị Mai", "0912345678", "mai.tran@gmail.com", "45 Hai Bà Trưng, Hoàn Kiếm, Hà Nội", "Ưu tiên giao giờ hành chính"),
                new KhachHang("KH003", "Lê Hoàng Nam", "0987654321", "nam.le@yahoo.com", "78 Nguyễn Huệ, TP. Đà Nẵng", "Khách doanh nghiệp mua số lượng lớn"),
                new KhachHang("KH004", "Phạm Thị Dung", "0934567890", "dung.pham@gmail.com", "12 Trần Hưng Đạo, Cần Thơ"),
                new KhachHang("KH005", "Hoàng Minh Tuấn", "0978901234", "tuan.hoang@outlook.com", "56 Quang Trung, Hải Phòng")
            };

            var hd1 = new HoaDon
            {
                MaHD = "HD20261101",
                NgayBan = DateTime.Now.AddDays(-10),
                MaKH = "KH001",
                TenKH = "Nguyễn Văn An",
                SoDienThoai = "0901234567",
                PhuongThucThanhToan = "Chuyển khoản",
                TrangThai = "Đã thanh toán",
                GhiChu = "Khách VIP mua trực tiếp tại quầy",
                DanhSachChiTiet = new List<ChiTietHoaDon>
                {
                    new ChiTietHoaDon("HD20261101", "SKU-001", "Nike Air Max 90", 41, "Blue", 1, 2200000, 10, 1500000),
                    new ChiTietHoaDon("HD20261101", "SKU-004", "Converse Chuck 70 High", 39, "Black", 2, 1800000, 0, 1200000)
                }
            };
            hd1.TinhLaiTongTien(true, 3, 5, 10);

            var hd2 = new HoaDon
            {
                MaHD = "HD20261105",
                NgayBan = DateTime.Now.AddDays(-6),
                MaKH = "KH002",
                TenKH = "Trần Thị Mai",
                SoDienThoai = "0912345678",
                PhuongThucThanhToan = "Tiền mặt",
                TrangThai = "Đã thanh toán",
                GhiChu = "Giao hàng tận nơi nội thành",
                DanhSachChiTiet = new List<ChiTietHoaDon>
                {
                    new ChiTietHoaDon("HD20261105", "SKU-009", "Giày Cao Gót Mũi Nhọn 7cm", 37, "Nude", 2, 950000, 15, 600000),
                    new ChiTietHoaDon("HD20261105", "SKU-010", "Sandal Quai Hậu Học Sinh", 38, "Black", 3, 420000, 0, 250000)
                }
            };
            hd2.TinhLaiTongTien(true, 3, 5, 10);

            var hd3 = new HoaDon
            {
                MaHD = "HD20261112",
                NgayBan = DateTime.Now.AddDays(-2),
                MaKH = "KH003",
                TenKH = "Lê Hoàng Nam",
                SoDienThoai = "0987654321",
                PhuongThucThanhToan = "Chuyển khoản",
                TrangThai = "Đã thanh toán",
                GhiChu = "Khách mua số lượng lớn cho công ty",
                DanhSachChiTiet = new List<ChiTietHoaDon>
                {
                    new ChiTietHoaDon("HD20261112", "SKU-007", "Giày Oxford Da Bò Nam", 42, "Brown", 3, 2700000, 0, 1800000),
                    new ChiTietHoaDon("HD20261112", "SKU-008", "Giày Derby Đen Lịch Lãm", 41, "Black", 3, 2400000, 5, 1600000)
                }
            };
            hd3.TinhLaiTongTien(true, 3, 5, 10);

            _data.DanhSachHoaDon = new List<HoaDon> { hd1, hd2, hd3 };
        }

        #region Quản lý Loại giày dép 
        public bool ThemLoai(LoaiGiayDep loai, out string err)
        {
            err = "";
            if (string.IsNullOrWhiteSpace(loai.MaLoai))
            {
                err = "Mã loại không được để trống!";
                return false;
            }
            if (_data.LoaiGiayDeps.Any(l => l.MaLoai.Equals(loai.MaLoai, StringComparison.OrdinalIgnoreCase)))
            {
                err = $"Mã loại '{loai.MaLoai}' đã tồn tại!";
                return false;
            }
            _data.LoaiGiayDeps.Add(loai);
            SaveData();
            return true;
        }

        public bool CapNhatLoai(LoaiGiayDep loai, out string err)
        {
            err = "";
            var existing = _data.LoaiGiayDeps.FirstOrDefault(l => l.MaLoai.Equals(loai.MaLoai, StringComparison.OrdinalIgnoreCase));
            if (existing == null)
            {
                err = "Không tìm thấy loại giày để cập nhật!";
                return false;
            }
            existing.TenLoai = loai.TenLoai;
            existing.MoTa = loai.MoTa;
            SaveData();
            return true;
        }

        public bool XoaLoai(string maLoai, out string err)
        {
            err = "";
            if (_data.DanhSachGiay.Any(g => g.MaLoai.Equals(maLoai, StringComparison.OrdinalIgnoreCase)))
            {
                err = "Không thể xóa loại giày này vì đang có sản phẩm thuộc thể loại này!";
                return false;
            }
            var item = _data.LoaiGiayDeps.FirstOrDefault(l => l.MaLoai.Equals(maLoai, StringComparison.OrdinalIgnoreCase));
            if (item != null)
            {
                _data.LoaiGiayDeps.Remove(item);
                SaveData();
                return true;
            }
            err = "Không tìm thấy loại giày để xóa!";
            return false;
        }
        #endregion

        #region Quản lý Mã giày dép & Kho hàng (Nghiệp vụ Quản lý)
        public bool ThemGiay(GiayDep giay, out string err)
        {
            err = "";
            if (string.IsNullOrWhiteSpace(giay.MaGiay))
            {
                err = "Mã giày (SKU) không được để trống!";
                return false;
            }
            if (_data.DanhSachGiay.Any(g => g.MaGiay.Equals(giay.MaGiay, StringComparison.OrdinalIgnoreCase)))
            {
                err = $"Mã giày '{giay.MaGiay}' đã tồn tại!";
                return false;
            }
            int threshold = StoreSettingsStorage.Settings.LowStockThreshold;
            giay.MucTonToiThieu = threshold;
            giay.CapNhatTrangThai(threshold);
            _data.DanhSachGiay.Add(giay);
            GhiNhatKyKho(giay, "Nhập mã mới", giay.SoLuongTon, "Quản lý thêm sản phẩm mới vào kho");
            SaveData();
            return true;
        }

        public bool CapNhatGiay(GiayDep giay, out string err)
        {
            err = "";
            var item = _data.DanhSachGiay.FirstOrDefault(g => g.MaGiay.Equals(giay.MaGiay, StringComparison.OrdinalIgnoreCase));
            if (item == null)
            {
                err = "Không tìm thấy giày để cập nhật!";
                return false;
            }
            int oldStock = item.SoLuongTon;
            item.TenGiay = giay.TenGiay;
            item.MaLoai = giay.MaLoai;
            item.MauSac = giay.MauSac;
            item.Size = giay.Size;
            item.SoLuongTon = giay.SoLuongTon;
            item.GiaNhap = giay.GiaNhap;
            item.GiaBan = giay.GiaBan;
            item.TiLeGiamGia = giay.TiLeGiamGia;
            item.HinhAnh = giay.HinhAnh;
            item.MoTa = giay.MoTa;

            int threshold = StoreSettingsStorage.Settings.LowStockThreshold;
            item.CapNhatTrangThai(threshold);
            if (oldStock != item.SoLuongTon)
            {
                GhiNhatKyKho(item, "Điều chỉnh kiểm kê", item.SoLuongTon - oldStock, "Quản lý cập nhật thông tin tồn kho");
            }
            SaveData();
            return true;
        }

        public bool NhapThemKho(string maGiay, int soLuongNhap, string ghiChu, out string err)
        {
            err = "";
            if (soLuongNhap <= 0)
            {
                err = "Số lượng nhập thêm phải lớn hơn 0!";
                return false;
            }
            var item = _data.DanhSachGiay.FirstOrDefault(g => g.MaGiay.Equals(maGiay, StringComparison.OrdinalIgnoreCase));
            if (item == null)
            {
                err = "Không tìm thấy mã giày!";
                return false;
            }
            item.SoLuongTon += soLuongNhap;
            item.CapNhatTrangThai(StoreSettingsStorage.Settings.LowStockThreshold);
            GhiNhatKyKho(item, "Nhập thêm hàng", soLuongNhap, string.IsNullOrWhiteSpace(ghiChu) ? "Nhập bổ sung tồn kho" : ghiChu);
            SaveData();
            return true;
        }

        public int ApDungGiamGiaHangLoat(IEnumerable<string> danhSachMaGiay, decimal tiLeGiamMoi)
        {
            int count = 0;
            var set = new HashSet<string>(danhSachMaGiay ?? Enumerable.Empty<string>(), StringComparer.OrdinalIgnoreCase);
            foreach (var g in _data.DanhSachGiay)
            {
                if (set.Contains(g.MaGiay))
                {
                    g.TiLeGiamGia = Math.Max(0, Math.Min(100, tiLeGiamMoi));
                    count++;
                }
            }
            if (count > 0) SaveData();
            return count;
        }

        public bool XoaGiay(string maGiay, out string err)
        {
            err = "";
            var item = _data.DanhSachGiay.FirstOrDefault(g => g.MaGiay.Equals(maGiay, StringComparison.OrdinalIgnoreCase));
            if (item != null)
            {
                _data.DanhSachGiay.Remove(item);
                SaveData();
                return true;
            }
            err = "Không tìm thấy giày để xóa!";
            return false;
        }
        #endregion

        #region Quản lý Bán hàng & Hóa đơn (Nghiệp vụ Quản lý)
        public bool TaoHoaDon(HoaDon hd, out string err)
        {
            err = "";
            if (string.IsNullOrWhiteSpace(hd.MaHD))
            {
                hd.MaHD = "HD" + DateTime.Now.ToString("yyyyMMddHHmmss");
            }

            if (_data.DanhSachHoaDon.Any(h => h.MaHD.Equals(hd.MaHD, StringComparison.OrdinalIgnoreCase)))
            {
                err = $"Mã hóa đơn '{hd.MaHD}' đã tồn tại!";
                return false;
            }

            if (hd.DanhSachChiTiet == null || hd.DanhSachChiTiet.Count == 0)
            {
                err = "Hóa đơn phải có ít nhất 1 sản phẩm!";
                return false;
            }

            int threshold = StoreSettingsStorage.Settings.LowStockThreshold;

            if (hd.TrangThai != "Đã hủy")
            {
                foreach (var ct in hd.DanhSachChiTiet)
                {
                    var sp = _data.DanhSachGiay.FirstOrDefault(g => g.MaGiay.Equals(ct.MaGiay, StringComparison.OrdinalIgnoreCase));
                    if (sp != null)
                    {
                        if (ct.GiaNhapLucBan <= 0) ct.GiaNhapLucBan = sp.GiaNhap;
                        if (sp.SoLuongTon < ct.SoLuong)
                        {
                            err = $"Sản phẩm '{sp.TenGiay}' chỉ còn tồn {sp.SoLuongTon} đôi, không đủ để xuất {ct.SoLuong} đôi!";
                            return false;
                        }
                    }
                }

                foreach (var ct in hd.DanhSachChiTiet)
                {
                    var sp = _data.DanhSachGiay.FirstOrDefault(g => g.MaGiay.Equals(ct.MaGiay, StringComparison.OrdinalIgnoreCase));
                    if (sp != null)
                    {
                        sp.SoLuongTon -= ct.SoLuong;
                        sp.CapNhatTrangThai(threshold);
                        GhiNhatKyKho(sp, "Xuất bán đơn hàng", -ct.SoLuong, $"Bán theo hóa đơn {hd.MaHD}");
                    }
                }
            }

            hd.TinhLaiTongTien(false);
            _data.DanhSachHoaDon.Add(hd);

            // Lưu / cập nhật thông tin khách hàng
            if (!string.IsNullOrWhiteSpace(hd.MaKH))
            {
                var existingKh = _data.DanhSachKhachHang.FirstOrDefault(k =>
                    k.MaKH.Equals(hd.MaKH, StringComparison.OrdinalIgnoreCase) ||
                    (!string.IsNullOrWhiteSpace(hd.SoDienThoai) && k.SoDienThoai == hd.SoDienThoai));
                if (existingKh == null)
                {
                    _data.DanhSachKhachHang.Add(new KhachHang(hd.MaKH, hd.TenKH, hd.SoDienThoai, "", ""));
                }
                else
                {
                    hd.MaKH = existingKh.MaKH;
                    if (!string.IsNullOrWhiteSpace(hd.TenKH) && hd.TenKH != "Khách vãng lai")
                        existingKh.TenKH = hd.TenKH;
                }
            }

            SaveData();
            return true;
        }

        public bool CapNhatHoaDon(string maHD, string trangThaiMoi, string phuongThucTT, decimal tiLeGiamMuaNhieuMoi, string ghiChuMoi, out string err)
        {
            err = "";
            var hd = _data.DanhSachHoaDon.FirstOrDefault(h => h.MaHD.Equals(maHD, StringComparison.OrdinalIgnoreCase));
            if (hd == null)
            {
                err = "Không tìm thấy hóa đơn cần cập nhật!";
                return false;
            }

            string trangThaiCu = hd.TrangThai ?? "Đã thanh toán";
            int threshold = StoreSettingsStorage.Settings.LowStockThreshold;

            // Xử lý hoàn tồn kho khi chuyển sang Đã hủy, hoặc trừ lại tồn kho khi khôi phục đơn từ Đã hủy
            if (trangThaiCu != "Đã hủy" && trangThaiMoi == "Đã hủy")
            {
                if (hd.DanhSachChiTiet != null)
                {
                    foreach (var ct in hd.DanhSachChiTiet)
                    {
                        var sp = _data.DanhSachGiay.FirstOrDefault(g => g.MaGiay.Equals(ct.MaGiay, StringComparison.OrdinalIgnoreCase));
                        if (sp != null)
                        {
                            sp.SoLuongTon += ct.SoLuong;
                            sp.CapNhatTrangThai(threshold);
                            GhiNhatKyKho(sp, "Hoàn tồn hủy đơn", ct.SoLuong, $"Quản lý hủy hóa đơn {hd.MaHD}");
                        }
                    }
                }
            }
            else if (trangThaiCu == "Đã hủy" && trangThaiMoi != "Đã hủy")
            {
                if (hd.DanhSachChiTiet != null)
                {
                    foreach (var ct in hd.DanhSachChiTiet)
                    {
                        var sp = _data.DanhSachGiay.FirstOrDefault(g => g.MaGiay.Equals(ct.MaGiay, StringComparison.OrdinalIgnoreCase));
                        if (sp != null && sp.SoLuongTon < ct.SoLuong)
                        {
                            err = $"Không thể khôi phục đơn vì '{sp.TenGiay}' chỉ còn {sp.SoLuongTon} đôi trong kho!";
                            return false;
                        }
                    }
                    foreach (var ct in hd.DanhSachChiTiet)
                    {
                        var sp = _data.DanhSachGiay.FirstOrDefault(g => g.MaGiay.Equals(ct.MaGiay, StringComparison.OrdinalIgnoreCase));
                        if (sp != null)
                        {
                            sp.SoLuongTon -= ct.SoLuong;
                            sp.CapNhatTrangThai(threshold);
                            GhiNhatKyKho(sp, "Xuất bán khôi phục đơn", -ct.SoLuong, $"Khôi phục hóa đơn {hd.MaHD}");
                        }
                    }
                }
            }

            hd.TrangThai = trangThaiMoi;
            hd.PhuongThucThanhToan = phuongThucTT;
            hd.TiLeGiamGiaMuaNhieu = tiLeGiamMuaNhieuMoi;
            hd.GhiChu = ghiChuMoi;
            hd.TinhLaiTongTien(false);

            SaveData();
            return true;
        }

        public bool XoaHoaDon(string maHD, out string err)
        {
            err = "";
            var hd = _data.DanhSachHoaDon.FirstOrDefault(h => h.MaHD.Equals(maHD, StringComparison.OrdinalIgnoreCase));
            if (hd == null)
            {
                err = "Không tìm thấy hóa đơn cần xóa!";
                return false;
            }

            int threshold = StoreSettingsStorage.Settings.LowStockThreshold;
            if (hd.TrangThai != "Đã hủy" && hd.DanhSachChiTiet != null)
            {
                foreach (var ct in hd.DanhSachChiTiet)
                {
                    var sp = _data.DanhSachGiay.FirstOrDefault(g => g.MaGiay.Equals(ct.MaGiay, StringComparison.OrdinalIgnoreCase));
                    if (sp != null)
                    {
                        sp.SoLuongTon += ct.SoLuong;
                        sp.CapNhatTrangThai(threshold);
                        GhiNhatKyKho(sp, "Hoàn tồn xóa đơn", ct.SoLuong, $"Xóa vĩnh viễn hóa đơn {hd.MaHD}");
                    }
                }
            }

            _data.DanhSachHoaDon.Remove(hd);
            SaveData();
            return true;
        }
        #endregion

        #region Các truy vấn và nghiệp vụ & Chỉ số Quản lý

        // Yêu cầu 4: Liệt kê danh mục mã giày dép theo từng thể loại
        public List<GiayDep> LayGiayTheoTheLoai(string maLoai)
        {
            if (string.IsNullOrEmpty(maLoai) || maLoai == "Tất cả")
                return _data.DanhSachGiay.ToList();
            return _data.DanhSachGiay.Where(g => g.MaLoai.Equals(maLoai, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        // Yêu cầu 5: Liệt kê danh mục mã giày dép theo giá bán, tỉ lệ giảm giá
        public List<GiayDep> LayGiayTheoGiaVaGiamGia(decimal? giaMin, decimal? giaMax, decimal? tiLeGiamMin, decimal? tiLeGiamMax)
        {
            var q = _data.DanhSachGiay.AsQueryable();
            if (giaMin.HasValue) q = q.Where(g => g.GiaBan >= giaMin.Value);
            if (giaMax.HasValue) q = q.Where(g => g.GiaBan <= giaMax.Value);
            if (tiLeGiamMin.HasValue) q = q.Where(g => g.TiLeGiamGia >= tiLeGiamMin.Value);
            if (tiLeGiamMax.HasValue) q = q.Where(g => g.TiLeGiamGia <= tiLeGiamMax.Value);
            return q.ToList();
        }

        // Yêu cầu 6: Xem danh sách những khách hàng đã mua hàng
        public List<KhachHang> LayDanhSachKhachHangDaMua()
        {
            var maKhachDaMua = _data.DanhSachHoaDon
                .Where(h => h.TrangThai != "Đã hủy")
                .Select(h => h.MaKH)
                .Distinct()
                .ToList();
            return _data.DanhSachKhachHang.Where(k => maKhachDaMua.Contains(k.MaKH)).ToList();
        }

        // Yêu cầu 7: Xem danh sách những mặt hàng một khách hàng đã mua
        public List<ChiTietHoaDon> LayMatHangKhachDaMua(string maKH)
        {
            var dsHoaDonCuaKhach = _data.DanhSachHoaDon
                .Where(h => h.MaKH.Equals(maKH, StringComparison.OrdinalIgnoreCase) && h.TrangThai != "Đã hủy")
                .ToList();
            var result = new List<ChiTietHoaDon>();
            foreach (var hd in dsHoaDonCuaKhach)
            {
                if (hd.DanhSachChiTiet != null)
                {
                    result.AddRange(hd.DanhSachChiTiet);
                }
            }
            return result;
        }

        public List<HoaDon> LayHoaDonCuaKhach(string maKH)
        {
            return _data.DanhSachHoaDon
                .Where(h => h.MaKH.Equals(maKH, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(h => h.NgayBan)
                .ToList();
        }

        public string XepHangKhachHang(decimal tongChiTieu)
        {
            decimal vipThreshold = StoreSettingsStorage.Settings.VipSpendThreshold;
            if (tongChiTieu >= vipThreshold) return "👑 Khách VIP";
            if (tongChiTieu >= vipThreshold / 2) return "⭐ Thân thiết";
            return "Khách thường";
        }

        // Yêu cầu 8: Tìm thông tin giày dép dựa trên: mã, giá, thông tin giảm giá, số lượng tồn, size
        public List<GiayDep> TimKiemGiayDep(string ma, decimal? giaMin, decimal? giaMax, decimal? giamGiaMin, int? tonMin, int? tonMax, int? size, string maLoai = null, string keyword = null)
        {
            var q = _data.DanhSachGiay.AsQueryable();

            if (!string.IsNullOrWhiteSpace(ma))
                q = q.Where(g => g.MaGiay.IndexOf(ma, StringComparison.OrdinalIgnoreCase) >= 0);

            if (!string.IsNullOrWhiteSpace(keyword))
                q = q.Where(g => g.MaGiay.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                 g.TenGiay.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                 g.MauSac.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);

            if (!string.IsNullOrEmpty(maLoai) && maLoai != "Tất cả")
                q = q.Where(g => g.MaLoai.Equals(maLoai, StringComparison.OrdinalIgnoreCase));

            if (giaMin.HasValue) q = q.Where(g => g.GiaBan >= giaMin.Value);
            if (giaMax.HasValue) q = q.Where(g => g.GiaBan <= giaMax.Value);
            if (giamGiaMin.HasValue) q = q.Where(g => g.TiLeGiamGia >= giamGiaMin.Value);
            if (tonMin.HasValue) q = q.Where(g => g.SoLuongTon >= tonMin.Value);
            if (tonMax.HasValue) q = q.Where(g => g.SoLuongTon <= tonMax.Value);
            if (size.HasValue && size.Value > 0) q = q.Where(g => g.Size == size.Value);

            return q.ToList();
        }

        public int TongSoLuongTonKho() => _data.DanhSachGiay.Sum(g => g.SoLuongTon);

        public decimal TongGiaTriVonTonKho() => _data.DanhSachGiay.Sum(g => g.SoLuongTon * g.GiaNhap);

        public int SoLuongTonCanhBao(int? nguong = null)
        {
            int threshold = nguong ?? StoreSettingsStorage.Settings.LowStockThreshold;
            return _data.DanhSachGiay.Where(g => g.SoLuongTon <= threshold).Sum(g => g.SoLuongTon);
        }

        public int SoMatHangSapHet(int? nguong = null)
        {
            int threshold = nguong ?? StoreSettingsStorage.Settings.LowStockThreshold;
            return _data.DanhSachGiay.Count(g => g.SoLuongTon <= threshold);
        }

        public decimal TongDoanhThu() => _data.DanhSachHoaDon.Where(h => h.TrangThai != "Đã hủy").Sum(h => h.TongTienThanhToan);

        public decimal TongLoiNhuanRong() => _data.DanhSachHoaDon.Where(h => h.TrangThai != "Đã hủy").Sum(h => h.LoiNhuanRong);

        public string LayTenLoai(string maLoai)
        {
            var l = _data.LoaiGiayDeps.FirstOrDefault(x => x.MaLoai.Equals(maLoai, StringComparison.OrdinalIgnoreCase));
            return l != null ? l.TenLoai : maLoai;
        }
        #endregion
    }
    // 1. Model đại diện cho 1 món quà trong kho (có thể đặt cuối file DatabaseService.cs hoặc trong thư mục Models)
    public class QuaTangItem
    {
        public string MaQua { get; set; }
        public string TenQua { get; set; }
        public int SoLuongTon { get; set; }
        public string DonViTinh { get; set; }

        public override string ToString() => $"{TenQua} (Còn: {SoLuongTon} {DonViTinh})";
    }
}
