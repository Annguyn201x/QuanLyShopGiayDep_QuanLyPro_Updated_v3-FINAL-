using System;
using System.Drawing;
using System.IO;
using System.Security.Cryptography;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using ứng_dụng_quản_lý_giày_dép.Services;

namespace ứng_dụng_quản_lý_giày_dép.Forms
{
    internal sealed class StoreSettings
    {
        public string StoreName { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string PasswordSalt { get; set; }
        public string PasswordHash { get; set; }
        public bool MustChangePassword { get; set; }

        // Chính sách vận hành dành cho Quản lý / Chủ shop
        public int LowStockThreshold { get; set; } = 2; // Ngưỡng cảnh báo tối thiểu theo từng Size (đôi/size)
        public decimal VipSpendThreshold { get; set; } = 5000000;
        public decimal VipDiscountPercent { get; set; } = 5; // % ưu đãi mặc định cho hạng VIP
        public decimal BulkDiscount3Pairs { get; set; } = 3;
        public decimal BulkDiscount5Pairs { get; set; } = 5;
        public decimal BulkDiscount10Pairs { get; set; } = 10;
        public string InvoiceFooterNote { get; set; } = "Hỗ trợ đổi size trong vòng 7 ngày (giữ nguyên tem mác và hộp).";
    }

    internal static class StoreSettingsStorage
    {
        private static readonly string Folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ShoeStoreManager");
        private static readonly string FilePath = Path.Combine(Folder, "settings.json");
        private static StoreSettings _settings;

        public static StoreSettings Settings
        {
            get
            {
                if (_settings == null) Load();
                return _settings;
            }
        }

        private static void Load()
        {
            Directory.CreateDirectory(Folder);
            if (File.Exists(FilePath))
            {
                try
                {
                    _settings = new JavaScriptSerializer().Deserialize<StoreSettings>(
                        File.ReadAllText(FilePath, System.Text.Encoding.UTF8));
                }
                catch { _settings = null; }
            }

            if (_settings == null || string.IsNullOrEmpty(_settings.PasswordHash))
            {
                _settings = new StoreSettings
                {
                    StoreName = "Shop Giày Dép",
                    Phone = "0909 123 456",
                    Address = "Đà Lạt, Lâm Đồng",
                    MustChangePassword = true,
                    LowStockThreshold = 2,
                    VipSpendThreshold = 5000000,
                    VipDiscountPercent = 5,
                    BulkDiscount3Pairs = 3,
                    BulkDiscount5Pairs = 5,
                    BulkDiscount10Pairs = 10,
                    InvoiceFooterNote = "Hỗ trợ đổi size trong vòng 7 ngày (giữ nguyên tem mác và hộp)."
                };
                SetPassword("123456");
                _settings.MustChangePassword = true;
                Save();
            }
            else
            {
                if (_settings.LowStockThreshold <= 0) _settings.LowStockThreshold = 2;
                if (_settings.VipSpendThreshold <= 0) _settings.VipSpendThreshold = 5000000;
                if (_settings.VipDiscountPercent < 0) _settings.VipDiscountPercent = 5;
                if (string.IsNullOrWhiteSpace(_settings.InvoiceFooterNote))
                    _settings.InvoiceFooterNote = "Hỗ trợ đổi size trong vòng 7 ngày (giữ nguyên tem mác và hộp).";
            }
        }

        public static bool VerifyPassword(string password)
        {
            var salt = Convert.FromBase64String(Settings.PasswordSalt);
            var expected = Convert.FromBase64String(Settings.PasswordHash);
            using (var derive = new Rfc2898DeriveBytes(password, salt, 120000))
            {
                var actual = derive.GetBytes(expected.Length);
                int diff = 0;
                for (int i = 0; i < expected.Length; i++) diff |= expected[i] ^ actual[i];
                return diff == 0;
            }
        }

        public static void SetPassword(string password)
        {
            var salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            using (var derive = new Rfc2898DeriveBytes(password, salt, 120000))
            {
                Settings.PasswordSalt = Convert.ToBase64String(salt);
                Settings.PasswordHash = Convert.ToBase64String(derive.GetBytes(32));
            }
            Settings.MustChangePassword = false;
        }

        public static void Save()
        {
            Directory.CreateDirectory(Folder);
            File.WriteAllText(FilePath, new JavaScriptSerializer().Serialize(Settings), System.Text.Encoding.UTF8);
        }
    }

