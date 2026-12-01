using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using ứng_dụng_quản_lý_giày_dép.Forms;
using ứng_dụng_quản_lý_giày_dép.Models;
using ứng_dụng_quản_lý_giày_dép.Views;
using System.Net;

namespace ứng_dụng_quản_lý_giày_dép.Services
{
    public static class InvoiceExportService
    {
        private static readonly CultureInfo Culture = new CultureInfo("vi-VN");
        private const string SpreadsheetNs = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        private const string ContentTypesNs = "http://schemas.openxmlformats.org/package/2006/content-types";
        private const string PackageRelsNs = "http://schemas.openxmlformats.org/package/2006/relationships";

        public static string GenerateInvoiceHtml(HoaDon order)
        {
            if (order == null) return string.Empty;

            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html lang='vi'>");
            sb.AppendLine("<head>");
            sb.AppendLine("<meta charset='utf-8'>");
            sb.AppendLine($"<title>Hóa Đơn {order.MaHD} - Shop Giày Dép</title>");
            sb.AppendLine("<style>");
            sb.AppendLine("  body { font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 40px auto; max-width: 800px; color: #1e293b; background-color: #f8fafc; }");
            sb.AppendLine("  .invoice-box { background: #fff; padding: 35px; border-radius: 12px; box-shadow: 0 4px 20px rgba(0,0,0,0.08); border: 1px solid #e2e8f0; }");
            sb.AppendLine("  .header { display: flex; justify-content: space-between; align-items: center; border-bottom: 2px solid #0ea5e9; padding-bottom: 20px; }");
            sb.AppendLine("  .brand h1 { margin: 0; color: #0284c7; font-size: 26px; font-weight: 800; letter-spacing: 0.5px; }");
            sb.AppendLine("  .brand p { margin: 4px 0 0; color: #64748b; font-size: 13px; }");
            sb.AppendLine("  .invoice-title { text-align: right; }");
            sb.AppendLine("  .invoice-title h2 { margin: 0; font-size: 22px; color: #0f172a; }");
            sb.AppendLine("  .invoice-title p { margin: 4px 0 0; color: #64748b; font-size: 13px; }");
            sb.AppendLine("  .info-grid { display: flex; justify-content: space-between; margin: 25px 0; background: #f1f5f9; padding: 18px 22px; border-radius: 8px; }");
            sb.AppendLine("  .info-col h4 { margin: 0 0 8px; font-size: 14px; color: #0369a1; text-transform: uppercase; }");
            sb.AppendLine("  .info-col p { margin: 3px 0; font-size: 13.5px; }");
            sb.AppendLine("  table { width: 100%; border-collapse: collapse; margin-top: 15px; }");
            sb.AppendLine("  th { background-color: #0f172a; color: #f8fafc; text-align: left; padding: 12px 14px; font-size: 13px; text-transform: uppercase; }");
            sb.AppendLine("  td { padding: 12px 14px; border-bottom: 1px solid #e2e8f0; font-size: 13.5px; }");
            sb.AppendLine("  tr:nth-child(even) td { background-color: #f8fafc; }");
            sb.AppendLine("  .text-right { text-align: right; }");
            sb.AppendLine("  .text-center { text-align: center; }");
            sb.AppendLine("  .summary-section { margin-top: 25px; display: flex; justify-content: flex-end; }");
            sb.AppendLine("  .summary-table { width: 340px; border-collapse: collapse; }");
            sb.AppendLine("  .summary-table td { padding: 8px 10px; border: none; font-size: 14px; }");
            sb.AppendLine("  .summary-table tr.total-row td { border-top: 2px solid #0ea5e9; font-weight: bold; font-size: 17px; color: #0f172a; padding-top: 12px; }");
            sb.AppendLine("  .footer { margin-top: 40px; text-align: center; border-top: 1px dashed #cbd5e1; padding-top: 20px; color: #64748b; font-size: 13px; }");
            sb.AppendLine("  .btn-print { background: #0284c7; color: white; border: none; padding: 10px 20px; font-size: 14px; border-radius: 6px; cursor: pointer; font-weight: bold; margin-bottom: 20px; }");
            sb.AppendLine("  @media print { .btn-print { display: none; } body { margin: 0; background: #fff; } .invoice-box { box-shadow: none; border: none; padding: 0; } }");
            sb.AppendLine("</style>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body>");
            sb.AppendLine("<div style='text-align: right;'><button class='btn-print' onclick='window.print()'>🖨️ In Hóa Đơn Này</button></div>");
            sb.AppendLine("<div class='invoice-box'>");
            
            // Header
            sb.AppendLine("  <div class='header'>");
            sb.AppendLine("    <div class='brand'>");
            sb.AppendLine("      <h1>{StoreSettingsStorage.Settings.StoreName.ToUpper()}</h1>");
            sb.AppendLine($"      <p>Địa chỉ: {StoreSettingsStorage.Settings.Address}</p>");
            sb.AppendLine($"      <p>Hotline: {StoreSettingsStorage.Settings.Phone}</p>");
            sb.AppendLine("    </div>");
            sb.AppendLine("    <div class='invoice-title'>");
            sb.AppendLine("      <h2>HÓA ĐƠN BÁN HÀNG</h2>");
            sb.AppendLine($"      <p><strong>Số HĐ:</strong> {order.MaHD}</p>");
            sb.AppendLine($"      <p><strong>Ngày lập:</strong> {order.NgayBan:dd/MM/yyyy HH:mm:ss}</p>");
            sb.AppendLine("    </div>");
            sb.AppendLine("  </div>");

            // Customer Info
            sb.AppendLine("  <div class='info-grid'>");
            sb.AppendLine("    <div class='info-col'>");
            sb.AppendLine("      <h4>Thông Tin Khách Hàng</h4>");
            sb.AppendLine($"      <p><strong>Khách hàng:</strong> {order.TenKH}</p>");
            sb.AppendLine($"      <p><strong>Điện thoại:</strong> {(string.IsNullOrEmpty(order.SoDienThoai) ? "---" : order.SoDienThoai)}</p>");
            sb.AppendLine($"      <p><strong>Mã KH:</strong> {order.MaKH}</p>");
            sb.AppendLine("    </div>");
            sb.AppendLine("    <div class='info-col'>");
            sb.AppendLine("      <h4>Thông Tin Thanh Toán</h4>");
            sb.AppendLine($"      <p><strong>Trạng thái:</strong> <span style='color: #059669; font-weight: bold;'>{order.TrangThai}</span></p>");
            sb.AppendLine($"      <p><strong>Hình thức:</strong> Tiền mặt / Chuyển khoản</p>");
            sb.AppendLine($"      <p><strong>Ghi chú:</strong> {(string.IsNullOrEmpty(order.GhiChu) ? "Không có" : order.GhiChu)}</p>");
            sb.AppendLine("    </div>");
            sb.AppendLine("  </div>");

            // Items Table
            sb.AppendLine("  <table>");
            sb.AppendLine("    <thead>");
            sb.AppendLine("      <tr>");
            sb.AppendLine("        <th class='text-center' style='width: 40px;'>STT</th>");
            sb.AppendLine("        <th style='width: 100px;'>Mã Giày</th>");
            sb.AppendLine("        <th>Tên Mặt Hàng</th>");
            sb.AppendLine("        <th class='text-center' style='width: 70px;'>Size</th>");
            sb.AppendLine("        <th class='text-center' style='width: 80px;'>Màu</th>");
            sb.AppendLine("        <th class='text-center' style='width: 60px;'>SL</th>");
            sb.AppendLine("        <th class='text-right' style='width: 110px;'>Đơn Giá</th>");
            sb.AppendLine("        <th class='text-center' style='width: 80px;'>Giảm Mã</th>");
            sb.AppendLine("        <th class='text-right' style='width: 120px;'>Thành Tiền</th>");
            sb.AppendLine("      </tr>");
            sb.AppendLine("    </thead>");
            sb.AppendLine("    <tbody>");

            int stt = 1;
            if (order.DanhSachChiTiet != null)
            {
                foreach (var item in order.DanhSachChiTiet)
                {
                    string discountCol = item.TiLeGiamGia > 0 ? $"{item.TiLeGiamGia}%" : "0%";
                    sb.AppendLine("      <tr>");
                    sb.AppendLine($"        <td class='text-center'>{stt++}</td>");
                    sb.AppendLine($"        <td><strong>{item.MaGiay}</strong></td>");
                    sb.AppendLine($"        <td>{item.TenGiay}</td>");
                    sb.AppendLine($"        <td class='text-center'>{item.Size}</td>");
                    sb.AppendLine($"        <td class='text-center'>{item.MauSac}</td>");
                    sb.AppendLine($"        <td class='text-center'>{item.SoLuong}</td>");
                    sb.AppendLine($"        <td class='text-right'>{item.DonGia.ToString("N0", Culture)} đ</td>");
                    sb.AppendLine($"        <td class='text-center'>{discountCol}</td>");
                    sb.AppendLine($"        <td class='text-right' style='font-weight: 600;'>{item.ThanhTien.ToString("N0", Culture)} đ</td>");
                    sb.AppendLine("      </tr>");
                }
            }

            sb.AppendLine("    </tbody>");
            sb.AppendLine("  </table>");

            // Summary Section
            sb.AppendLine("  <div class='summary-section'>");
            sb.AppendLine("    <table class='summary-table'>");
            sb.AppendLine($"      <tr><td>Tổng tiền hàng:</td><td class='text-right'><strong>{order.TongTienGoc.ToString("N0", Culture)} đ</strong></td></tr>");
            if (order.TiLeGiamGiaMuaNhieu > 0)
            {
                sb.AppendLine($"      <tr style='color: #d97706;'><td>Giảm giá mua nhiều ({order.TiLeGiamGiaMuaNhieu}%):</td><td class='text-right'>- {order.TienGiamMuaNhieu.ToString("N0", Culture)} đ</td></tr>");
            }
            sb.AppendLine($"      <tr class='total-row'><td>TỔNG THANH TOÁN:</td><td class='text-right' style='color: #059669;'>{order.TongTienThanhToan.ToString("N0", Culture)} đ</td></tr>");
            sb.AppendLine("    </table>");
            sb.AppendLine("  </div>");

            // Footer
            sb.AppendLine("  <div class='footer'>");
            sb.AppendLine("    <p>Cảm ơn quý khách đã tin tưởng và ủng hộ Shop Giày Dép!</p>");
            sb.AppendLine("    <p><em>({StoreSettingsStorage.Settings.InvoiceFooterNote})</em></p>");
            sb.AppendLine("  </div>");

            sb.AppendLine("</div>");
            sb.AppendLine("</body>");
            sb.AppendLine("</html>");

            return sb.ToString();
        }

