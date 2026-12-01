namespace ứng_dụng_quản_lý_giày_dép
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnNavSetting = new System.Windows.Forms.Button();
            this.btnNavReport = new System.Windows.Forms.Button();
            this.btnNavCustomer = new System.Windows.Forms.Button();
            this.btnNavOrder = new System.Windows.Forms.Button();
            this.btnNavCategory = new System.Windows.Forms.Button();
            this.btnNavProduct = new System.Windows.Forms.Button();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.pnlBrand = new System.Windows.Forms.Panel();
            this.lblBrandSubtitle = new System.Windows.Forms.Label();
            this.lblBrandTitle = new System.Windows.Forms.Label();
            this.lblBrandIcon = new System.Windows.Forms.Label();
            this.pnlSidebarSearch = new System.Windows.Forms.Panel();
            this.txtSidebarSearch = new System.Windows.Forms.TextBox();
            this.lblSidebarSearchIcon = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblNotification = new System.Windows.Forms.Label();
            this.lblAdminName = new System.Windows.Forms.Label();
            this.lblAdminAvatar = new System.Windows.Forms.Label();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.pnlBottomStatus = new System.Windows.Forms.Panel();
            this.lblStatusTopic = new System.Windows.Forms.Label();
            this.lblStatusLive = new System.Windows.Forms.Label();
            this.pnlMainContent = new System.Windows.Forms.Panel();
            this.pnlViewProducts = new System.Windows.Forms.Panel();
            this.pnlProductFooter = new System.Windows.Forms.Panel();
            this.lblLowStockAlert = new System.Windows.Forms.Label();
            this.lblTotalStock = new System.Windows.Forms.Label();
            this.lblPagination = new System.Windows.Forms.Label();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.pnlProductToolbar = new System.Windows.Forms.Panel();
            this.btnAdvFilter = new System.Windows.Forms.Button();
            this.cmbStatusFilter = new System.Windows.Forms.ComboBox();
            this.cmbCategoryFilter = new System.Windows.Forms.ComboBox();
            this.txtProductSearch = new System.Windows.Forms.TextBox();
            this.btnDeleteProduct = new System.Windows.Forms.Button();
            this.btnEditProduct = new System.Windows.Forms.Button();
            this.btnAddProduct = new System.Windows.Forms.Button();
            this.lblProductPageTitle = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.pnlBrand.SuspendLayout();
            this.pnlSidebarSearch.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlBottomStatus.SuspendLayout();
            this.pnlMainContent.SuspendLayout();
            this.pnlViewProducts.SuspendLayout();
            this.pnlProductFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.pnlProductToolbar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(16)))), ((int)(((byte)(29)))));
            this.pnlSidebar.Controls.Add(this.btnNavSetting);
            this.pnlSidebar.Controls.Add(this.btnNavReport);
            this.pnlSidebar.Controls.Add(this.btnNavCustomer);
            this.pnlSidebar.Controls.Add(this.btnNavOrder);
            this.pnlSidebar.Controls.Add(this.btnNavCategory);
            this.pnlSidebar.Controls.Add(this.btnNavProduct);
            this.pnlSidebar.Controls.Add(this.btnNavDashboard);
            this.pnlSidebar.Controls.Add(this.pnlBrand);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(220, 720);
            this.pnlSidebar.TabIndex = 0;
            // 
            // btnNavSetting
            // 
            this.btnNavSetting.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavSetting.FlatAppearance.BorderSize = 0;
            this.btnNavSetting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavSetting.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavSetting.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.btnNavSetting.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavSetting.Location = new System.Drawing.Point(0, 353);
            this.btnNavSetting.Name = "btnNavSetting";
            this.btnNavSetting.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnNavSetting.Size = new System.Drawing.Size(220, 48);
            this.btnNavSetting.TabIndex = 8;
            this.btnNavSetting.Text = "⚙️   Cài đặt";
            this.btnNavSetting.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavSetting.UseVisualStyleBackColor = true;
            this.btnNavSetting.Click += new System.EventHandler(this.btnNavSetting_Click);
            // 
            // btnNavReport
            // 
            this.btnNavReport.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavReport.FlatAppearance.BorderSize = 0;
            this.btnNavReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavReport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavReport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.btnNavReport.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavReport.Location = new System.Drawing.Point(0, 305);
            this.btnNavReport.Name = "btnNavReport";
            this.btnNavReport.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnNavReport.Size = new System.Drawing.Size(220, 48);
            this.btnNavReport.TabIndex = 7;
            this.btnNavReport.Text = "📊   Báo cáo";
            this.btnNavReport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavReport.UseVisualStyleBackColor = true;
            this.btnNavReport.Click += new System.EventHandler(this.btnNavReport_Click);
            // 
            // btnNavCustomer
            // 
            this.btnNavCustomer.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavCustomer.FlatAppearance.BorderSize = 0;
            this.btnNavCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavCustomer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.btnNavCustomer.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavCustomer.Location = new System.Drawing.Point(0, 257);
            this.btnNavCustomer.Name = "btnNavCustomer";
            this.btnNavCustomer.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnNavCustomer.Size = new System.Drawing.Size(220, 48);
            this.btnNavCustomer.TabIndex = 6;
            this.btnNavCustomer.Text = "👥   Khách hàng";
            this.btnNavCustomer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavCustomer.UseVisualStyleBackColor = true;
            this.btnNavCustomer.Click += new System.EventHandler(this.btnNavCustomer_Click);
            // 
            // btnNavOrder
            // 
            this.btnNavOrder.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavOrder.FlatAppearance.BorderSize = 0;
            this.btnNavOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavOrder.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavOrder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.btnNavOrder.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavOrder.Location = new System.Drawing.Point(0, 209);
            this.btnNavOrder.Name = "btnNavOrder";
            this.btnNavOrder.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnNavOrder.Size = new System.Drawing.Size(220, 48);
            this.btnNavOrder.TabIndex = 5;
            this.btnNavOrder.Text = "🛒   Đơn hàng";
            this.btnNavOrder.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavOrder.UseVisualStyleBackColor = true;
            this.btnNavOrder.Click += new System.EventHandler(this.btnNavOrder_Click);
            // 
            // btnNavCategory
            // 
            this.btnNavCategory.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavCategory.FlatAppearance.BorderSize = 0;
            this.btnNavCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavCategory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.btnNavCategory.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavCategory.Location = new System.Drawing.Point(0, 161);
            this.btnNavCategory.Name = "btnNavCategory";
            this.btnNavCategory.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnNavCategory.Size = new System.Drawing.Size(220, 48);
            this.btnNavCategory.TabIndex = 4;
            this.btnNavCategory.Text = "🏷️   Loại giày dép";
            this.btnNavCategory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavCategory.UseVisualStyleBackColor = true;
            this.btnNavCategory.Click += new System.EventHandler(this.btnNavCategory_Click);
            // 
            // btnNavProduct
            // 
            this.btnNavProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(116)))), ((int)(((byte)(144)))));
            this.btnNavProduct.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavProduct.FlatAppearance.BorderSize = 0;
            this.btnNavProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavProduct.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavProduct.ForeColor = System.Drawing.Color.White;
            this.btnNavProduct.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavProduct.Location = new System.Drawing.Point(0, 113);
            this.btnNavProduct.Name = "btnNavProduct";
            this.btnNavProduct.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnNavProduct.Size = new System.Drawing.Size(220, 48);
            this.btnNavProduct.TabIndex = 3;
            this.btnNavProduct.Text = "👟   Sản phẩm";
            this.btnNavProduct.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavProduct.UseVisualStyleBackColor = false;
            this.btnNavProduct.Click += new System.EventHandler(this.btnNavProduct_Click);
            // 
            // btnNavDashboard
            // 
            this.btnNavDashboard.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavDashboard.FlatAppearance.BorderSize = 0;
            this.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.btnNavDashboard.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.Location = new System.Drawing.Point(0, 65);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnNavDashboard.Size = new System.Drawing.Size(220, 48);
            this.btnNavDashboard.TabIndex = 2;
            this.btnNavDashboard.Text = "🏠   Dashboard";
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.UseVisualStyleBackColor = true;
            this.btnNavDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);
            // 
            // pnlBrand
            // 
            this.pnlBrand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(12)))), ((int)(((byte)(22)))));
            this.pnlBrand.Controls.Add(this.lblBrandSubtitle);
            this.pnlBrand.Controls.Add(this.lblBrandTitle);
            this.pnlBrand.Controls.Add(this.lblBrandIcon);
            this.pnlBrand.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBrand.Location = new System.Drawing.Point(0, 0);
            this.pnlBrand.Name = "pnlBrand";
            this.pnlBrand.Size = new System.Drawing.Size(220, 65);
            this.pnlBrand.TabIndex = 0;
            // 
            // lblBrandSubtitle
            // 
            this.lblBrandSubtitle.AutoSize = true;
            this.lblBrandSubtitle.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrandSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblBrandSubtitle.Location = new System.Drawing.Point(54, 37);
            this.lblBrandSubtitle.Name = "lblBrandSubtitle";
            this.lblBrandSubtitle.Size = new System.Drawing.Size(89, 12);
            this.lblBrandSubtitle.TabIndex = 2;
            this.lblBrandSubtitle.Text = "Inventory Manager";
            // 
            // lblBrandTitle
            // 
            this.lblBrandTitle.AutoSize = true;
            this.lblBrandTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrandTitle.ForeColor = System.Drawing.Color.White;
            this.lblBrandTitle.Location = new System.Drawing.Point(52, 14);
            this.lblBrandTitle.Name = "lblBrandTitle";
            this.lblBrandTitle.Size = new System.Drawing.Size(114, 19);
            this.lblBrandTitle.TabIndex = 1;
            this.lblBrandTitle.Text = "SHOP GIÀY DÉP";
            // 
            // lblBrandIcon
            // 
            this.lblBrandIcon.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrandIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.lblBrandIcon.Location = new System.Drawing.Point(8, 12);
            this.lblBrandIcon.Name = "lblBrandIcon";
            this.lblBrandIcon.Size = new System.Drawing.Size(42, 42);
            this.lblBrandIcon.TabIndex = 0;
            this.lblBrandIcon.Text = "💠";
            this.lblBrandIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlSidebarSearch
            // 
            this.pnlSidebarSearch.Controls.Add(this.txtSidebarSearch);
            this.pnlSidebarSearch.Controls.Add(this.lblSidebarSearchIcon);
            this.pnlSidebarSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSidebarSearch.Location = new System.Drawing.Point(0, 65);
            this.pnlSidebarSearch.Name = "pnlSidebarSearch";
            this.pnlSidebarSearch.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.pnlSidebarSearch.Size = new System.Drawing.Size(220, 42);
            this.pnlSidebarSearch.TabIndex = 1;
            // 
            // txtSidebarSearch
            // 
            this.txtSidebarSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(29)))), ((int)(((byte)(44)))));
            this.txtSidebarSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSidebarSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSidebarSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSidebarSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.txtSidebarSearch.Location = new System.Drawing.Point(12, 6);
            this.txtSidebarSearch.Name = "txtSidebarSearch";
            this.txtSidebarSearch.Size = new System.Drawing.Size(196, 23);
            this.txtSidebarSearch.TabIndex = 0;
            this.txtSidebarSearch.Text = " 🔍 Search";
            // 
            // lblSidebarSearchIcon
            // 
            this.lblSidebarSearchIcon.AutoSize = true;
            this.lblSidebarSearchIcon.Location = new System.Drawing.Point(0, 0);
            this.lblSidebarSearchIcon.Name = "lblSidebarSearchIcon";
            this.lblSidebarSearchIcon.Size = new System.Drawing.Size(0, 13);
            this.lblSidebarSearchIcon.TabIndex = 1;
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(23)))), ((int)(((byte)(38)))));
            this.pnlHeader.Controls.Add(this.lblNotification);
            this.pnlHeader.Controls.Add(this.lblAdminName);
            this.pnlHeader.Controls.Add(this.lblAdminAvatar);
            this.pnlHeader.Controls.Add(this.lblHeaderTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(220, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1060, 56);
            this.pnlHeader.TabIndex = 1;
            // 
            // lblNotification
            // 
            this.lblNotification.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNotification.AutoSize = true;
            this.lblNotification.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblNotification.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNotification.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.lblNotification.Location = new System.Drawing.Point(1015, 14);
            this.lblNotification.Name = "lblNotification";
            this.lblNotification.Size = new System.Drawing.Size(32, 21);
            this.lblNotification.TabIndex = 3;
            this.lblNotification.Text = "🔔";
            // 
            // lblAdminName
            // 
            this.lblAdminName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAdminName.AutoSize = true;
            this.lblAdminName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdminName.ForeColor = System.Drawing.Color.White;
            this.lblAdminName.Location = new System.Drawing.Point(850, 18);
            this.lblAdminName.Name = "lblAdminName";
            this.lblAdminName.Size = new System.Drawing.Size(143, 17);
            this.lblAdminName.TabIndex = 2;
            this.lblAdminName.Text = "Quản trị viên - Admin";
            // 
            // lblAdminAvatar
            // 
            this.lblAdminAvatar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAdminAvatar.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdminAvatar.Location = new System.Drawing.Point(815, 12);
            this.lblAdminAvatar.Name = "lblAdminAvatar";
            this.lblAdminAvatar.Size = new System.Drawing.Size(32, 32);
            this.lblAdminAvatar.TabIndex = 1;
            this.lblAdminAvatar.Text = "👤";
            this.lblAdminAvatar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(20, 14);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(179, 21);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Quản Lý Kho Giày Dép";
            // 
            // pnlBottomStatus
            // 
            this.pnlBottomStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(16)))), ((int)(((byte)(29)))));
            this.pnlBottomStatus.Controls.Add(this.lblStatusTopic);
            this.pnlBottomStatus.Controls.Add(this.lblStatusLive);
            this.pnlBottomStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottomStatus.Location = new System.Drawing.Point(220, 690);
            this.pnlBottomStatus.Name = "pnlBottomStatus";
            this.pnlBottomStatus.Size = new System.Drawing.Size(1060, 30);
            this.pnlBottomStatus.TabIndex = 2;
            // 
            // lblStatusTopic
            // 
            this.lblStatusTopic.AutoSize = true;
            this.lblStatusTopic.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatusTopic.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblStatusTopic.Location = new System.Drawing.Point(15, 5);
            this.lblStatusTopic.Name = "lblStatusTopic";
            this.lblStatusTopic.Size = new System.Drawing.Size(371, 15);
            this.lblStatusTopic.TabIndex = 1;
            this.lblStatusTopic.Text = "📌 Đề tài số 10: Quản Lý Shop Giày Dép (C# Windows Forms .NET 4.8)";
            // 
            // lblStatusLive
            // 
            this.lblStatusLive.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatusLive.AutoSize = true;
            this.lblStatusLive.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatusLive.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.lblStatusLive.Location = new System.Drawing.Point(900, 5);
            this.lblStatusLive.Name = "lblStatusLive";
            this.lblStatusLive.Size = new System.Drawing.Size(144, 15);
            this.lblStatusLive.TabIndex = 0;
            this.lblStatusLive.Text = "🟢 Đang hoạt động: 24/7";
            // 
            // pnlMainContent
            // 
            this.pnlMainContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlMainContent.Controls.Add(this.pnlViewProducts);
            this.pnlMainContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainContent.Location = new System.Drawing.Point(220, 56);
            this.pnlMainContent.Name = "pnlMainContent";
            this.pnlMainContent.Padding = new System.Windows.Forms.Padding(18);
            this.pnlMainContent.Size = new System.Drawing.Size(1060, 634);
            this.pnlMainContent.TabIndex = 3;
            // 
            // pnlViewProducts
            // 
            this.pnlViewProducts.Controls.Add(this.pnlProductFooter);
            this.pnlViewProducts.Controls.Add(this.dgvProducts);
            this.pnlViewProducts.Controls.Add(this.pnlProductToolbar);
            this.pnlViewProducts.Controls.Add(this.lblProductPageTitle);
            this.pnlViewProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlViewProducts.Location = new System.Drawing.Point(18, 18);
            this.pnlViewProducts.Name = "pnlViewProducts";
            this.pnlViewProducts.Size = new System.Drawing.Size(1024, 598);
            this.pnlViewProducts.TabIndex = 0;
            // 
            // pnlProductFooter
            // 
            this.pnlProductFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(29)))), ((int)(((byte)(44)))));
            this.pnlProductFooter.Controls.Add(this.lblLowStockAlert);
            this.pnlProductFooter.Controls.Add(this.lblTotalStock);
            this.pnlProductFooter.Controls.Add(this.lblPagination);
            this.pnlProductFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlProductFooter.Location = new System.Drawing.Point(0, 553);
            this.pnlProductFooter.Name = "pnlProductFooter";
            this.pnlProductFooter.Size = new System.Drawing.Size(1024, 45);
            this.pnlProductFooter.TabIndex = 3;
            // 
            // lblLowStockAlert
            // 
            this.lblLowStockAlert.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLowStockAlert.AutoSize = true;
            this.lblLowStockAlert.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLowStockAlert.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.lblLowStockAlert.Location = new System.Drawing.Point(820, 13);
            this.lblLowStockAlert.Name = "lblLowStockAlert";
            this.lblLowStockAlert.Size = new System.Drawing.Size(153, 15);
            this.lblLowStockAlert.TabIndex = 2;
            this.lblLowStockAlert.Text = "🔴 Low Stock Alert: 25 đôi";
            // 
            // lblTotalStock
            // 
            this.lblTotalStock.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalStock.AutoSize = true;
            this.lblTotalStock.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblTotalStock.Location = new System.Drawing.Point(630, 13);
            this.lblTotalStock.Name = "lblTotalStock";
            this.lblTotalStock.Size = new System.Drawing.Size(130, 15);
            this.lblTotalStock.TabIndex = 1;
            this.lblTotalStock.Text = "Total Stock: 3300 kiện";
            // 
            // lblPagination
            // 
            this.lblPagination.AutoSize = true;
            this.lblPagination.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblPagination.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPagination.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.lblPagination.Location = new System.Drawing.Point(15, 12);
            this.lblPagination.Name = "lblPagination";
            this.lblPagination.Size = new System.Drawing.Size(193, 17);
            this.lblPagination.TabIndex = 0;
            this.lblPagination.Text = "⏮  ◀   1   2   3   4   5   ▶  ⏭";
            // 
            // dgvProducts
            // 
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProducts.Location = new System.Drawing.Point(0, 88);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.RowHeadersWidth = 51;
            this.dgvProducts.RowTemplate.Height = 24;
            this.dgvProducts.Size = new System.Drawing.Size(1024, 510);
            this.dgvProducts.TabIndex = 2;
            this.dgvProducts.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvProducts_CellFormatting);
            // 
            // pnlProductToolbar
            // 
            this.pnlProductToolbar.Controls.Add(this.btnAdvFilter);
            this.pnlProductToolbar.Controls.Add(this.cmbStatusFilter);
            this.pnlProductToolbar.Controls.Add(this.cmbCategoryFilter);
            this.pnlProductToolbar.Controls.Add(this.txtProductSearch);
            this.pnlProductToolbar.Controls.Add(this.btnDeleteProduct);
            this.pnlProductToolbar.Controls.Add(this.btnEditProduct);
            this.pnlProductToolbar.Controls.Add(this.btnAddProduct);
            this.pnlProductToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlProductToolbar.Location = new System.Drawing.Point(0, 33);
            this.pnlProductToolbar.Name = "pnlProductToolbar";
            this.pnlProductToolbar.Size = new System.Drawing.Size(1024, 55);
            this.pnlProductToolbar.TabIndex = 1;
            // 
            // btnAdvFilter
            // 
            this.btnAdvFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdvFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnAdvFilter.FlatAppearance.BorderSize = 0;
            this.btnAdvFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdvFilter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdvFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.btnAdvFilter.Location = new System.Drawing.Point(905, 8);
            this.btnAdvFilter.Name = "btnAdvFilter";
            this.btnAdvFilter.Size = new System.Drawing.Size(115, 36);
            this.btnAdvFilter.TabIndex = 6;
            this.btnAdvFilter.Text = "⚙️ Lọc Nâng Cao";
            this.btnAdvFilter.UseVisualStyleBackColor = false;
            this.btnAdvFilter.Click += new System.EventHandler(this.btnAdvFilter_Click);
            // 
            // cmbStatusFilter
            // 
            this.cmbStatusFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbStatusFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatusFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbStatusFilter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbStatusFilter.ForeColor = System.Drawing.Color.White;
            this.cmbStatusFilter.FormattingEnabled = true;
            this.cmbStatusFilter.Location = new System.Drawing.Point(775, 12);
            this.cmbStatusFilter.Name = "cmbStatusFilter";
            this.cmbStatusFilter.Size = new System.Drawing.Size(120, 23);
            this.cmbStatusFilter.TabIndex = 5;
            this.cmbStatusFilter.SelectedIndexChanged += new System.EventHandler(this.FilterChanged);
            // 
            // cmbCategoryFilter
            // 
            this.cmbCategoryFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbCategoryFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbCategoryFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategoryFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCategoryFilter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCategoryFilter.ForeColor = System.Drawing.Color.White;
            this.cmbCategoryFilter.FormattingEnabled = true;
            this.cmbCategoryFilter.Location = new System.Drawing.Point(625, 12);
            this.cmbCategoryFilter.Name = "cmbCategoryFilter";
            this.cmbCategoryFilter.Size = new System.Drawing.Size(140, 23);
            this.cmbCategoryFilter.TabIndex = 4;
            this.cmbCategoryFilter.SelectedIndexChanged += new System.EventHandler(this.FilterChanged);
            // 
            // txtProductSearch
            // 
            this.txtProductSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtProductSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtProductSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtProductSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProductSearch.ForeColor = System.Drawing.Color.White;
            this.txtProductSearch.Location = new System.Drawing.Point(465, 12);
            this.txtProductSearch.Name = "txtProductSearch";
            this.txtProductSearch.Size = new System.Drawing.Size(150, 24);
            this.txtProductSearch.TabIndex = 3;
            this.txtProductSearch.TextChanged += new System.EventHandler(this.FilterChanged);
            // 
            // btnDeleteProduct
            // 
            this.btnDeleteProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnDeleteProduct.FlatAppearance.BorderSize = 0;
            this.btnDeleteProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteProduct.ForeColor = System.Drawing.Color.White;
            this.btnDeleteProduct.Location = new System.Drawing.Point(300, 8);
            this.btnDeleteProduct.Name = "btnDeleteProduct";
            this.btnDeleteProduct.Size = new System.Drawing.Size(85, 36);
            this.btnDeleteProduct.TabIndex = 2;
            this.btnDeleteProduct.Text = "🗑️ Xóa";
            this.btnDeleteProduct.UseVisualStyleBackColor = false;
            this.btnDeleteProduct.Click += new System.EventHandler(this.btnDeleteProduct_Click);
            // 
            // btnEditProduct
            // 
            this.btnEditProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnEditProduct.FlatAppearance.BorderSize = 0;
            this.btnEditProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditProduct.ForeColor = System.Drawing.Color.White;
            this.btnEditProduct.Location = new System.Drawing.Point(185, 8);
            this.btnEditProduct.Name = "btnEditProduct";
            this.btnEditProduct.Size = new System.Drawing.Size(105, 36);
            this.btnEditProduct.TabIndex = 1;
            this.btnEditProduct.Text = "🔄 Cập nhật";
            this.btnEditProduct.UseVisualStyleBackColor = false;
            this.btnEditProduct.Click += new System.EventHandler(this.btnEditProduct_Click);
            // 
            // btnAddProduct
            // 
            this.btnAddProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.btnAddProduct.FlatAppearance.BorderSize = 0;
            this.btnAddProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddProduct.ForeColor = System.Drawing.Color.White;
            this.btnAddProduct.Location = new System.Drawing.Point(0, 8);
            this.btnAddProduct.Name = "btnAddProduct";
            this.btnAddProduct.Size = new System.Drawing.Size(175, 36);
            this.btnAddProduct.TabIndex = 0;
            this.btnAddProduct.Text = "➕ Thêm Sản Phẩm Mới";
            this.btnAddProduct.UseVisualStyleBackColor = false;
            this.btnAddProduct.Click += new System.EventHandler(this.btnAddProduct_Click);
            // 
            // lblProductPageTitle
            // 
            this.lblProductPageTitle.AutoSize = true;
            this.lblProductPageTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblProductPageTitle.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductPageTitle.ForeColor = System.Drawing.Color.White;
            this.lblProductPageTitle.Location = new System.Drawing.Point(0, 0);
            this.lblProductPageTitle.Name = "lblProductPageTitle";
            this.lblProductPageTitle.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblProductPageTitle.Size = new System.Drawing.Size(159, 33);
            this.lblProductPageTitle.TabIndex = 0;
            this.lblProductPageTitle.Text = "Quản Lý Sản Phẩm";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.pnlMainContent);
            this.Controls.Add(this.pnlBottomStatus);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(1100, 650);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Kho Giày Dép - Shoe Inventory Management";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlBrand.ResumeLayout(false);
            this.pnlBrand.PerformLayout();
            this.pnlSidebarSearch.ResumeLayout(false);
            this.pnlSidebarSearch.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlBottomStatus.ResumeLayout(false);
            this.pnlBottomStatus.PerformLayout();
            this.pnlMainContent.ResumeLayout(false);
            this.pnlViewProducts.ResumeLayout(false);
            this.pnlViewProducts.PerformLayout();
            this.pnlProductFooter.ResumeLayout(false);
            this.pnlProductFooter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.pnlProductToolbar.ResumeLayout(false);
            this.pnlProductToolbar.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlBrand;
        private System.Windows.Forms.Label lblBrandIcon;
        private System.Windows.Forms.Label lblBrandTitle;
        private System.Windows.Forms.Label lblBrandSubtitle;
        private System.Windows.Forms.Panel pnlSidebarSearch;
        private System.Windows.Forms.TextBox txtSidebarSearch;
        private System.Windows.Forms.Label lblSidebarSearchIcon;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnNavProduct;
        private System.Windows.Forms.Button btnNavCategory;
        private System.Windows.Forms.Button btnNavOrder;
        private System.Windows.Forms.Button btnNavCustomer;
        private System.Windows.Forms.Button btnNavReport;
        private System.Windows.Forms.Button btnNavSetting;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblAdminAvatar;
        private System.Windows.Forms.Label lblAdminName;
        private System.Windows.Forms.Label lblNotification;
        private System.Windows.Forms.Panel pnlBottomStatus;
        private System.Windows.Forms.Label lblStatusTopic;
        private System.Windows.Forms.Label lblStatusLive;
        private System.Windows.Forms.Panel pnlMainContent;
        private System.Windows.Forms.Panel pnlViewProducts;
        private System.Windows.Forms.Label lblProductPageTitle;
        private System.Windows.Forms.Panel pnlProductToolbar;
        private System.Windows.Forms.Button btnAddProduct;
        private System.Windows.Forms.Button btnEditProduct;
        private System.Windows.Forms.Button btnDeleteProduct;
        private System.Windows.Forms.TextBox txtProductSearch;
        private System.Windows.Forms.ComboBox cmbCategoryFilter;
        private System.Windows.Forms.ComboBox cmbStatusFilter;
        private System.Windows.Forms.Button btnAdvFilter;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.Panel pnlProductFooter;
        private System.Windows.Forms.Label lblPagination;
        private System.Windows.Forms.Label lblTotalStock;
        private System.Windows.Forms.Label lblLowStockAlert;
    }
}