    internal sealed class UserControlStoreSettings : UserControl
    {
        private readonly Panel _loginPanel = new Panel();
        private readonly Panel _loginCard = new Panel();
        private readonly Panel _settingsPanel = new Panel();
        private readonly TextBox _loginPassword = new TextBox();
        private readonly Label _loginHint = new Label();

        private readonly TextBox _storeName = new TextBox();
        private readonly TextBox _phone = new TextBox();
        private readonly TextBox _address = new TextBox();
        private readonly TextBox _invoiceFooterNote = new TextBox();

        private readonly TextBox _oldPassword = new TextBox();
        private readonly TextBox _newPassword = new TextBox();
        private readonly TextBox _confirmNewPassword = new TextBox();

        private readonly NumericUpDown _numLowStock = new NumericUpDown();
        private readonly NumericUpDown _numVipSpend = new NumericUpDown();
        private readonly NumericUpDown _numVipDiscount = new NumericUpDown();
        private readonly NumericUpDown _numDisc3 = new NumericUpDown();
        private readonly NumericUpDown _numDisc5 = new NumericUpDown();
        private readonly NumericUpDown _numDisc10 = new NumericUpDown();

        public event EventHandler SettingsSaved;

        public UserControlStoreSettings()
        {
            Dock = DockStyle.Fill;
            BackColor = Color.FromArgb(241, 245, 249);
            Font = new Font("Segoe UI", 10F);
            BuildLoginPanel();
            BuildSettingsPanel();
            Controls.Add(_settingsPanel);
            Controls.Add(_loginPanel);
            ShowLogin();
        }

        private void BuildLoginPanel()
        {
            _loginPanel.Dock = DockStyle.Fill;
            _loginPanel.BackColor = Color.FromArgb(241, 245, 249);
            _loginPanel.SizeChanged += (s, e) => CenterLoginCard();
            _loginCard.Size = new Size(450, 310);
            _loginCard.BackColor = Color.White;
            _loginCard.BorderStyle = BorderStyle.FixedSingle;
            _loginPanel.Controls.Add(_loginCard);

            var title = new Label { Text = "🔐 KHU VỰC QUẢN LÝ", Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(28, 24), AutoSize = true };
            var subtitle = new Label { Text = "Đăng nhập mật khẩu chủ shop để cấu hình chính sách giảm giá, ngưỡng cảnh báo kho và bảo mật.", Font = new Font("Segoe UI", 9.5F), ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(30, 68), Size = new Size(385, 42) };
            var passwordLabel = new Label { Text = "Mật khẩu Quản lý", Location = new Point(30, 128), AutoSize = true, ForeColor = Color.FromArgb(51, 65, 85) };
            _loginPassword.Location = new Point(30, 154);
            _loginPassword.Size = new Size(385, 30);
            _loginPassword.UseSystemPasswordChar = true;
            _loginPassword.Font = new Font("Segoe UI", 11F);
            _loginPassword.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) Login(); };
            _loginHint.Location = new Point(30, 192);
            _loginHint.Size = new Size(385, 35);
            _loginHint.ForeColor = Color.FromArgb(100, 116, 139);
            _loginHint.Font = new Font("Segoe UI", 8.5F);

            var login = new Button { Text = "Mở cấu hình", Location = new Point(280, 242), Size = new Size(135, 38), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(14, 165, 233), ForeColor = Color.White, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand };
            login.FlatAppearance.BorderSize = 0;
            login.Click += (s, e) => Login();
            _loginCard.Controls.AddRange(new Control[] { title, subtitle, passwordLabel, _loginPassword, _loginHint, login });
        }

        private void CenterLoginCard()
        {
            _loginCard.Location = new Point(Math.Max(0, (_loginPanel.ClientSize.Width - _loginCard.Width) / 2), Math.Max(0, (_loginPanel.ClientSize.Height - _loginCard.Height) / 2));
        }

