using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using ứng_dụng_quản_lý_giày_dép.Forms;
using ứng_dụng_quản_lý_giày_dép.Helpers;
using ứng_dụng_quản_lý_giày_dép.Models;
using ứng_dụng_quản_lý_giày_dép.Services;

namespace ứng_dụng_quản_lý_giày_dép.Views
{
    public class UserControlCategories : UserControl
    {
        private readonly CultureInfo _culture = new CultureInfo("vi-VN");
        private DataGridView dgvCategories;
        private DataGridView dgvProductsByCategory;
        private Label lblCategoriesTitle;
        private Label lblProductsTitle;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;

        public event EventHandler CategoriesUpdated;

        public UserControlCategories()
        {
            InitializeComponent();
            LoadCategories();
        }

        private void InitializeComponent()
        {
            this.BackColor = UITheme.BgDark;
            this.Dock = DockStyle.Fill;
            this.Font = UITheme.FontRegular;

            // Top Header & Toolbar
            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 95, BackColor = UITheme.BgDark };

            var lblHeader = new Label
            {
                Text = "🏷️ QUẢN LÝ THỂ LOẠI & LIỆT KÊ SẢN PHẨM THEO LOẠI",
                Font = UITheme.FontHeading,
                ForeColor = UITheme.TextWhite,
                Location = new Point(10, 10),
                AutoSize = true
            };

            var pnlToolbar = new Panel { Location = new Point(10, 45), Size = new Size(1020, 42) };

            btnAdd = new Button { Text = "➕ Thêm Loại Mới", Size = new Size(155, 36), Location = new Point(0, 0) };
            UITheme.StyleButton(btnAdd, UITheme.PrimaryAccent, Color.White);
            btnAdd.Click += btnAdd_Click;

            btnEdit = new Button { Text = "🔄 Cập Nhật", Size = new Size(115, 36), Location = new Point(165, 0) };
            UITheme.StyleButton(btnEdit, UITheme.SecondaryDark, Color.White);
            btnEdit.Click += btnEdit_Click;

            btnDelete = new Button { Text = "🗑️ Xóa Loại", Size = new Size(110, 36), Location = new Point(290, 0) };
            UITheme.StyleButton(btnDelete, UITheme.DangerRed, Color.White);
            btnDelete.Click += btnDelete_Click;

