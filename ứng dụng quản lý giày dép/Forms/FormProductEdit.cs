using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ứng_dụng_quản_lý_giày_dép.Helpers;
using ứng_dụng_quản_lý_giày_dép.Models;
using ứng_dụng_quản_lý_giày_dép.Services;

namespace ứng_dụng_quản_lý_giày_dép.Forms
{
    public partial class FormProductEdit : Form
    {
        public GiayDep ProductData { get; private set; }
        private readonly bool _isEditMode;

        public FormProductEdit(GiayDep product = null)
        {
            InitializeComponent();
            _isEditMode = (product != null);
            ProductData = product ?? new GiayDep();

            InitControls();
            ApplyLightTheme();
        }

        private void ApplyLightTheme()
        {
            BackColor = Color.FromArgb(248, 250, 252);
            ApplyLightThemeToControls(this);
        }

        private void ApplyLightThemeToControls(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is Panel || control is GroupBox)
                    control.BackColor = Color.White;
                else if (control is TextBox || control is ComboBox || control is NumericUpDown)
                {
                    control.BackColor = Color.White;
                    control.ForeColor = Color.FromArgb(15, 23, 42);
                }
                else if (control is Label && control.ForeColor.R + control.ForeColor.G + control.ForeColor.B > 600)
                    control.ForeColor = Color.FromArgb(71, 85, 105);

                ApplyLightThemeToControls(control);
            }
        }

        private void InitControls()
        {
            this.Text = _isEditMode ? "Cập Nhật Thông Tin Giày Dép" : "Thêm Sản Phẩm Mới";
            lblTitle.Text = _isEditMode ? "✏️ CẬP NHẬT SẢN PHẨM" : "➕ THÊM SẢN PHẨM MỚI";

            // Load Categories
            cmbCategory.Items.Clear();
            var categories = DatabaseService.Instance.LoaiGiayDeps;
            foreach (var cat in categories)
            {
                cmbCategory.Items.Add(new ComboBoxItem { Text = cat.TenLoai, Value = cat.MaLoai });
            }

            if (_isEditMode)
            {
                txtSKU.Text = ProductData.MaGiay;
                txtSKU.ReadOnly = true;
                txtSKU.BackColor = Color.FromArgb(40, 50, 70);

                txtName.Text = ProductData.TenGiay;
                txtColor.Text = ProductData.MauSac;
                numSize.Value = ProductData.Size > 0 ? ProductData.Size : 40;
                numStock.Value = ProductData.SoLuongTon;
                numImportPrice.Value = ProductData.GiaNhap;
                numSellPrice.Value = ProductData.GiaBan;
                numDiscount.Value = ProductData.TiLeGiamGia;
                txtDescription.Text = ProductData.MoTa;

                for (int i = 0; i < cmbCategory.Items.Count; i++)
                {
                    if (((ComboBoxItem)cmbCategory.Items[i]).Value == ProductData.MaLoai)
                    {
                        cmbCategory.SelectedIndex = i;
                        break;
                    }
                }
            }
            else
            {
                txtSKU.Text = "SKU-" + (DatabaseService.Instance.DanhSachGiay.Count + 1).ToString("D3");
                numSize.Value = 40;
                numStock.Value = 10;
                numImportPrice.Value = 500000;
                numSellPrice.Value = 750000;
                numDiscount.Value = 0;
                if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string sku = txtSKU.Text.Trim();
            string name = txtName.Text.Trim();

            if (string.IsNullOrEmpty(sku))
            {
                MessageBox.Show("Vui lòng nhập Mã giày (SKU)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSKU.Focus();
                return;
            }

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Vui lòng nhập Tên giày!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (cmbCategory.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn Loại giày!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategory.Focus();
                return;
            }

            string catId = ((ComboBoxItem)cmbCategory.SelectedItem).Value;

            ProductData.MaGiay = sku;
            ProductData.TenGiay = name;
            ProductData.MaLoai = catId;
            ProductData.MauSac = txtColor.Text.Trim();
            ProductData.Size = (int)numSize.Value;
            ProductData.SoLuongTon = (int)numStock.Value;
            ProductData.GiaNhap = numImportPrice.Value;
            ProductData.GiaBan = numSellPrice.Value;
            ProductData.TiLeGiamGia = numDiscount.Value;
            ProductData.MoTa = txtDescription.Text.Trim();
            ProductData.CapNhatTrangThai();

            string err;
            bool success;
            if (_isEditMode)
            {
                success = DatabaseService.Instance.CapNhatGiay(ProductData, out err);
            }
            else
            {
                success = DatabaseService.Instance.ThemGiay(ProductData, out err);
            }

            if (!success)
            {
                MessageBox.Show(err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(_isEditMode ? "Cập nhật sản phẩm thành công!" : "Thêm sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }

    public class ComboBoxItem
    {
        public string Text { get; set; }
        public string Value { get; set; }
        public override string ToString() => Text;
    }
}
