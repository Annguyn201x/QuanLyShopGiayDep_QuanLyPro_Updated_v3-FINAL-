using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using ứng_dụng_quản_lý_giày_dép.Forms;
using ứng_dụng_quản_lý_giày_dép.Helpers;
using ứng_dụng_quản_lý_giày_dép.Models;
using ứng_dụng_quản_lý_giày_dép.Services;
using ứng_dụng_quản_lý_giày_dép.Views;

namespace ứng_dụng_quản_lý_giày_dép
{
    public partial class Form1 : Form
    {
        private readonly CultureInfo _culture = new CultureInfo("vi-VN");
        private List<GiayDep> _currentDisplayedList = new List<GiayDep>();

        // Embedded Manager Views
        private UserControlDashboard _viewDashboard;
        private UserControlOrders _viewOrders;
        private UserControlCustomers _viewCustomers;
        private UserControlCategories _viewCategories;
        private UserControlReports _viewReports;
        private UserControlStoreSettings _viewSettings;

        // Manager Quick Action Buttons on Product Toolbar
        private Button _btnStockIn;
        private Button _btnBulkDiscount;

        // Advanced filter state
        private bool _isAdvFilterActive = false;
        private string _advSKU = "";
        private string _advCategory = null;
        private decimal? _advPriceMin = null;
        private decimal? _advPriceMax = null;
        private decimal? _advDiscountMin = null;
        private int? _advStockMin = null;
        private int? _advStockMax = null;
        private int? _advSize = null;

        public Form1()
        {
            InitializeComponent();
            lblBrandTitle.Text = StoreSettingsStorage.Settings.StoreName;
            lblBrandSubtitle.Text = "HỆ THỐNG QUẢN LÝ SHOP";
            lblAdminName.Text = "Quản Lý Cửa Hàng";

            SetupManagerProductGrid();
            InitializeEmbeddedViews();
            LoadDataToGrid();

            // Mở màn hình Điều hành (Dashboard) làm màn hình mặc định cho Quản lý
            ShowView(_viewDashboard);
            SetActiveNav(btnNavDashboard);
            lblHeaderTitle.Text = "Quản Lý Shop Giày Dép / Trung Tâm Điều Hành";
        }

        private void InitializeEmbeddedViews()
        {
            _viewDashboard = new UserControlDashboard();
            _viewDashboard.RequestNavigateOrders += (s, e) => btnNavOrder_Click(null, null);
            _viewDashboard.RequestNavigateProducts += (s, e) => btnNavProduct_Click(null, null);
            _viewDashboard.RequestQuickRestockProduct += (sku) =>
            {
                btnNavProduct_Click(null, null);
                foreach (DataGridViewRow row in dgvProducts.Rows)
                {
                    if (string.Equals(row.Cells["ColSKU"].Value?.ToString(), sku, StringComparison.OrdinalIgnoreCase))
                    {
                        dgvProducts.ClearSelection();
                        row.Selected = true;
                        dgvProducts.FirstDisplayedScrollingRowIndex = row.Index;
                        BtnStockIn_Click(null, null);
                        break;
                    }
                }
            };

            _viewOrders = new UserControlOrders();
            _viewOrders.OrdersUpdated += (s, e) =>
            {
                LoadDataToGrid();
                _viewDashboard.RefreshDashboard();
                _viewCustomers.LoadCustomers();
            };

            _viewCustomers = new UserControlCustomers();

            _viewCategories = new UserControlCategories();
            _viewCategories.CategoriesUpdated += (s, e) =>
            {
                PopulateCategoriesFilter();
                LoadDataToGrid();
                _viewReports.PopulateCategories();
            };

            _viewReports = new UserControlReports();
            _viewSettings = new UserControlStoreSettings();
            _viewSettings.SettingsSaved += (s, e) =>
            {
                lblBrandTitle.Text = StoreSettingsStorage.Settings.StoreName;
                LoadDataToGrid();
                _viewDashboard.RefreshDashboard();
                _viewCustomers.LoadCustomers();
            };

            pnlMainContent.Controls.Add(_viewDashboard);
            pnlMainContent.Controls.Add(_viewOrders);
            pnlMainContent.Controls.Add(_viewCustomers);
            pnlMainContent.Controls.Add(_viewCategories);
            pnlMainContent.Controls.Add(_viewReports);
            pnlMainContent.Controls.Add(_viewSettings);

            // Kết nối thanh tìm kiếm nhanh trên Sidebar
            txtSidebarSearch.TextChanged += (s, e) =>
            {
                string q = txtSidebarSearch.Text.Trim();
                if (!string.IsNullOrEmpty(q) && !pnlViewProducts.Visible)
                {
                    SetActiveNav(btnNavProduct);
                    lblHeaderTitle.Text = "Quản Lý Shop Giày Dép / Kho Sản Phẩm & Định Giá";
                    ShowView(pnlViewProducts);
                }
                txtProductSearch.Text = q;
            };
        }

