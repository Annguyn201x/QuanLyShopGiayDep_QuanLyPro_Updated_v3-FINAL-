using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace ứng_dụng_quản_lý_giày_dép.Helpers
{
    public static class UITheme
    {
        // Theme Colors
        public static readonly Color BgDark = Color.FromArgb(248, 250, 252);        // Light canvas
        public static readonly Color BgSidebar = Color.FromArgb(10, 16, 29);        // #0A101D
        public static readonly Color BgHeader = Color.FromArgb(239, 246, 255);      // Pale blue
        public static readonly Color BgCard = Color.White;
        public static readonly Color BgTable = Color.White;
        public static readonly Color BgTableRowAlt = Color.FromArgb(248, 250, 252);
        public static readonly Color BorderColor = Color.FromArgb(226, 232, 240);
        
        // Accents
        public static readonly Color PrimaryAccent = Color.FromArgb(14, 165, 233);  // #0EA5E9 (Teal / Sky)
        public static readonly Color PrimaryHover = Color.FromArgb(2, 132, 199);    // #0284C7
        public static readonly Color SecondaryDark = Color.FromArgb(51, 65, 85);     // #334155
        public static readonly Color DangerRed = Color.FromArgb(239, 68, 68);        // #EF4444
        public static readonly Color SuccessGreen = Color.FromArgb(16, 185, 129);    // #10B981
        public static readonly Color WarningOrange = Color.FromArgb(245, 158, 11);   // #F59E0B

        // Text Colors
        public static readonly Color TextWhite = Color.FromArgb(15, 23, 42);        // Primary text on light surfaces
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);
        public static readonly Color TextDark = Color.FromArgb(30, 41, 59);

        // Fonts
        public static readonly Font FontTitle = new Font("Segoe UI", 14F, FontStyle.Bold);
        public static readonly Font FontHeading = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        public static readonly Font FontRegular = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font FontSmall = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        public static readonly Font FontBold = new Font("Segoe UI", 9.5F, FontStyle.Bold);

        public static void StyleButton(Button btn, Color backColor, Color foreColor, int cornerRadius = 6)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = backColor;
            btn.ForeColor = foreColor;
            btn.Font = FontBold;
            btn.Cursor = Cursors.Hand;
        }

        public static void StyleGrid(DataGridView dgv)
        {
            // Enable double buffering to eliminate flicker
            Type dgvType = dgv.GetType();
            PropertyInfo pi = dgvType.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
            if (pi != null) pi.SetValue(dgv, true, null);

            dgv.BackgroundColor = BgTable;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(226, 232, 240);

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = BgHeader;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = TextMuted;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 8, 6, 8);
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 42;

            dgv.DefaultCellStyle.BackColor = BgTable;
            dgv.DefaultCellStyle.ForeColor = TextWhite;
            dgv.DefaultCellStyle.Font = FontRegular;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgv.DefaultCellStyle.SelectionForeColor = TextWhite;
            dgv.DefaultCellStyle.Padding = new Padding(4, 4, 4, 4);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = BgTableRowAlt;
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = TextWhite;
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = TextWhite;

            dgv.RowTemplate.Height = 44;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AutoGenerateColumns = false;
        }

        public static void StyleSearchBox(TextBox txt)
        {
            txt.BackColor = Color.White;
            txt.ForeColor = TextWhite;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = FontRegular;
        }

        public static void StyleComboBox(ComboBox cmb)
        {
            cmb.BackColor = Color.White;
            cmb.ForeColor = TextWhite;
            cmb.FlatStyle = FlatStyle.Flat;
            cmb.Font = FontRegular;
        }
    }
}