        private void BuildSettingsPanel()
        {
            _settingsPanel.Dock = DockStyle.Fill;
            _settingsPanel.BackColor = Color.FromArgb(241, 245, 249);
            _settingsPanel.AutoScroll = true;
            _settingsPanel.Visible = false;

            // Sửa lỗi ký tự & bị ẩn trong WinForms bằng &&
            var title = new Label { Text = "⚙️ Cấu Hình Vận Hành && Chính Sách Cửa Hàng", Font = new Font("Segoe UI", 17F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(24, 14), AutoSize = true };
            var subtitle = new Label { Text = "Thiết lập thông tin hóa đơn, quy tắc ưu đãi VIP / mua nhiều, ngưỡng cảnh báo tồn kho theo từng Size và sao lưu dữ liệu.", Font = new Font("Segoe UI", 9.2F), ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(26, 48), AutoSize = true };
            _settingsPanel.Controls.Add(title);
            _settingsPanel.Controls.Add(subtitle);

            // Cột trái: Thông tin cửa hàng & Bảo mật + Sao lưu
            var storeGroup = new GroupBox { Text = "Thông tin cửa hàng && Chính sách đổi trả (In trên hóa đơn)", Location = new Point(24, 80), Size = new Size(490, 275), Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(2, 132, 199), BackColor = Color.White };
            AddLabel(storeGroup, "Tên cửa hàng:", 20, 28); AddField(storeGroup, _storeName, 20, 50, 445);
            AddLabel(storeGroup, "Số điện thoại:", 20, 86); AddField(storeGroup, _phone, 20, 108, 445);
            AddLabel(storeGroup, "Địa chỉ:", 20, 144); AddField(storeGroup, _address, 20, 166, 445);
            AddLabel(storeGroup, "Ghi chú chân hóa đơn (Chính sách đổi trả / bảo hành):", 20, 202);
            AddField(storeGroup, _invoiceFooterNote, 20, 224, 445);
            _settingsPanel.Controls.Add(storeGroup);

            var securityGroup = new GroupBox { Text = "Bảo mật tài khoản Quản lý && Sao lưu dữ liệu", Location = new Point(24, 366), Size = new Size(490, 210), Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(2, 132, 199), BackColor = Color.White };
            AddLabel(securityGroup, "Mật khẩu cũ (để trống nếu không đổi):", 20, 30);
            AddField(securityGroup, _oldPassword, 20, 52, 445);
            AddLabel(securityGroup, "Mật khẩu mới (>= 6 ký tự):", 20, 88);
            AddField(securityGroup, _newPassword, 20, 110, 212);
            AddLabel(securityGroup, "Nhập lại mật khẩu mới:", 252, 88);
            AddField(securityGroup, _confirmNewPassword, 252, 110, 213);

            _oldPassword.UseSystemPasswordChar = true;
            _newPassword.UseSystemPasswordChar = true;
            _confirmNewPassword.UseSystemPasswordChar = true;

            var btnBackup = new Button
            {
                Text = "💾 Sao Lưu Dữ Liệu (.json / .bak)",
                Location = new Point(20, 154),
                Size = new Size(245, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(51, 65, 85),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnBackup.FlatAppearance.BorderSize = 0;
            btnBackup.Click += BtnBackup_Click;

            var lblBackupHint = new Label
            {
                Text = "Sao lưu sổ sách ra ổ đĩa khác / USB để tránh mất dữ liệu.",
                Location = new Point(272, 156),
                Size = new Size(198, 36),
                Font = new Font("Segoe UI", 8.2F),
                ForeColor = Color.FromArgb(100, 116, 139)
            };

            securityGroup.Controls.Add(btnBackup);
            securityGroup.Controls.Add(lblBackupHint);
            _settingsPanel.Controls.Add(securityGroup);

            // Cột phải: Chính sách Quản lý Kho, VIP & Giảm giá mua nhiều (Sửa && hiển thị đúng dấu &)
            var policyGroup = new GroupBox { Text = "Chính sách Quản lý Kho, VIP && Giảm giá mua nhiều", Location = new Point(534, 80), Size = new Size(490, 430), Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(16, 185, 129), BackColor = Color.White };

            AddLabel(policyGroup, "Ngưỡng cảnh báo tối thiểu theo từng Size (số đôi/size):", 20, 32);
            SetupNumeric(_numLowStock, 20, 56, 160, 1, 100, 1);
            policyGroup.Controls.Add(new Label
            {
                Text = "(Dưới mức này theo từng Size sẽ báo nhập hàng tránh gãy size)",
                Location = new Point(190, 60),
                Size = new Size(285, 24),
                Font = new Font("Segoe UI", 8.3F, FontStyle.Italic),
                ForeColor = Color.FromArgb(100, 116, 139)
            });

            AddLabel(policyGroup, "Mức chi tiêu tích lũy đạt hạng Khách VIP (VNĐ):", 20, 96);
            SetupNumeric(_numVipSpend, 20, 120, 220, 500000, 500000000, 500000);
            _numVipSpend.ThousandsSeparator = true;

            AddLabel(policyGroup, "% Ưu đãi mặc định dành riêng cho hạng Khách VIP (%):", 20, 160);
            SetupNumeric(_numVipDiscount, 20, 184, 160, 0, 50, 1);
            policyGroup.Controls.Add(new Label
            {
                Text = "(Tự động cộng thêm ưu đãi khi khách đạt hạng VIP)",
                Location = new Point(190, 188),
                Size = new Size(285, 24),
                Font = new Font("Segoe UI", 8.3F, FontStyle.Italic),
                ForeColor = Color.FromArgb(100, 116, 139)
            });

            AddLabel(policyGroup, "Giảm giá tự động khi khách mua từ 3 đôi trở lên (%):", 20, 224);
            SetupNumeric(_numDisc3, 20, 248, 160, 0, 100, 1);

            AddLabel(policyGroup, "Giảm giá tự động khi khách mua từ 5 đôi trở lên (%):", 20, 288);
            SetupNumeric(_numDisc5, 20, 312, 160, 0, 100, 1);

            AddLabel(policyGroup, "Giảm giá tự động khi khách mua từ 10 đôi trở lên (%):", 20, 352);
            SetupNumeric(_numDisc10, 20, 376, 160, 0, 100, 1);

            policyGroup.Controls.Add(_numLowStock);
            policyGroup.Controls.Add(_numVipSpend);
            policyGroup.Controls.Add(_numVipDiscount);
            policyGroup.Controls.Add(_numDisc3);
            policyGroup.Controls.Add(_numDisc5);
            policyGroup.Controls.Add(_numDisc10);
            _settingsPanel.Controls.Add(policyGroup);

            var save = new Button { Text = "💾 Lưu Toàn Bộ Cấu Hình", Location = new Point(794, 528), Size = new Size(230, 46), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(16, 185, 129), ForeColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Cursor = Cursors.Hand };
            save.FlatAppearance.BorderSize = 0;
            save.Click += SaveSettings;
            _settingsPanel.Controls.Add(save);
        }

        private void BtnBackup_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = "Chọn nơi lưu bản sao lưu dữ liệu cửa hàng";
                sfd.Filter = "Bản sao lưu dữ liệu (*.bak)|*.bak|Tập tin JSON (*.json)|*.json";
                sfd.FileName = $"Backup_ShopGiayDep_{DateTime.Now:yyyyMMdd_HHmmss}.bak";

                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        DatabaseService.Instance.SaveData();
                        string sourceDataFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "shoestore_manager_data.json");
                        if (File.Exists(sourceDataFile))
                        {
                            File.Copy(sourceDataFile, sfd.FileName, true);
                            MessageBox.Show(this,
                                $"Đã sao lưu toàn bộ dữ liệu sản phẩm, hóa đơn và khách hàng thành công tại:\n{sfd.FileName}",
                                "Sao Lưu Thành Công",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show(this, "Không tìm thấy tệp dữ liệu gốc để sao lưu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(this, "Lỗi khi sao lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void SetupNumeric(NumericUpDown num, int x, int y, int width, decimal min, decimal max, decimal inc)
        {
            num.Location = new Point(x, y);
            num.Size = new Size(width, 28);
            num.Minimum = min;
            num.Maximum = max;
            num.Increment = inc;
            num.Font = new Font("Segoe UI", 10F);
        }

        public void ShowLogin()
        {
            _settingsPanel.Visible = false;
            _loginPanel.Visible = true;
            _loginPassword.Clear();
            _loginHint.Text = StoreSettingsStorage.Settings.MustChangePassword
                ? "Mật khẩu mặc định ban đầu: 123456"
                : "Nhập mật khẩu quản lý để mở cấu hình hệ thống.";
            _loginPanel.BringToFront();
            CenterLoginCard();
        }

        private void Login()
        {
            if (!StoreSettingsStorage.VerifyPassword(_loginPassword.Text))
            {
                MessageBox.Show(this, "Mật khẩu không đúng.", "Không thể đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _loginPassword.SelectAll();
                _loginPassword.Focus();
                return;
            }
            var s = StoreSettingsStorage.Settings;
            _storeName.Text = s.StoreName ?? "";
            _phone.Text = s.Phone ?? "";
            _address.Text = s.Address ?? "";
            _invoiceFooterNote.Text = s.InvoiceFooterNote ?? "Hỗ trợ đổi size trong vòng 7 ngày (giữ nguyên tem mác và hộp).";
            _numLowStock.Value = Math.Max(1, Math.Min(100, s.LowStockThreshold));
            _numVipSpend.Value = Math.Max(500000, Math.Min(500000000, s.VipSpendThreshold));
            _numVipDiscount.Value = Math.Max(0, Math.Min(50, s.VipDiscountPercent));
            _numDisc3.Value = Math.Max(0, Math.Min(100, s.BulkDiscount3Pairs));
            _numDisc5.Value = Math.Max(0, Math.Min(100, s.BulkDiscount5Pairs));
            _numDisc10.Value = Math.Max(0, Math.Min(100, s.BulkDiscount10Pairs));
            _oldPassword.Clear();
            _newPassword.Clear();
            _confirmNewPassword.Clear();
            _loginPanel.Visible = false;
            _settingsPanel.Visible = true;
            _settingsPanel.BringToFront();
        }

        private void AddLabel(Control parent, string text, int x, int y)
        {
            parent.Controls.Add(new Label { Text = text, Location = new Point(x, y), AutoSize = true, ForeColor = Color.FromArgb(51, 65, 85), Font = new Font("Segoe UI", 9F) });
        }

        private void AddField(Control parent, TextBox field, int x, int y, int width)
        {
            field.Location = new Point(x, y);
            field.Size = new Size(width, 28);
            field.BackColor = Color.White;
            field.ForeColor = Color.FromArgb(15, 23, 42);
            field.BorderStyle = BorderStyle.FixedSingle;
            field.Font = new Font("Segoe UI", 9.8F);
            parent.Controls.Add(field);
        }

        private void SaveSettings(object sender, EventArgs e)
        {
            string oldPassword = _oldPassword.Text;
            string newPassword = _newPassword.Text;
            string confirmPassword = _confirmNewPassword.Text;
            bool changingPassword = oldPassword.Length > 0 || newPassword.Length > 0 || confirmPassword.Length > 0;
            if (changingPassword)
            {
                if (!StoreSettingsStorage.VerifyPassword(oldPassword))
                {
                    MessageBox.Show(this, "Mật khẩu cũ không đúng.", "Không thể đổi mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _oldPassword.Focus();
                    return;
                }
                if (newPassword.Length < 6)
                {
                    MessageBox.Show(this, "Mật khẩu mới cần có ít nhất 6 ký tự.", "Mật khẩu chưa đủ dài", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _newPassword.Focus();
                    return;
                }
                if (newPassword != confirmPassword)
                {
                    MessageBox.Show(this, "Mật khẩu mới và Nhập lại mật khẩu mới không khớp!", "Lỗi xác nhận mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _confirmNewPassword.SelectAll();
                    _confirmNewPassword.Focus();
                    return;
                }
                StoreSettingsStorage.SetPassword(newPassword);
            }

            var s = StoreSettingsStorage.Settings;
            s.StoreName = string.IsNullOrWhiteSpace(_storeName.Text) ? "Shop Giày Dép" : _storeName.Text.Trim();
            s.Phone = _phone.Text.Trim();
            s.Address = _address.Text.Trim();
            s.InvoiceFooterNote = _invoiceFooterNote.Text.Trim();
            s.LowStockThreshold = (int)_numLowStock.Value;
            s.VipSpendThreshold = _numVipSpend.Value;
            s.VipDiscountPercent = _numVipDiscount.Value;
            s.BulkDiscount3Pairs = _numDisc3.Value;
            s.BulkDiscount5Pairs = _numDisc5.Value;
            s.BulkDiscount10Pairs = _numDisc10.Value;
            StoreSettingsStorage.Save();

            DatabaseService.Instance.SyncAllStockStatuses();
            DatabaseService.Instance.SaveData();

            _oldPassword.Clear();
            _newPassword.Clear();
            _confirmNewPassword.Clear();
            MessageBox.Show(this, "Đã lưu cấu hình vận hành và cập nhật trạng thái tồn kho toàn hệ thống!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            SettingsSaved?.Invoke(this, EventArgs.Empty);
        }
    }
}