        private void ShowView(Control activeView)
        {
            if (_viewDashboard != null) _viewDashboard.Visible = false;
            if (pnlViewProducts != null) pnlViewProducts.Visible = false;
            if (_viewOrders != null) _viewOrders.Visible = false;
            if (_viewCustomers != null) _viewCustomers.Visible = false;
            if (_viewCategories != null) _viewCategories.Visible = false;
            if (_viewReports != null) _viewReports.Visible = false;
            if (_viewSettings != null) _viewSettings.Visible = false;

            if (activeView != null)
            {
                activeView.Visible = true;
                activeView.BringToFront();
            }
        }

        private void SetupManagerProductGrid()
        {
            pnlMainContent.BackColor = Color.FromArgb(241, 245, 249);
            pnlViewProducts.BackColor = Color.FromArgb(241, 245, 249);
            pnlProductToolbar.BackColor = Color.FromArgb(241, 245, 249);
            pnlProductFooter.BackColor = Color.White;
            lblProductPageTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTotalStock.ForeColor = Color.FromArgb(51, 65, 85);

            UITheme.StyleGrid(dgvProducts);
            dgvProducts.MultiSelect = true;
            dgvProducts.ReadOnly = false;
            dgvProducts.Columns.Clear();

            var chkCol = new DataGridViewCheckBoxColumn
            {
                Name = "ColCheck",
                HeaderText = "☑",
                Width = 42,
                FalseValue = false,
                TrueValue = true,
                ReadOnly = false
            };
            dgvProducts.Columns.Add(chkCol);
            dgvProducts.Columns.Add("ColSKU", "Mã Giày");
            dgvProducts.Columns.Add("ColName", "Tên Giày Dép");
            dgvProducts.Columns.Add("ColCategory", "Thể Loại");
            dgvProducts.Columns.Add("ColColor", "Màu");
            dgvProducts.Columns.Add("ColSize", "Size");
            dgvProducts.Columns.Add("ColStock", "Tồn Kho");
            dgvProducts.Columns.Add("ColImportPrice", "Giá Nhập");
            dgvProducts.Columns.Add("ColSellPrice", "Giá Bán");
            dgvProducts.Columns.Add("ColDiscount", "Giảm (%)");
            dgvProducts.Columns.Add("ColFinalPrice", "Giá Thực Bán");
            dgvProducts.Columns.Add("ColMargin", "Lãi / Đôi");
            dgvProducts.Columns.Add("ColStatus", "Trạng Thái");

            foreach (DataGridViewColumn col in dgvProducts.Columns)
            {
                if (col.Name != "ColCheck") col.ReadOnly = true;
            }

            dgvProducts.Columns["ColSKU"].Width = 90;
            dgvProducts.Columns["ColName"].Width = 195;
            dgvProducts.Columns["ColCategory"].Width = 135;
            dgvProducts.Columns["ColColor"].Width = 75;
            dgvProducts.Columns["ColSize"].Width = 55;
            dgvProducts.Columns["ColStock"].Width = 75;
            dgvProducts.Columns["ColImportPrice"].Width = 100;
            dgvProducts.Columns["ColSellPrice"].Width = 100;
            dgvProducts.Columns["ColDiscount"].Width = 75;
            dgvProducts.Columns["ColFinalPrice"].Width = 105;
            dgvProducts.Columns["ColMargin"].Width = 95;
            dgvProducts.Columns["ColStatus"].Width = 95;

            PopulateCategoriesFilter();

            cmbStatusFilter.Items.Clear();
            cmbStatusFilter.Items.Add("Tất cả trạng thái");
            cmbStatusFilter.Items.Add("Còn hàng");
            cmbStatusFilter.Items.Add("Sắp hết");
            cmbStatusFilter.Items.Add("Hết hàng");
            cmbStatusFilter.SelectedIndex = 0;

            txtProductSearch.Text = "";
            SetupManagerToolbar();
        }