            pnlToolbar.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete });
            pnlTop.Controls.AddRange(new Control[] { lblHeader, pnlToolbar });

            // Split Container
            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 220,
                BackColor = Color.FromArgb(36, 49, 70)
            };

            // Upper Grid: Categories
            var pnlCatGrid = new Panel { Dock = DockStyle.Fill, BackColor = UITheme.BgDark, Padding = new Padding(10, 5, 10, 5) };
            lblCategoriesTitle = new Label { Text = "Danh sách thể loại giày dép (Yêu cầu 1):", Dock = DockStyle.Top, Height = 25, ForeColor = UITheme.TextMuted, Font = UITheme.FontBold };
            dgvCategories = new DataGridView { Dock = DockStyle.Fill };
            UITheme.StyleGrid(dgvCategories);
            SetupCategoriesGrid();
            dgvCategories.SelectionChanged += (s, e) => LoadProductsOfSelectedCategory();
            pnlCatGrid.Controls.Add(dgvCategories);
            pnlCatGrid.Controls.Add(lblCategoriesTitle);
            split.Panel1.Controls.Add(pnlCatGrid);

            // Lower Grid: Products in selected category
            var pnlProdGrid = new Panel { Dock = DockStyle.Fill, BackColor = UITheme.BgDark, Padding = new Padding(10, 5, 10, 5) };
            lblProductsTitle = new Label { Text = "Liệt kê danh mục mã giày dép theo từng thể loại (Yêu cầu 4):", Dock = DockStyle.Top, Height = 25, ForeColor = UITheme.TextMuted, Font = UITheme.FontBold };
            dgvProductsByCategory = new DataGridView { Dock = DockStyle.Fill };
            UITheme.StyleGrid(dgvProductsByCategory);
            SetupProductsGrid();
            pnlProdGrid.Controls.Add(dgvProductsByCategory);
            pnlProdGrid.Controls.Add(lblProductsTitle);
            split.Panel2.Controls.Add(pnlProdGrid);

            this.Controls.Add(split);
            this.Controls.Add(pnlTop);
        }

        private void SetupCategoriesGrid()
        {
            dgvCategories.Columns.Clear();
            dgvCategories.Columns.Add("Code", "Mã Loại");
            dgvCategories.Columns.Add("Name", "Tên Thể Loại");
            dgvCategories.Columns.Add("Desc", "Mô Tả");
            dgvCategories.Columns.Add("Count", "Số Mặt Hàng");

            dgvCategories.Columns["Code"].Width = 110;
            dgvCategories.Columns["Name"].Width = 230;
            dgvCategories.Columns["Desc"].Width = 350;
            dgvCategories.Columns["Count"].Width = 120;
        }

        private void SetupProductsGrid()
        {
            dgvProductsByCategory.Columns.Clear();
            dgvProductsByCategory.Columns.Add("SKU", "Mã Giày (SKU)");
            dgvProductsByCategory.Columns.Add("Name", "Tên Giày Dép");
            dgvProductsByCategory.Columns.Add("Color", "Màu Sắc");
            dgvProductsByCategory.Columns.Add("Size", "Size");
            dgvProductsByCategory.Columns.Add("Stock", "Tồn Kho");
            dgvProductsByCategory.Columns.Add("Price", "Giá Bán");
            dgvProductsByCategory.Columns.Add("Discount", "Giảm Giá");
            dgvProductsByCategory.Columns.Add("Status", "Trạng Thái");

            dgvProductsByCategory.Columns["SKU"].Width = 120;
            dgvProductsByCategory.Columns["Name"].Width = 250;
            dgvProductsByCategory.Columns["Color"].Width = 100;
            dgvProductsByCategory.Columns["Size"].Width = 70;
            dgvProductsByCategory.Columns["Stock"].Width = 90;
            dgvProductsByCategory.Columns["Price"].Width = 130;
            dgvProductsByCategory.Columns["Discount"].Width = 90;
            dgvProductsByCategory.Columns["Status"].Width = 120;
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

        private void LoadProductsOfSelectedCategory()
        {
            if (dgvCategories.SelectedRows.Count == 0) return;
            string catCode = dgvCategories.SelectedRows[0].Cells["Code"].Value?.ToString();
            string catName = dgvCategories.SelectedRows[0].Cells["Name"].Value?.ToString();

            var list = DatabaseService.Instance.LayGiayTheoTheLoai(catCode);
            lblProductsTitle.Text = $"Liệt kê danh mục mã giày thuộc thể loại [{catName}] - {list.Count} sản phẩm (Yêu cầu 4):";

            dgvProductsByCategory.Rows.Clear();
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
                    CategoriesUpdated?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvCategories.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn 1 thể loại cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string code = dgvCategories.SelectedRows[0].Cells["Code"].Value?.ToString();
            var cat = DatabaseService.Instance.LoaiGiayDeps.FirstOrDefault(l => l.MaLoai == code);
            if (cat != null)
            {
                using (var dlg = new FormCategoryEdit(cat))
                {
                    if (dlg.ShowDialog(this) == DialogResult.OK)
                    {
                        LoadCategories();
                        CategoriesUpdated?.Invoke(this, EventArgs.Empty);
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCategories.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn 1 thể loại cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string code = dgvCategories.SelectedRows[0].Cells["Code"].Value?.ToString();
            string name = dgvCategories.SelectedRows[0].Cells["Name"].Value?.ToString();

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
                    CategoriesUpdated?.Invoke(this, EventArgs.Empty);
                }
                else
                {
                    MessageBox.Show(err, "Lỗi xóa thể loại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