        public static void ExportAndOpenInvoice(HoaDon order, IWin32Window parent = null)
        {
            if (order == null)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Sổ làm việc Excel (*.xlsx)|*.xlsx";
                sfd.FileName = $"HoaDon_{order.MaHD}.xlsx";
                sfd.Title = "Lưu hóa đơn Excel";

                if (sfd.ShowDialog(parent) == DialogResult.OK)
                {
                    try
                    {
                        WriteInvoiceWorkbook(order, sfd.FileName);

                        var openConfirm = MessageBox.Show(
                            $"Đã xuất hóa đơn thành công tại:\n{sfd.FileName}\n\nBạn có muốn mở hóa đơn ngay bây giờ không?",
                            "Xuất Excel Thành Công",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Information
                        );

                        if (openConfirm == DialogResult.Yes)
                        {
                            Process.Start(sfd.FileName);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi lưu hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private static void WriteInvoiceWorkbook(HoaDon order, string filePath)
        {
            using (var file = new FileStream(filePath, FileMode.Create, FileAccess.ReadWrite, FileShare.None))
            using (var archive = new ZipArchive(file, ZipArchiveMode.Create, false))
            {
                AddXmlEntry(archive, "[Content_Types].xml", writer =>
                {
                    writer.WriteStartElement("Types", ContentTypesNs);
                    writer.WriteStartElement("Default", ContentTypesNs); writer.WriteAttributeString("Extension", "rels"); writer.WriteAttributeString("ContentType", "application/vnd.openxmlformats-package.relationships+xml"); writer.WriteEndElement();
                    writer.WriteStartElement("Default", ContentTypesNs); writer.WriteAttributeString("Extension", "xml"); writer.WriteAttributeString("ContentType", "application/xml"); writer.WriteEndElement();
                    AddOverride(writer, "/xl/workbook.xml", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml");
                    AddOverride(writer, "/xl/worksheets/sheet1.xml", "application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml");
                    AddOverride(writer, "/xl/styles.xml", "application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml");
                    writer.WriteEndElement();
                });

                AddXmlEntry(archive, "_rels/.rels", writer =>
                {
                    writer.WriteStartElement("Relationships", PackageRelsNs);
                    writer.WriteStartElement("Relationship", PackageRelsNs);
                    writer.WriteAttributeString("Id", "rId1");
                    writer.WriteAttributeString("Type", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument");
                    writer.WriteAttributeString("Target", "xl/workbook.xml");
                    writer.WriteEndElement();
                    writer.WriteEndElement();
                });

                AddXmlEntry(archive, "xl/workbook.xml", writer =>
                {
                    writer.WriteStartElement("workbook", SpreadsheetNs);
                    writer.WriteAttributeString("xmlns", "r", null, "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
                    writer.WriteStartElement("sheets", SpreadsheetNs);
                    writer.WriteStartElement("sheet", SpreadsheetNs); writer.WriteAttributeString("name", "Hoa don"); writer.WriteAttributeString("sheetId", "1"); writer.WriteAttributeString("r", "id", "http://schemas.openxmlformats.org/officeDocument/2006/relationships", "rId1"); writer.WriteEndElement();
                    writer.WriteEndElement();
                    writer.WriteEndElement();
                });

                AddXmlEntry(archive, "xl/_rels/workbook.xml.rels", writer =>
                {
                    writer.WriteStartElement("Relationships", PackageRelsNs);
                    writer.WriteStartElement("Relationship", PackageRelsNs); writer.WriteAttributeString("Id", "rId1"); writer.WriteAttributeString("Type", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet"); writer.WriteAttributeString("Target", "worksheets/sheet1.xml"); writer.WriteEndElement();
                    writer.WriteStartElement("Relationship", PackageRelsNs); writer.WriteAttributeString("Id", "rId2"); writer.WriteAttributeString("Type", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles"); writer.WriteAttributeString("Target", "styles.xml"); writer.WriteEndElement();
                    writer.WriteEndElement();
                });

                AddXmlEntry(archive, "xl/styles.xml", WriteWorkbookStyles);
                AddXmlEntry(archive, "xl/worksheets/sheet1.xml", writer => WriteInvoiceSheet(writer, order));
            }
        }

        private static void AddOverride(XmlWriter writer, string partName, string contentType)
        {
            writer.WriteStartElement("Override", ContentTypesNs);
            writer.WriteAttributeString("PartName", partName);
            writer.WriteAttributeString("ContentType", contentType);
            writer.WriteEndElement();
        }

        private static void AddXmlEntry(ZipArchive archive, string path, Action<XmlWriter> writeContent)
        {
            var entry = archive.CreateEntry(path, CompressionLevel.Optimal);
            using (var stream = entry.Open())
            using (var writer = XmlWriter.Create(stream, new XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = true }))
                writeContent(writer);
        }

        private static void WriteWorkbookStyles(XmlWriter writer)
        {
            writer.WriteStartElement("styleSheet", SpreadsheetNs);
            writer.WriteStartElement("numFmts", SpreadsheetNs); writer.WriteAttributeString("count", "1");
            writer.WriteStartElement("numFmt", SpreadsheetNs); writer.WriteAttributeString("numFmtId", "164"); writer.WriteAttributeString("formatCode", "#,##0"); writer.WriteEndElement(); writer.WriteEndElement();
            writer.WriteStartElement("fonts", SpreadsheetNs); writer.WriteAttributeString("count", "3");
            writer.WriteStartElement("font", SpreadsheetNs); writer.WriteElementString("sz", SpreadsheetNs, "11"); writer.WriteElementString("name", SpreadsheetNs, "Calibri"); writer.WriteEndElement();
            writer.WriteStartElement("font", SpreadsheetNs); writer.WriteElementString("b", SpreadsheetNs, ""); writer.WriteStartElement("color", SpreadsheetNs); writer.WriteAttributeString("rgb", "FFFFFFFF"); writer.WriteEndElement(); writer.WriteElementString("sz", SpreadsheetNs, "11"); writer.WriteElementString("name", SpreadsheetNs, "Calibri"); writer.WriteEndElement();
            writer.WriteStartElement("font", SpreadsheetNs); writer.WriteElementString("b", SpreadsheetNs, ""); writer.WriteStartElement("color", SpreadsheetNs); writer.WriteAttributeString("rgb", "FF0F172A"); writer.WriteEndElement(); writer.WriteElementString("sz", SpreadsheetNs, "11"); writer.WriteElementString("name", SpreadsheetNs, "Calibri"); writer.WriteEndElement();
            writer.WriteEndElement();
            writer.WriteStartElement("fills", SpreadsheetNs); writer.WriteAttributeString("count", "3");
            writer.WriteStartElement("fill", SpreadsheetNs); writer.WriteStartElement("patternFill", SpreadsheetNs); writer.WriteAttributeString("patternType", "none"); writer.WriteEndElement(); writer.WriteEndElement();
            writer.WriteStartElement("fill", SpreadsheetNs); writer.WriteStartElement("patternFill", SpreadsheetNs); writer.WriteAttributeString("patternType", "gray125"); writer.WriteEndElement(); writer.WriteEndElement();
            writer.WriteStartElement("fill", SpreadsheetNs); writer.WriteStartElement("patternFill", SpreadsheetNs); writer.WriteAttributeString("patternType", "solid"); writer.WriteStartElement("fgColor", SpreadsheetNs); writer.WriteAttributeString("rgb", "FF0284C7"); writer.WriteEndElement(); writer.WriteStartElement("bgColor", SpreadsheetNs); writer.WriteAttributeString("indexed", "64"); writer.WriteEndElement(); writer.WriteEndElement(); writer.WriteEndElement();
            writer.WriteEndElement();
            writer.WriteStartElement("borders", SpreadsheetNs); writer.WriteAttributeString("count", "1"); writer.WriteStartElement("border", SpreadsheetNs);
            writer.WriteElementString("left", SpreadsheetNs, ""); writer.WriteElementString("right", SpreadsheetNs, ""); writer.WriteElementString("top", SpreadsheetNs, ""); writer.WriteElementString("bottom", SpreadsheetNs, ""); writer.WriteElementString("diagonal", SpreadsheetNs, "");
            writer.WriteEndElement(); writer.WriteEndElement();
            writer.WriteStartElement("cellStyleXfs", SpreadsheetNs); writer.WriteAttributeString("count", "1"); writer.WriteStartElement("xf", SpreadsheetNs); writer.WriteAttributeString("numFmtId", "0"); writer.WriteAttributeString("fontId", "0"); writer.WriteAttributeString("fillId", "0"); writer.WriteAttributeString("borderId", "0"); writer.WriteEndElement(); writer.WriteEndElement();
            writer.WriteStartElement("cellXfs", SpreadsheetNs); writer.WriteAttributeString("count", "5");
            WriteXf(writer, 0, 0); WriteXf(writer, 1, 2); WriteXf(writer, 2, 0); WriteXf(writer, 0, 0, 164); WriteXf(writer, 2, 0, 164);
            writer.WriteEndElement();
            writer.WriteStartElement("cellStyles", SpreadsheetNs); writer.WriteAttributeString("count", "1"); writer.WriteStartElement("cellStyle", SpreadsheetNs); writer.WriteAttributeString("name", "Normal"); writer.WriteAttributeString("xfId", "0"); writer.WriteAttributeString("builtinId", "0"); writer.WriteEndElement(); writer.WriteEndElement();
            writer.WriteEndElement();
        }

        private static void WriteXf(XmlWriter writer, int fontId, int fillId, int numberFormatId = 0)
        {
            writer.WriteStartElement("xf", SpreadsheetNs);
            writer.WriteAttributeString("numFmtId", numberFormatId.ToString()); writer.WriteAttributeString("fontId", fontId.ToString()); writer.WriteAttributeString("fillId", fillId.ToString()); writer.WriteAttributeString("borderId", "0"); writer.WriteAttributeString("xfId", "0");
            if (fontId != 0 || fillId != 0) writer.WriteAttributeString("applyFont", "1");
            if (fillId != 0) writer.WriteAttributeString("applyFill", "1");
            if (numberFormatId != 0) writer.WriteAttributeString("applyNumberFormat", "1");
            writer.WriteEndElement();
        }

        private static void WriteInvoiceSheet(XmlWriter writer, HoaDon order)
        {
            writer.WriteStartElement("worksheet", SpreadsheetNs);
            writer.WriteStartElement("sheetViews", SpreadsheetNs); writer.WriteStartElement("sheetView", SpreadsheetNs); writer.WriteAttributeString("workbookViewId", "0"); writer.WriteEndElement(); writer.WriteEndElement();
            writer.WriteStartElement("sheetFormatPr", SpreadsheetNs); writer.WriteAttributeString("defaultRowHeight", "20"); writer.WriteEndElement();
            writer.WriteStartElement("cols", SpreadsheetNs);
            WriteColumnWidth(writer, 1, 1, 8); WriteColumnWidth(writer, 2, 2, 16); WriteColumnWidth(writer, 3, 3, 34); WriteColumnWidth(writer, 4, 6, 12); WriteColumnWidth(writer, 7, 9, 22);
            writer.WriteEndElement();
            writer.WriteStartElement("sheetData", SpreadsheetNs);
            int row = 1;
            WriteRow(writer, row++, 1, new object[] { StoreSettingsStorage.Settings.StoreName.ToUpper() });
            WriteRow(writer, row++, 1, new object[] { "HÓA ĐƠN BÁN HÀNG" });
            WriteRow(writer, row++, 0, new object[] { "Mã hóa đơn", order.MaHD, "Ngày lập", order.NgayBan.ToString("dd/MM/yyyy HH:mm:ss") });
            WriteRow(writer, row++, 0, new object[] { "Khách hàng", order.TenKH, "Mã khách hàng", order.MaKH });
            WriteRow(writer, row++, 0, new object[] { "Điện thoại", order.SoDienThoai, "Ghi chú", order.GhiChu });
            row++;
            WriteRow(writer, row++, 1, new object[] { "STT", "Mã SKU", "Tên sản phẩm", "Size", "Màu", "Số lượng", "Đơn giá sau giảm (đ)", "Tỷ lệ giảm (%)", "Thành tiền (đ)" });
            int index = 1;
            if (order.DanhSachChiTiet != null)
            {
                foreach (var item in order.DanhSachChiTiet)
                {
                    WriteRow(writer, row++, 0, new object[] { index++, item.MaGiay, item.TenGiay, item.Size, item.MauSac, item.SoLuong, item.DonGiaSauGiam, item.TiLeGiamGia, item.ThanhTien });
                }
            }
            row++;
            WriteRow(writer, row++, 0, new object[] { "Tổng tiền hàng", order.TongTienGoc });
            WriteRow(writer, row++, 0, new object[] { $"Giảm giá mua nhiều ({order.TiLeGiamGiaMuaNhieu}%)", order.TienGiamMuaNhieu });
            WriteRow(writer, row++, 4, new object[] { "TỔNG THANH TOÁN", order.TongTienThanhToan });
            row++;
            WriteRow(writer, row, 0, new object[] { "Lưu ý:", StoreSettingsStorage.Settings.InvoiceFooterNote });
            writer.WriteEndElement();
            writer.WriteEndElement();
        }

        private static void WriteRow(XmlWriter writer, int rowNumber, int styleId, object[] values)
        {
            writer.WriteStartElement("row", SpreadsheetNs); writer.WriteAttributeString("r", rowNumber.ToString());
            for (int i = 0; i < values.Length; i++)
            {
                object value = values[i];
                string cellRef = ColumnName(i + 1) + rowNumber;
                if (value == null)
                {
                    WriteTextCell(writer, cellRef, "", styleId);
                }
                else if (value is byte || value is short || value is int || value is long || value is decimal || value is double || value is float)
                {
                    int numberStyle = styleId == 0 ? 3 : styleId;
                    writer.WriteStartElement("c", SpreadsheetNs); writer.WriteAttributeString("r", cellRef); if (numberStyle != 0) writer.WriteAttributeString("s", numberStyle.ToString()); writer.WriteAttributeString("t", "n");
                    writer.WriteElementString("v", SpreadsheetNs, Convert.ToString(value, CultureInfo.InvariantCulture)); writer.WriteEndElement();
                }
                else WriteTextCell(writer, cellRef, Convert.ToString(value, CultureInfo.InvariantCulture), styleId);
            }
            writer.WriteEndElement();
        }

        private static void WriteTextCell(XmlWriter writer, string cellRef, string text, int styleId)
        {
            writer.WriteStartElement("c", SpreadsheetNs); writer.WriteAttributeString("r", cellRef); if (styleId != 0) writer.WriteAttributeString("s", styleId.ToString()); writer.WriteAttributeString("t", "inlineStr");
            writer.WriteStartElement("is", SpreadsheetNs); writer.WriteStartElement("t", SpreadsheetNs); writer.WriteAttributeString("xml", "space", "http://www.w3.org/XML/1998/namespace", "preserve"); writer.WriteString(text ?? ""); writer.WriteEndElement(); writer.WriteEndElement(); writer.WriteEndElement();
        }

        private static void WriteColumnWidth(XmlWriter writer, int min, int max, int width)
        {
            writer.WriteStartElement("col", SpreadsheetNs);
            writer.WriteAttributeString("min", min.ToString()); writer.WriteAttributeString("max", max.ToString()); writer.WriteAttributeString("width", width.ToString()); writer.WriteAttributeString("customWidth", "1");
            writer.WriteEndElement();
        }

        private static string ColumnName(int columnNumber)
        {
            var name = new StringBuilder();
            while (columnNumber > 0)
            {
                int remainder = (columnNumber - 1) % 26;
                name.Insert(0, (char)('A' + remainder));
                columnNumber = (columnNumber - 1) / 26;
            }
            return name.ToString();
        }

        public static string GenerateInvoiceText(HoaDon order)
        {
            var sb = new StringBuilder();
            sb.AppendLine("======================================================================");
            sb.AppendLine($"   {StoreSettingsStorage.Settings.StoreName.ToUpper()} - SĐT: {StoreSettingsStorage.Settings.Phone}");
            sb.AppendLine($"   Địa chỉ: {StoreSettingsStorage.Settings.Address}");
            sb.AppendLine("======================================================================");
            sb.AppendLine($"Mã hóa đơn: {order.MaHD}");
            sb.AppendLine($"Ngày bán:   {order.NgayBan:dd/MM/yyyy HH:mm:ss}");
            sb.AppendLine($"Khách hàng: {order.TenKH}");
            sb.AppendLine($"Điện thoại: {order.SoDienThoai}");
            sb.AppendLine($"Ghi chú:    {order.GhiChu}");
            sb.AppendLine("----------------------------------------------------------------------");
            sb.AppendLine("STT  Mã Giày     Tên Mặt Hàng          Size Màu  SL    Đơn Giá     Thành Tiền");
            sb.AppendLine("----------------------------------------------------------------------");

            int idx = 1;
            if (order.DanhSachChiTiet != null)
            {
                foreach (var i in order.DanhSachChiTiet)
                {
                    string name = i.TenGiay.Length > 20 ? i.TenGiay.Substring(0, 20) : i.TenGiay.PadRight(20);
                    sb.AppendLine($"{idx++,3}  {i.MaGiay,-10}  {name}  {i.Size,4} {i.MauSac,-4} {i.SoLuong,3}  {i.DonGiaSauGiam,10:N0}  {i.ThanhTien,12:N0}");
                }
            }

            sb.AppendLine("----------------------------------------------------------------------");
            sb.AppendLine($"Tổng tiền hàng:             {order.TongTienGoc,15:N0} đ");
            if (order.TiLeGiamGiaMuaNhieu > 0)
            {
                sb.AppendLine($"Giảm giá mua nhiều ({order.TiLeGiamGiaMuaNhieu}%):   -{order.TienGiamMuaNhieu,15:N0} đ");
            }
            sb.AppendLine($"TỔNG THANH TOÁN:            {order.TongTienThanhToan,15:N0} đ");
            sb.AppendLine("======================================================================");
            sb.AppendLine($"   * {StoreSettingsStorage.Settings.InvoiceFooterNote}");
            sb.AppendLine("             CẢM ƠN QUÝ KHÁCH VÀ HẸN GẶP LẠI!                        ");
            return sb.ToString();
        }

        public static void ShowDynamicQrDialog(HoaDon hd, IWin32Window owner = null)
        {
            if (hd == null) return;

            // Tạo link VietQR động theo đúng số tiền và mã hóa đơn (có thể thay thông tin ngân hàng trong Settings sau)
            string bankId = "MB"; // Mã ngân hàng (VD: MB, VCB, TCB, BIDV...)
            string accountNo = "0843514873";
            string accountName = Uri.EscapeDataString("CUA HANG GIAY DEP");
            string addInfo = Uri.EscapeDataString($"Thanh toan {hd.MaHD}");
            long amount = (long)Math.Round(hd.TongTienThanhToan, 0);
            string qrUrl = $"https://img.vietqr.io/image/{bankId}-{accountNo}-compact2.png?amount={amount}&addInfo={addInfo}&accountName={accountName}";

            using (Form qrForm = new Form())
            {
                qrForm.Text = $"Mã QR Thanh Toán - {hd.MaHD}";
                qrForm.Size = new Size(380, 500);
                qrForm.StartPosition = FormStartPosition.CenterParent;
                qrForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                qrForm.MaximizeBox = false;
                qrForm.MinimizeBox = false;
                qrForm.BackColor = Color.White;

                PictureBox picQr = new PictureBox
                {
                    Dock = DockStyle.Top,
                    Height = 360,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    ImageLocation = qrUrl
                };

                Label lblInfo = new Label
                {
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Text = $"Mã đơn: {hd.MaHD}\nSố tiền: {hd.TongTienThanhToan:N0} đ\nNội dung: Thanh toan {hd.MaHD}"
                };

                Button btnDone = new Button
                {
                    Text = "Xác nhận đã nhận tiền",
                    Dock = DockStyle.Bottom,
                    Height = 40,
                    BackColor = Color.FromArgb(16, 185, 129),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
                };
                btnDone.Click += (s, e) => qrForm.Close();

                qrForm.Controls.Add(lblInfo);
                qrForm.Controls.Add(picQr);
                qrForm.Controls.Add(btnDone);
                qrForm.ShowDialog(owner);
            }
        }

    }
}