        private void SetupManagerToolbar()
        {
            pnlProductToolbar.Height = 66;

            btnAddProduct.Text = "➕ Thêm Mã";
            btnAddProduct.Location = new Point(8, 22);
            btnAddProduct.Size = new Size(105, 36);

            btnEditProduct.Text = "✏️ Sửa";
            btnEditProduct.Location = new Point(118, 22);
            btnEditProduct.Size = new Size(78, 36);
            btnEditProduct.BackColor = Color.FromArgb(226, 232, 240);
            btnEditProduct.ForeColor = Color.FromArgb(15, 23, 42);

            btnDeleteProduct.Text = "🗑️ Xóa";
            btnDeleteProduct.Location = new Point(201, 22);
            btnDeleteProduct.Size = new Size(78, 36);

            _btnStockIn = new Button
            {
                Text = "📦 Nhập Kho",
                Location = new Point(284, 22),
                Size = new Size(105, 36)
            };
            UITheme.StyleButton(_btnStockIn, Color.FromArgb(16, 185, 129), Color.White);
            _btnStockIn.Click += BtnStockIn_Click;

            _btnBulkDiscount = new Button
            {
                Text = "🏷️ Giảm Giá Loạt",
                Location = new Point(394, 22),
                Size = new Size(125, 36)
            };
            UITheme.StyleButton(_btnBulkDiscount, Color.FromArgb(245, 158, 11), Color.White);
            _btnBulkDiscount.Click += BtnBulkDiscount_Click;

            pnlProductToolbar.Controls.Add(_btnStockIn);
            pnlProductToolbar.Controls.Add(_btnBulkDiscount);

            txtProductSearch.Location = new Point(530, 26);
            txtProductSearch.Size = new Size(145, 28);
            txtProductSearch.BackColor = Color.White;
            txtProductSearch.ForeColor = Color.FromArgb(15, 23, 42);

            cmbCategoryFilter.Location = new Point(682, 26);
            cmbCategoryFilter.Size = new Size(135, 28);
            cmbCategoryFilter.BackColor = Color.White;
            cmbCategoryFilter.ForeColor = Color.FromArgb(15, 23, 42);

            cmbStatusFilter.Location = new Point(824, 26);
            cmbStatusFilter.Size = new Size(115, 28);
            cmbStatusFilter.BackColor = Color.White;
            cmbStatusFilter.ForeColor = Color.FromArgb(15, 23, 42);

            btnAdvFilter.Location = new Point(945, 22);
            btnAdvFilter.Size = new Size(115, 36);
            btnAdvFilter.BackColor = Color.FromArgb(226, 232, 240);
            btnAdvFilter.ForeColor = Color.FromArgb(15, 23, 42);

            AddFilterLabel("Tìm mã / tên / màu", 530, 4, 145);
            AddFilterLabel("Thể loại", 682, 4, 130);
            AddFilterLabel("Tình trạng kho", 824, 4, 115);
        }

