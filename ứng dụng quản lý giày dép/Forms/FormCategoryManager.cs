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
    public partial class FormCategoryManager : Form
    {
        private readonly CultureInfo _culture = new CultureInfo("vi-VN");

        public FormCategoryManager()
        {
            InitializeComponent();
            InitControls();
            LoadCategories();
        }

        private void InitControls()
        {
            this.Text = "Quản Lý Thể Loại Giày Dép";
            lblTitle.Text = "🏷️ QUẢN LÝ THỂ LOẠI GIÀY DÉP";

            UITheme.StyleGrid(dgvCategories);
            UITheme.StyleGrid(dgvProductsByCategory);

            // Columns for Categories
            dgvCategories.Columns.Clear();
            dgvCategories.Columns.Add("ColCode", "Mã Loại");
            dgvCategories.Columns.Add("ColName", "Tên Thể Loại");
            dgvCategories.Columns.Add("ColDesc", "Mô Tả");
            dgvCategories.Columns.Add("ColCount", "Số Mặt Hàng");

            dgvCategories.Columns["ColCode"].Width = 110;
            dgvCategories.Columns["ColName"].Width = 220;
            dgvCategories.Columns["ColDesc"].Width = 320;
            dgvCategories.Columns["ColCount"].Width = 120;

            // Columns for Products
            dgvProductsByCategory.Columns.Clear();
            dgvProductsByCategory.Columns.Add("ColSKU", "Mã Giày (SKU)");
            dgvProductsByCategory.Columns.Add("ColProdName", "Tên Giày Dép");
            dgvProductsByCategory.Columns.Add("ColColor", "Màu Sắc");
            dgvProductsByCategory.Columns.Add("ColSize", "Size");
            dgvProductsByCategory.Columns.Add("ColStock", "Tồn Kho");
            dgvProductsByCategory.Columns.Add("ColPrice", "Giá Bán");
            dgvProductsByCategory.Columns.Add("ColDiscount", "Giảm Giá");
            dgvProductsByCategory.Columns.Add("ColStatus", "Trạng Thái");

            dgvProductsByCategory.Columns["ColSKU"].Width = 120;
            dgvProductsByCategory.Columns["ColProdName"].Width = 240;
            dgvProductsByCategory.Columns["ColColor"].Width = 100;
            dgvProductsByCategory.Columns["ColSize"].Width = 70;
            dgvProductsByCategory.Columns["ColStock"].Width = 90;
            dgvProductsByCategory.Columns["ColPrice"].Width = 130;
            dgvProductsByCategory.Columns["ColDiscount"].Width = 90;
            dgvProductsByCategory.Columns["ColStatus"].Width = 120;
        }

        public void LoadCategories()
        {
            dgvCategories.Rows.Clear();
            var categories = DatabaseService.Instance.LoaiGiayDeps;
            var shoes = DatabaseService.Instance.DanhSachGiay;

            foreach (var cat in categories)
            {
                int count = shoes.Count(g => g.MaLoai.Equals(cat.MaLoai, StringComparison.OrdinalIgnoreCase));
                dgvCategories.Rows.Add(cat.MaLoai, cat.TenLoai, cat.MoTa, $"{count} mã");
            }

            if (dgvCategories.Rows.Count > 0)
            {
                dgvCategories.Rows[0].Selected = true;
                LoadProductsOfSelectedCategory();
            }
        }

        private void dgvCategories_SelectionChanged(object sender, EventArgs e)
        {
            LoadProductsOfSelectedCategory();
        }

        private void LoadProductsOfSelectedCategory()
        {
            if (dgvCategories.SelectedRows.Count == 0) return;
            string catCode = dgvCategories.SelectedRows[0].Cells["ColCode"].Value?.ToString();
            string catName = dgvCategories.SelectedRows[0].Cells["ColName"].Value?.ToString();

            lblProductsTitle.Text = $"Danh mục mã giày dép thuộc thể loại [{catName}]:";

            dgvProductsByCategory.Rows.Clear();
            var list = DatabaseService.Instance.LayGiayTheoTheLoai(catCode);

            foreach (var g in list)
            {
                dgvProductsByCategory.Rows.Add(
                    g.MaGiay,
                    g.TenGiay,
                    g.MauSac,
                    g.Size,
                    g.SoLuongTon,
                    g.GiaBan.ToString("N0", _culture) + " đ",
                    g.TiLeGiamGia > 0 ? $"{g.TiLeGiamGia}%" : "0%",
                    g.TrangThai
                );
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var dlg = new FormCategoryEdit())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    LoadCategories();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvCategories.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn thể loại cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string code = dgvCategories.SelectedRows[0].Cells["ColCode"].Value?.ToString();
            var cat = DatabaseService.Instance.LoaiGiayDeps.FirstOrDefault(l => l.MaLoai == code);
            if (cat != null)
            {
                using (var dlg = new FormCategoryEdit(cat))
                {
                    if (dlg.ShowDialog(this) == DialogResult.OK)
                    {
                        LoadCategories();
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCategories.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn thể loại cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string code = dgvCategories.SelectedRows[0].Cells["ColCode"].Value?.ToString();
            string name = dgvCategories.SelectedRows[0].Cells["ColName"].Value?.ToString();

            var confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa thể loại [{code}] - {name}?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                string err;
                if (DatabaseService.Instance.XoaLoai(code, out err))
                {
                    MessageBox.Show("Đã xóa thể loại thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCategories();
                }
                else
                {
                    MessageBox.Show(err, "Lỗi xóa thể loại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
