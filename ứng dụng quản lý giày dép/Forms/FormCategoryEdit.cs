using System;
using System.Drawing;
using System.Windows.Forms;
using ứng_dụng_quản_lý_giày_dép.Models;
using ứng_dụng_quản_lý_giày_dép.Services;

namespace ứng_dụng_quản_lý_giày_dép.Forms
{
    public partial class FormCategoryEdit : Form
    {
        public LoaiGiayDep CategoryData { get; private set; }
        private readonly bool _isEditMode;

        public FormCategoryEdit(LoaiGiayDep category = null)
        {
            InitializeComponent();
            _isEditMode = (category != null);
            CategoryData = category ?? new LoaiGiayDep();

            InitControls();
        }

        private void InitControls()
        {
            this.Text = _isEditMode ? "Cập Nhật Loại Giày Dép" : "Thêm Loại Giày Dép Mới";
            lblTitle.Text = _isEditMode ? "✏️ CẬP NHẬT LOẠI GIÀY DÉP" : "➕ THÊM LOẠI GIÀY DÉP MỚI";

            if (_isEditMode)
            {
                txtCode.Text = CategoryData.MaLoai;
                txtCode.ReadOnly = true;
                txtCode.BackColor = Color.FromArgb(40, 50, 70);
                txtName.Text = CategoryData.TenLoai;
                txtDescription.Text = CategoryData.MoTa;
            }
            else
            {
                txtCode.Text = "L0" + (DatabaseService.Instance.LoaiGiayDeps.Count + 1);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string code = txtCode.Text.Trim();
            string name = txtName.Text.Trim();

            if (string.IsNullOrEmpty(code))
            {
                MessageBox.Show("Vui lòng nhập Mã loại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCode.Focus();
                return;
            }

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Vui lòng nhập Tên loại giày dép!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            CategoryData.MaLoai = code;
            CategoryData.TenLoai = name;
            CategoryData.MoTa = txtDescription.Text.Trim();

            string err;
            bool success;
            if (_isEditMode)
            {
                success = DatabaseService.Instance.CapNhatLoai(CategoryData, out err);
            }
            else
            {
                success = DatabaseService.Instance.ThemLoai(CategoryData, out err);
            }

            if (!success)
            {
                MessageBox.Show(err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(_isEditMode ? "Cập nhật loại giày dép thành công!" : "Thêm loại giày dép thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