        private void AddFilterLabel(string text, int x, int y, int width)
        {
            pnlProductToolbar.Controls.Add(new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 18),
                ForeColor = Color.FromArgb(71, 85, 105),
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                AutoEllipsis = true
            });
        }

        private void PopulateCategoriesFilter()
        {
            cmbCategoryFilter.Items.Clear();
            cmbCategoryFilter.Items.Add(new ComboBoxItem { Text = "Tất cả thể loại", Value = "" });
            foreach (var cat in DatabaseService.Instance.LoaiGiayDeps)
            {
                cmbCategoryFilter.Items.Add(new ComboBoxItem { Text = cat.TenLoai, Value = cat.MaLoai });
            }
            cmbCategoryFilter.SelectedIndex = 0;
        }

        public void LoadDataToGrid()
        {
            var all = DatabaseService.Instance.DanhSachGiay;
            var list = all.AsQueryable();

            if (_isAdvFilterActive)
            {
                list = DatabaseService.Instance.TimKiemGiayDep(
                    _advSKU,
                    _advPriceMin,
                    _advPriceMax,
                    _advDiscountMin,
                    _advStockMin,
                    _advStockMax,
                    _advSize,
                    _advCategory
                ).AsQueryable();
            }
            else
            {
                if (cmbCategoryFilter.SelectedItem is ComboBoxItem catItem && !string.IsNullOrEmpty(catItem.Value))
                {
                    list = list.Where(g => g.MaLoai.Equals(catItem.Value, StringComparison.OrdinalIgnoreCase));
                }

                if (cmbStatusFilter.SelectedIndex > 0)
                {
                    string status = cmbStatusFilter.SelectedItem.ToString();
                    list = list.Where(g => g.TrangThai.Equals(status, StringComparison.OrdinalIgnoreCase));
                }

                string kw = txtProductSearch.Text.Trim();
                if (!string.IsNullOrEmpty(kw))
                {
                    list = list.Where(g => g.MaGiay.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                           g.TenGiay.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                           g.MauSac.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0);
                }
            }

            _currentDisplayedList = list.ToList();

            dgvProducts.Rows.Clear();
            foreach (var g in _currentDisplayedList)
            {
                string catName = DatabaseService.Instance.LayTenLoai(g.MaLoai);
                dgvProducts.Rows.Add(
                    false,
                    g.MaGiay,
                    g.TenGiay,
                    catName,
                    g.MauSac,
                    g.Size,
                    g.SoLuongTon,
                    g.GiaNhap.ToString("N0", _culture) + " đ",
                    g.GiaBan.ToString("N0", _culture) + " đ",
                    g.TiLeGiamGia > 0 ? $"{g.TiLeGiamGia:0}%" : "0%",
                    g.GiaSauGiam.ToString("N0", _culture) + " đ",
                    g.LoiNhuanDonVi.ToString("N0", _culture) + " đ",
                    g.TrangThai
                );
            }

            UpdateFooterStockSummary();
        }

        private void UpdateFooterStockSummary()
        {
            int threshold = StoreSettingsStorage.Settings.LowStockThreshold;
            int totalStock = DatabaseService.Instance.TongSoLuongTonKho();
            decimal totalCapital = DatabaseService.Instance.TongGiaTriVonTonKho();
            int lowStockAlert = DatabaseService.Instance.SoLuongTonCanhBao(threshold);
            int lowStockCount = DatabaseService.Instance.SoMatHangSapHet(threshold);

            lblTotalStock.Text = $"Tổng tồn kho: {totalStock:N0} đôi (Vốn: {totalCapital:N0} đ)";
            lblLowStockAlert.Text = $"🔴 Cảnh báo gãy size (<= {threshold} đôi/size): {lowStockCount} size ({lowStockAlert:N0} đôi)";
            lblProductPageTitle.Text = $"Quản Lý Kho Sản Phẩm & Định Giá ({_currentDisplayedList.Count}/{DatabaseService.Instance.DanhSachGiay.Count} mã giày)";
        }

        private void dgvProducts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string colName = dgvProducts.Columns[e.ColumnIndex].Name;

            if (colName == "ColStatus" && e.Value != null)
            {
                string status = e.Value.ToString();
                e.CellStyle.Font = UITheme.FontBold;
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                if (status.Equals("Còn hàng", StringComparison.OrdinalIgnoreCase))
                    e.CellStyle.ForeColor = Color.FromArgb(5, 150, 105);
                else if (status.Equals("Sắp hết", StringComparison.OrdinalIgnoreCase))
                    e.CellStyle.ForeColor = Color.FromArgb(217, 119, 6);
                else
                    e.CellStyle.ForeColor = Color.FromArgb(220, 38, 38);
            }

            if (colName == "ColSKU")
            {
                e.CellStyle.Font = UITheme.FontBold;
                e.CellStyle.ForeColor = Color.FromArgb(2, 132, 199);
            }

            if (colName == "ColDiscount" && e.Value != null && e.Value.ToString() != "0%")
            {
                e.CellStyle.ForeColor = Color.FromArgb(217, 119, 6);
                e.CellStyle.Font = UITheme.FontBold;
            }

            if (colName == "ColMargin")
            {
                e.CellStyle.ForeColor = Color.FromArgb(5, 150, 105);
                e.CellStyle.Font = UITheme.FontBold;
            }
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            _isAdvFilterActive = false;
            btnAdvFilter.Text = "⚙️ Lọc Chi Tiết";
            btnAdvFilter.BackColor = Color.FromArgb(226, 232, 240);
            btnAdvFilter.ForeColor = Color.FromArgb(15, 23, 42);
            LoadDataToGrid();
        }

        private GiayDep GetSelectedProduct()
        {
            if (dgvProducts.SelectedRows.Count == 0) return null;
            string sku = dgvProducts.SelectedRows[0].Cells["ColSKU"].Value?.ToString();
            return DatabaseService.Instance.DanhSachGiay.FirstOrDefault(g => g.MaGiay == sku);
        }

        private List<string> GetCheckedProductSkus()
        {
            dgvProducts.EndEdit();
            var list = new List<string>();
            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                bool isChecked = row.Cells["ColCheck"].Value is bool b && b;
                if (isChecked)
                {
                    string sku = row.Cells["ColSKU"].Value?.ToString();
                    if (!string.IsNullOrEmpty(sku)) list.Add(sku);
                }
            }
            if (list.Count == 0)
            {
                var single = GetSelectedProduct();
                if (single != null) list.Add(single.MaGiay);
            }
            return list;
        }

        private void BtnStockIn_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedProduct();
            if (selected == null)
            {
                MessageBox.Show("Vui lòng chọn 1 mã giày cần nhập thêm hàng vào kho!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dlg = new Form
            {
                Text = $"Nhập Kho Bổ Sung - {selected.MaGiay}",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ClientSize = new Size(380, 225),
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9.5F)
            })
            {
                var lblInfo = new Label { Text = $"Sản phẩm: {selected.TenGiay} (Size {selected.Size})\nTồn hiện tại: {selected.SoLuongTon} đôi", Location = new Point(18, 14), Size = new Size(340, 40) };
                var lblQty = new Label { Text = "Số lượng nhập thêm (đôi):", Location = new Point(18, 64), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
                var numQty = new NumericUpDown { Location = new Point(18, 86), Size = new Size(340, 28), Minimum = 1, Maximum = 5000, Value = 10 };
                var lblNote = new Label { Text = "Ghi chú lô nhập:", Location = new Point(18, 122), AutoSize = true };
                var txtNote = new TextBox { Location = new Point(18, 144), Size = new Size(340, 26), Text = "Nhập hàng bổ sung định kỳ" };
                var btnOk = new Button { Text = "✓ Xác Nhận Nhập Kho", Location = new Point(185, 180), Size = new Size(173, 34), BackColor = Color.FromArgb(16, 185, 129), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
                btnOk.FlatAppearance.BorderSize = 0;

                btnOk.Click += (s, ev) =>
                {
                    string err;
                    if (DatabaseService.Instance.NhapThemKho(selected.MaGiay, (int)numQty.Value, txtNote.Text.Trim(), out err))
                    {
                        dlg.DialogResult = DialogResult.OK;
                        dlg.Close();
                    }
                    else
                    {
                        MessageBox.Show(err, "Lỗi nhập kho", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                dlg.Controls.AddRange(new Control[] { lblInfo, lblQty, numQty, lblNote, txtNote, btnOk });
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    MessageBox.Show($"Đã nhập thêm hàng cho mã [{selected.MaGiay}]!", "Nhập kho thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDataToGrid();
                    _viewDashboard?.RefreshDashboard();
                }
            }
        }

        private void BtnBulkDiscount_Click(object sender, EventArgs e)
        {
            var skus = GetCheckedProductSkus();
            if (skus.Count == 0)
            {
                MessageBox.Show("Hãy tick chọn một hoặc nhiều mã giày trên bảng để áp dụng giảm giá hàng loạt!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dlg = new Form
            {
                Text = "Áp Dụng Giảm Giá Hàng Loạt (Quản Lý)",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ClientSize = new Size(360, 175),
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9.5F)
            })
            {
                var lbl = new Label { Text = $"Đang chọn {skus.Count} mã giày dép.\nNhập tỉ lệ giảm giá mới (0% để hủy khuyến mãi):", Location = new Point(18, 16), Size = new Size(325, 42) };
                var num = new NumericUpDown { Location = new Point(18, 66), Size = new Size(320, 28), Minimum = 0, Maximum = 90, Value = 15 };
                var btn = new Button { Text = "Áp Dụng Ngay", Location = new Point(200, 115), Size = new Size(138, 36), BackColor = Color.FromArgb(245, 158, 11), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += (s, ev) =>
                {
                    int updated = DatabaseService.Instance.ApDungGiamGiaHangLoat(skus, num.Value);
                    MessageBox.Show($"Đã cập nhật mức giảm giá {num.Value}% cho {updated} mã giày!", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dlg.DialogResult = DialogResult.OK;
                    dlg.Close();
                };
                dlg.Controls.AddRange(new Control[] { lbl, num, btn });
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    LoadDataToGrid();
                }
            }
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            using (var dlg = new FormProductEdit())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    LoadDataToGrid();
                    _viewDashboard?.RefreshDashboard();
                }
            }
        }

        private void btnEditProduct_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedProduct();
            if (selected == null)
            {
                MessageBox.Show("Vui lòng chọn 1 sản phẩm cần cập nhật từ danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dlg = new FormProductEdit(selected))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    LoadDataToGrid();
                    _viewDashboard?.RefreshDashboard();
                }
            }
        }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedProduct();
            if (selected == null)
            {
                MessageBox.Show("Vui lòng chọn 1 sản phẩm cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa sản phẩm [{selected.MaGiay}] - {selected.TenGiay} không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                string err;
                if (DatabaseService.Instance.XoaGiay(selected.MaGiay, out err))
                {
                    MessageBox.Show("Đã xóa sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDataToGrid();
                    _viewDashboard?.RefreshDashboard();
                }
                else
                {
                    MessageBox.Show(err, "Lỗi xóa sản phẩm", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAdvFilter_Click(object sender, EventArgs e)
        {
            using (var dlg = new FormAdvancedFilter())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    if (dlg.IsFiltered)
                    {
                        _isAdvFilterActive = true;
                        _advSKU = dlg.FilterSKU;
                        _advCategory = dlg.FilterCategory;
                        _advPriceMin = dlg.FilterPriceMin;
                        _advPriceMax = dlg.FilterPriceMax;
                        _advDiscountMin = dlg.FilterDiscountMin;
                        _advStockMin = dlg.FilterStockMin;
                        _advStockMax = dlg.FilterStockMax;
                        _advSize = dlg.FilterSize;

                        btnAdvFilter.Text = "✓ Đang Lọc";
                        btnAdvFilter.BackColor = Color.FromArgb(14, 165, 233);
                        btnAdvFilter.ForeColor = Color.White;
                    }
                    else
                    {
                        _isAdvFilterActive = false;
                        btnAdvFilter.Text = "⚙️ Lọc Chi Tiết";
                        btnAdvFilter.BackColor = Color.FromArgb(226, 232, 240);
                        btnAdvFilter.ForeColor = Color.FromArgb(15, 23, 42);
                    }
                    LoadDataToGrid();
                }
            }
        }

        #region Navigation Menu Handlers
        private void ResetNavButtonsColor()
        {
            Color idleColor = Color.FromArgb(10, 16, 29);
            Color idleTextColor = Color.FromArgb(148, 163, 184);

            btnNavDashboard.BackColor = idleColor;
            btnNavDashboard.ForeColor = idleTextColor;

            btnNavProduct.BackColor = idleColor;
            btnNavProduct.ForeColor = idleTextColor;

            btnNavCategory.BackColor = idleColor;
            btnNavCategory.ForeColor = idleTextColor;

            btnNavOrder.BackColor = idleColor;
            btnNavOrder.ForeColor = idleTextColor;

            btnNavCustomer.BackColor = idleColor;
            btnNavCustomer.ForeColor = idleTextColor;

            btnNavReport.BackColor = idleColor;
            btnNavReport.ForeColor = idleTextColor;

            btnNavSetting.BackColor = idleColor;
            btnNavSetting.ForeColor = idleTextColor;
        }

        private void SetActiveNav(Button btn)
        {
            ResetNavButtonsColor();
            btn.BackColor = Color.FromArgb(14, 116, 144);
            btn.ForeColor = Color.White;
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            SetActiveNav(btnNavDashboard);
            lblHeaderTitle.Text = "Quản Lý Shop Giày Dép / Trung Tâm Điều Hành";
            ShowView(_viewDashboard);
            _viewDashboard.RefreshDashboard();
        }

        private void btnNavProduct_Click(object sender, EventArgs e)
        {
            SetActiveNav(btnNavProduct);
            lblHeaderTitle.Text = "Quản Lý Shop Giày Dép / Kho Sản Phẩm & Định Giá";
            ShowView(pnlViewProducts);
            LoadDataToGrid();
        }

        private void btnNavCategory_Click(object sender, EventArgs e)
        {
            SetActiveNav(btnNavCategory);
            lblHeaderTitle.Text = "Quản Lý Shop Giày Dép / Thể Loại Giày Dép (Yêu Cầu 1 & 4)";
            ShowView(_viewCategories);
            _viewCategories.LoadCategories();
        }

        private void btnNavOrder_Click(object sender, EventArgs e)
        {
            SetActiveNav(btnNavOrder);
            lblHeaderTitle.Text = "Quản Lý Shop Giày Dép / Bán Hàng & Hóa Đơn (Yêu Cầu 3)";
            ShowView(_viewOrders);
            _viewOrders.LoadOrders();
        }

        private void btnNavCustomer_Click(object sender, EventArgs e)
        {
            SetActiveNav(btnNavCustomer);
            lblHeaderTitle.Text = "Quản Lý Shop Giày Dép / Khách Hàng & Lịch Sử Mua (Yêu Cầu 6 & 7)";
            ShowView(_viewCustomers);
            _viewCustomers.LoadCustomers();
        }

        private void btnNavReport_Click(object sender, EventArgs e)
        {
            SetActiveNav(btnNavReport);
            lblHeaderTitle.Text = "Quản Lý Shop Giày Dép / Báo Cáo Kinh Doanh & Tồn Kho (Yêu Cầu 4 & 5)";
            ShowView(_viewReports);
            _viewReports.ExecuteQuery();
        }

        private void btnNavSetting_Click(object sender, EventArgs e)
        {
            SetActiveNav(btnNavSetting);
            lblHeaderTitle.Text = "Quản Lý Shop Giày Dép / Cấu Hình Chính Sách Quản Lý";
            ShowView(_viewSettings);
            _viewSettings.ShowLogin();
        }
        #endregion
    }
}
