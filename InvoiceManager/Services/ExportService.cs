using ClosedXML.Excel;
using InvoiceManager.Models.Entities;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoiceManager.Services
{
    public class ExportService : IExportService
    {
        static ExportService()
        {
            QuestPDF.Settings.License = LicenseType.Community;
            QuestPDF.Settings.UseSystemFonts = true;
            QuestPDF.Settings.ThrowOnMissingFontFamilies = false;
        }
        public Task<byte[]> ExportDetailedExcelAsync(List<Invoice> invoices, TaxAccount? taxAccount, string title)
        {
            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Chi tiết hàng hóa HĐ");
            ws.ShowGridLines = true;

            // 1. Header công ty & Báo cáo
            ws.Cell("A1").Value = taxAccount != null ? $"ĐƠN VỊ: {taxAccount.CompanyName.ToUpper()}" : "BẢNG KÊ CHI TIẾT HÀNG HÓA DỊCH VỤ HÓA ĐƠN ĐIỆN TỬ";
            ws.Cell("A1").Style.Font.Bold = true;
            ws.Cell("A1").Style.Font.FontSize = 11;
            ws.Range("A1:H1").Merge();

            ws.Cell("A2").Value = taxAccount != null ? $"Mã số thuế: {taxAccount.TaxCode} - Địa chỉ: {taxAccount.Address}" : "";
            ws.Cell("A2").Style.Font.Italic = true;
            ws.Range("A2:H2").Merge();

            ws.Cell("A4").Value = title.ToUpper();
            ws.Cell("A4").Style.Font.Bold = true;
            ws.Cell("A4").Style.Font.FontSize = 15;
            ws.Cell("A4").Style.Font.FontColor = XLColor.FromHtml("#1E3A8A");
            ws.Range("A4:P4").Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            ws.Cell("A5").Value = $"Ngày xuất báo cáo: {DateTime.Now:dd/MM/yyyy HH:mm} - Tổng số hóa đơn: {invoices.Count:N0}";
            ws.Range("A5:P5").Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Font.SetItalic(true);

            // 2. Table Headers
            int startRow = 7;
            bool isBanRa = title.Contains("BÁN RA", StringComparison.OrdinalIgnoreCase)
                || (invoices.Any() && invoices.All(i => i.InvoiceType == "BanRa"));

            string partnerTaxCodeHeader = isBanRa ? "MST Người mua" : "MST Người bán";
            string partnerNameHeader = isBanRa ? "Tên người mua" : "Tên người bán";

            string[] headers = new[]
            {
                "STT", "Ký hiệu HĐ", "Số hóa đơn", "Ngày lập", partnerTaxCodeHeader, partnerNameHeader, 
                "STT Dòng", "Tên hàng hóa / Dịch vụ", "ĐVT", "Số lượng", "Đơn giá (VND)", 
                "Tiền chưa thuế (VND)", "Thuế suất (%)", "Tiền thuế GTGT (VND)", "Tổng cộng (VND)", "Trạng thái HĐ"
            };

            for (int col = 0; col < headers.Length; col++)
            {
                var cell = ws.Cell(startRow, col + 1);
                cell.Value = headers[col];
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1E40AF");
                cell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                cell.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
                cell.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                cell.Style.Border.OutsideBorderColor = XLColor.FromHtml("#93C5FD");
            }
            ws.Row(startRow).Height = 28;

            // 3. Rows
            int currentRow = startRow + 1;
            int invoiceIndex = 1;

            foreach (var inv in invoices)
            {
                var details = inv.Details.OrderBy(d => d.LineNumber).ToList();
                if (!details.Any())
                {
                    // Hóa đơn không có dòng chi tiết
                    details.Add(new InvoiceDetail
                    {
                        LineNumber = 1,
                        ItemName = "Chi tiết tổng hợp theo hóa đơn",
                        Quantity = 1,
                        UnitPrice = inv.AmountBeforeTax,
                        AmountBeforeTax = inv.AmountBeforeTax,
                        TaxRate = inv.AmountBeforeTax > 0 ? Math.Round((inv.TaxAmount / inv.AmountBeforeTax) * 100, 0) : 0,
                        TaxAmount = inv.TaxAmount,
                        TotalAmount = inv.TotalAmount
                    });
                }

                foreach (var d in details)
                {
                    ws.Cell(currentRow, 1).Value = invoiceIndex;
                    ws.Cell(currentRow, 1).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    ws.Cell(currentRow, 2).Value = inv.InvoiceSymbol;
                    ws.Cell(currentRow, 3).Value = inv.InvoiceNumber;
                    ws.Cell(currentRow, 4).Value = inv.IssueDate.ToString("dd/MM/yyyy");

                    string rowPartnerTaxCode = isBanRa || inv.InvoiceType == "BanRa"
                        ? (!string.IsNullOrEmpty(inv.BuyerTaxCode) ? inv.BuyerTaxCode : (inv.SellerTaxCode ?? ""))
                        : (!string.IsNullOrEmpty(inv.SellerTaxCode) ? inv.SellerTaxCode : (inv.BuyerTaxCode ?? ""));
                    string rowPartnerName = isBanRa || inv.InvoiceType == "BanRa"
                        ? (!string.IsNullOrEmpty(inv.BuyerName) ? inv.BuyerName : (inv.SellerName ?? ""))
                        : (!string.IsNullOrEmpty(inv.SellerName) ? inv.SellerName : (inv.BuyerName ?? ""));

                    ws.Cell(currentRow, 5).Value = rowPartnerTaxCode;
                    ws.Cell(currentRow, 6).Value = rowPartnerName;
                    ws.Cell(currentRow, 7).Value = d.LineNumber;
                    ws.Cell(currentRow, 8).Value = d.ItemName;
                    ws.Cell(currentRow, 9).Value = d.Unit ?? "";
                    
                    ws.Cell(currentRow, 10).Value = d.Quantity;
                    ws.Cell(currentRow, 10).Style.NumberFormat.Format = "#,##0.##";

                    ws.Cell(currentRow, 11).Value = d.UnitPrice;
                    ws.Cell(currentRow, 11).Style.NumberFormat.Format = "#,##0";

                    ws.Cell(currentRow, 12).Value = d.AmountBeforeTax;
                    ws.Cell(currentRow, 12).Style.NumberFormat.Format = "#,##0";

                    ws.Cell(currentRow, 13).Value = d.TaxRate == -1 ? "KCT" : $"{d.TaxRate}%";

                    ws.Cell(currentRow, 14).Value = d.TaxAmount;
                    ws.Cell(currentRow, 14).Style.NumberFormat.Format = "#,##0";

                    ws.Cell(currentRow, 15).Value = d.TotalAmount;
                    ws.Cell(currentRow, 15).Style.NumberFormat.Format = "#,##0";

                    ws.Cell(currentRow, 16).Value = inv.Status;

                    // Border cho từng ô
                    for (int c = 1; c <= headers.Length; c++)
                    {
                        ws.Cell(currentRow, c).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                        ws.Cell(currentRow, c).Style.Border.OutsideBorderColor = XLColor.FromHtml("#E5E7EB");
                    }

                    if (invoiceIndex % 2 == 0)
                    {
                        ws.Range(currentRow, 1, currentRow, headers.Length).Style.Fill.BackgroundColor = XLColor.FromHtml("#F9FAFB");
                    }

                    currentRow++;
                }

                invoiceIndex++;
            }

            // 4. Tổng cộng
            ws.Cell(currentRow, 1).Value = "TỔNG CỘNG";
            ws.Range(currentRow, 1, currentRow, 11).Merge().Style.Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
            
            ws.Cell(currentRow, 12).FormulaA1 = $"SUM(L{startRow + 1}:L{currentRow - 1})";
            ws.Cell(currentRow, 12).Style.Font.Bold = true;
            ws.Cell(currentRow, 12).Style.NumberFormat.Format = "#,##0";

            ws.Cell(currentRow, 14).FormulaA1 = $"SUM(N{startRow + 1}:N{currentRow - 1})";
            ws.Cell(currentRow, 14).Style.Font.Bold = true;
            ws.Cell(currentRow, 14).Style.NumberFormat.Format = "#,##0";

            ws.Cell(currentRow, 15).FormulaA1 = $"SUM(O{startRow + 1}:O{currentRow - 1})";
            ws.Cell(currentRow, 15).Style.Font.Bold = true;
            ws.Cell(currentRow, 15).Style.NumberFormat.Format = "#,##0";

            ws.Range(currentRow, 1, currentRow, headers.Length).Style.Fill.BackgroundColor = XLColor.FromHtml("#FEF3C7");
            ws.Range(currentRow, 1, currentRow, headers.Length).Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            // Tối ưu tốc độ cao: Đặt độ rộng chuẩn cho các cột mà không cần quét toàn bộ font metric
            ws.Column(1).Width = 7;
            ws.Column(2).Width = 14;
            ws.Column(3).Width = 12;
            ws.Column(4).Width = 12;
            ws.Column(5).Width = 16;
            ws.Column(6).Width = 35;
            ws.Column(7).Width = 16;
            ws.Column(8).Width = 35;
            ws.Column(9).Width = 10;
            ws.Column(10).Width = 12;
            ws.Column(11).Width = 14;
            ws.Column(12).Width = 16;
            ws.Column(13).Width = 10;
            ws.Column(14).Width = 16;
            ws.Column(15).Width = 18;
            ws.Column(16).Width = 20;

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return Task.FromResult(stream.ToArray());
        }

        public Task<byte[]> ExportSummaryExcelAsync(List<Invoice> invoices, TaxAccount? taxAccount, string title)
        {
            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Bảng kê tổng hợp HĐ");
            ws.ShowGridLines = true;

            // 1. Header công ty & Báo cáo
            ws.Cell("A1").Value = taxAccount != null ? $"ĐƠN VỊ: {taxAccount.CompanyName.ToUpper()}" : "BẢNG KÊ TỔNG HỢP HÓA ĐƠN ĐIỆN TỬ";
            ws.Cell("A1").Style.Font.Bold = true;
            ws.Range("A1:F1").Merge();

            ws.Cell("A2").Value = taxAccount != null ? $"Mã số thuế: {taxAccount.TaxCode} - Địa chỉ: {taxAccount.Address}" : "";
            ws.Cell("A2").Style.Font.Italic = true;
            ws.Range("A2:F2").Merge();

            ws.Cell("A4").Value = title.ToUpper();
            ws.Cell("A4").Style.Font.Bold = true;
            ws.Cell("A4").Style.Font.FontSize = 15;
            ws.Cell("A4").Style.Font.FontColor = XLColor.FromHtml("#065F46");
            ws.Range("A4:L4").Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            ws.Cell("A5").Value = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm} - Tổng số hóa đơn: {invoices.Count:N0}";
            ws.Range("A5:L5").Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Font.SetItalic(true);

            // 2. Table Headers
            int startRow = 7;
            bool isBanRa = title.Contains("BÁN RA", StringComparison.OrdinalIgnoreCase)
                || (invoices.Any() && invoices.All(i => i.InvoiceType == "BanRa"));

            string partnerTaxCodeHeader = isBanRa ? "MST Người mua" : "MST Người bán";
            string partnerNameHeader = isBanRa ? "Tên người mua" : "Tên người bán";

            string[] headers = new[]
            {
                "STT", "Ký hiệu", "Số HĐ", "Ngày lập", partnerTaxCodeHeader, partnerNameHeader, 
                "Tiền chưa thuế (VND)", "Tiền thuế GTGT (VND)", "Tổng tiền thanh toán (VND)", 
                "Có mã CQT", "Trạng thái", "Chứng từ kế toán"
            };

            for (int col = 0; col < headers.Length; col++)
            {
                var cell = ws.Cell(startRow, col + 1);
                cell.Value = headers[col];
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#059669");
                cell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                cell.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
                cell.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            }
            ws.Row(startRow).Height = 28;

            // 3. Rows
            int currentRow = startRow + 1;
            int idx = 1;

            foreach (var inv in invoices)
            {
                ws.Cell(currentRow, 1).Value = idx;
                ws.Cell(currentRow, 1).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(currentRow, 2).Value = inv.InvoiceSymbol;
                ws.Cell(currentRow, 3).Value = inv.InvoiceNumber;
                ws.Cell(currentRow, 4).Value = inv.IssueDate.ToString("dd/MM/yyyy");

                string rowPartnerTaxCode = isBanRa || inv.InvoiceType == "BanRa"
                    ? (!string.IsNullOrEmpty(inv.BuyerTaxCode) ? inv.BuyerTaxCode : (inv.SellerTaxCode ?? ""))
                    : (!string.IsNullOrEmpty(inv.SellerTaxCode) ? inv.SellerTaxCode : (inv.BuyerTaxCode ?? ""));
                string rowPartnerName = isBanRa || inv.InvoiceType == "BanRa"
                    ? (!string.IsNullOrEmpty(inv.BuyerName) ? inv.BuyerName : (inv.SellerName ?? ""))
                    : (!string.IsNullOrEmpty(inv.SellerName) ? inv.SellerName : (inv.BuyerName ?? ""));

                ws.Cell(currentRow, 5).Value = rowPartnerTaxCode;
                ws.Cell(currentRow, 6).Value = rowPartnerName;

                ws.Cell(currentRow, 7).Value = inv.AmountBeforeTax;
                ws.Cell(currentRow, 7).Style.NumberFormat.Format = "#,##0";

                ws.Cell(currentRow, 8).Value = inv.TaxAmount;
                ws.Cell(currentRow, 8).Style.NumberFormat.Format = "#,##0";

                ws.Cell(currentRow, 9).Value = inv.TotalAmount;
                ws.Cell(currentRow, 9).Style.NumberFormat.Format = "#,##0";

                ws.Cell(currentRow, 10).Value = inv.HasTaxCode ? "Có mã CQT" : "Không mã";
                ws.Cell(currentRow, 11).Value = inv.Status;
                ws.Cell(currentRow, 12).Value = inv.IsReconciled ? $"Đã vào sổ ({inv.ReconciledRefNo})" : "Chưa vào sổ";

                for (int c = 1; c <= headers.Length; c++)
                {
                    ws.Cell(currentRow, c).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                    ws.Cell(currentRow, c).Style.Border.OutsideBorderColor = XLColor.FromHtml("#E5E7EB");
                }

                if (idx % 2 == 0)
                {
                    ws.Range(currentRow, 1, currentRow, headers.Length).Style.Fill.BackgroundColor = XLColor.FromHtml("#F0FDF4");
                }

                currentRow++;
                idx++;
            }

            // Tổng cộng
            ws.Cell(currentRow, 1).Value = "TỔNG CỘNG";
            ws.Range(currentRow, 1, currentRow, 6).Merge().Style.Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);

            ws.Cell(currentRow, 7).FormulaA1 = $"SUM(G{startRow + 1}:G{currentRow - 1})";
            ws.Cell(currentRow, 7).Style.Font.Bold = true;
            ws.Cell(currentRow, 7).Style.NumberFormat.Format = "#,##0";

            ws.Cell(currentRow, 8).FormulaA1 = $"SUM(H{startRow + 1}:H{currentRow - 1})";
            ws.Cell(currentRow, 8).Style.Font.Bold = true;
            ws.Cell(currentRow, 8).Style.NumberFormat.Format = "#,##0";

            ws.Cell(currentRow, 9).FormulaA1 = $"SUM(I{startRow + 1}:I{currentRow - 1})";
            ws.Cell(currentRow, 9).Style.Font.Bold = true;
            ws.Cell(currentRow, 9).Style.NumberFormat.Format = "#,##0";

            ws.Range(currentRow, 1, currentRow, headers.Length).Style.Fill.BackgroundColor = XLColor.FromHtml("#D1FAE5");
            ws.Range(currentRow, 1, currentRow, headers.Length).Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            // Tối ưu tốc độ cao: Đặt độ rộng chuẩn cho các cột
            ws.Column(1).Width = 7;
            ws.Column(2).Width = 14;
            ws.Column(3).Width = 12;
            ws.Column(4).Width = 12;
            ws.Column(5).Width = 16;
            ws.Column(6).Width = 35;
            ws.Column(7).Width = 18;
            ws.Column(8).Width = 16;
            ws.Column(9).Width = 20;
            ws.Column(10).Width = 14;
            ws.Column(11).Width = 16;
            ws.Column(12).Width = 22;

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return Task.FromResult(stream.ToArray());
        }


        public Task<byte[]> ExportFullAccountingWorkbookAsync(List<Invoice> allInvoices, TaxAccount? taxAccount, DateTime? fromDate, DateTime? toDate)
        {
            using var workbook = new XLWorkbook();
            var from = fromDate ?? (allInvoices.Any() ? allInvoices.Min(i => i.IssueDate) : DateTime.Now);
            var to = toDate ?? (allInvoices.Any() ? allInvoices.Max(i => i.IssueDate) : DateTime.Now);

            var muaVaoInvoices = allInvoices.Where(i => i.InvoiceType != "BanRa").OrderBy(i => i.IssueDate).ThenBy(i => i.InvoiceNumber).ToList();
            var banRaInvoices = allInvoices.Where(i => i.InvoiceType == "BanRa").OrderBy(i => i.IssueDate).ThenBy(i => i.InvoiceNumber).ToList();

            // 1. Tab "Danh sách hóa đơn vào" (Ảnh 2)
            var wsMv = workbook.Worksheets.Add("Danh sách hóa đơn vào");
            wsMv.TabColor = XLColor.FromHtml("#F59E0B");
            BuildDanhSachHoaDonVaoSheet(wsMv, muaVaoInvoices, taxAccount, from, to);

            // 2. Tab "Danh sách hóa đơn ra" (Ảnh 3)
            var wsBr = workbook.Worksheets.Add("Danh sách hóa đơn ra");
            wsBr.TabColor = XLColor.FromHtml("#D97706");
            BuildDanhSachHoaDonRaSheet(wsBr, banRaInvoices, taxAccount, from, to);

            // 3. Tab "Bang ke" (Ảnh 4)
            var wsBk8 = workbook.Worksheets.Add("Bang ke");
            wsBk8.TabColor = XLColor.FromHtml("#10B981");
            BuildBangKeSheet(wsBk8, muaVaoInvoices, banRaInvoices, taxAccount, from, to);

            // 4. Tab "bang ke ban ra" (Ảnh 5)
            var wsBkBr = workbook.Worksheets.Add("bang ke ban ra");
            wsBkBr.TabColor = XLColor.FromHtml("#047857");
            BuildBangKeGtgtSheet(wsBkBr, banRaInvoices, taxAccount, "BẢNG KÊ HÓA ĐƠN CHỨNG TỪ HÀNG HÓA DỊCH VỤ BÁN RA", true, from, to);

            // 5. Tab "bang ke mua vao"
            var wsBkMv = workbook.Worksheets.Add("bang ke mua vao");
            wsBkMv.TabColor = XLColor.FromHtml("#059669");
            BuildBangKeGtgtSheet(wsBkMv, muaVaoInvoices, taxAccount, "BẢNG KÊ HÓA ĐƠN CHỨNG TỪ HÀNG HÓA DỊCH VỤ MUA VÀO", false, from, to);

            // 6. Tab "Chi tiet ban ra"
            var wsCtBr = workbook.Worksheets.Add("Chi tiet ban ra");
            wsCtBr.TabColor = XLColor.FromHtml("#2563EB");
            BuildChiTietSheet(wsCtBr, banRaInvoices, taxAccount, "BẢNG KÊ CHI TIẾT HÀNG HÓA DỊCH VỤ BÁN RA", true, from, to);

            // 7. Tab "Chi tiet mua vao"
            var wsCtMv = workbook.Worksheets.Add("Chi tiet mua vao");
            wsCtMv.TabColor = XLColor.FromHtml("#1D4ED8");
            BuildChiTietSheet(wsCtMv, muaVaoInvoices, taxAccount, "BẢNG KÊ CHI TIẾT HÀNG HÓA DỊCH VỤ MUA VÀO", false, from, to);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return Task.FromResult(stream.ToArray());
        }

        public Task<byte[]> ExportFullDetailExcelAsync(List<Invoice> invoices, TaxAccount? taxAccount, bool isBanRa, DateTime? fromDate, DateTime? toDate)
        {
            using var workbook = new XLWorkbook();
            var from = fromDate ?? (invoices.Any() ? invoices.Min(i => i.IssueDate) : DateTime.Now);
            var to = toDate ?? (invoices.Any() ? invoices.Max(i => i.IssueDate) : DateTime.Now);

            string sheetName = isBanRa ? "Chi tiet ban ra" : "Chi tiet mua vao";
            string title = isBanRa ? "BẢNG KÊ CHI TIẾT HÀNG HÓA DỊCH VỤ BÁN RA" : "BẢNG KÊ CHI TIẾT HÀNG HÓA DỊCH VỤ MUA VÀO";
            var ws = workbook.Worksheets.Add(sheetName);
            ws.TabColor = isBanRa ? XLColor.FromHtml("#2563EB") : XLColor.FromHtml("#1D4ED8");
            BuildChiTietSheet(ws, invoices, taxAccount, title, isBanRa, from, to);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return Task.FromResult(stream.ToArray());
        }

        public Task<byte[]> ExportSmartProExcelAsync(List<Invoice> invoices, TaxAccount? taxAccount, string title)
        {
            using var workbook = new XLWorkbook();
            string myTaxCode = taxAccount?.TaxCode?.Trim() ?? "";

            // Phân loại danh sách hóa đơn: Chuẩn (OK) và Cần xem xét (Review)
            var okInvoices = new List<Invoice>();
            var reviewInvoices = new List<Invoice>();

            foreach (var inv in invoices.OrderBy(i => i.IssueDate).ThenBy(i => i.InvoiceNumber))
            {
                bool isBanRa = inv.InvoiceType == "BanRa";
                string sellerMst = (inv.SellerTaxCode ?? "").Trim();
                string buyerMst = (inv.BuyerTaxCode ?? "").Trim();

                bool isCancelled = inv.Status.Contains("hủy", StringComparison.OrdinalIgnoreCase);
                bool isReplaced = inv.Status.Contains("thay thế", StringComparison.OrdinalIgnoreCase);
                bool isAdjusted = inv.Status.Contains("điều chỉnh", StringComparison.OrdinalIgnoreCase);
                bool isMissingMst = isBanRa ? string.IsNullOrEmpty(buyerMst) : string.IsNullOrEmpty(sellerMst);
                bool isHighRisk = inv.RiskLevel == "HighRisk";

                if (isCancelled || isReplaced || isAdjusted || isMissingMst || isHighRisk)
                {
                    reviewInvoices.Add(inv);
                }
                else
                {
                    okInvoices.Add(inv);
                }
            }

            // Tạo 4 Sheets theo cấu trúc chuẩn Smart Pro (Hình 3 & Mẫu bố cục người dùng)
            var wsTongQuat = workbook.Worksheets.Add("HoaDon_TongQuat");
            var wsKtscOk = workbook.Worksheets.Add("Smart_KTSC_OK");
            var wsKtscReview = workbook.Worksheets.Add("Smart_KTSC_CAN_XEM_XET");

            bool isBanRaOverall = title.Contains("BÁN RA", StringComparison.OrdinalIgnoreCase)
                || (invoices.Any() && invoices.All(i => i.InvoiceType == "BanRa"));
            var wsBangKe = workbook.Worksheets.Add(isBanRaOverall ? "BangKe_BanRa" : "BangKe_MuaVao");

            // Màu sắc nhận diện các Tab sheet
            wsTongQuat.TabColor = XLColor.FromHtml("#F59E0B"); // Cam
            wsKtscOk.TabColor = XLColor.FromHtml("#06B6D4");    // Xanh ngọc Cyan (Active tab)
            wsKtscReview.TabColor = XLColor.FromHtml("#8B5CF6");// Tím
            wsBangKe.TabColor = XLColor.FromHtml("#10B981");    // Xanh lá

            // 1. Xây dựng Sheet Smart_KTSC_OK
            BuildSmartKtscSheet(
                wsKtscOk,
                okInvoices,
                taxAccount,
                "SỔ KẾ TOÁN CHI TIẾT - PHẦN MỀM SMART PRO (KTSC - HỢP LỆ)",
                XLColor.FromHtml("#0284C7"),
                false,
                myTaxCode);

            // 2. Xây dựng Sheet Smart_KTSC_CAN_XEM_XET
            BuildSmartKtscSheet(
                wsKtscReview,
                reviewInvoices,
                taxAccount,
                "SỔ KẾ TOÁN CHI TIẾT - DANH SÁCH CẦN XEM XÉT (KTSC - LƯU Ý)",
                XLColor.FromHtml("#7C3AED"),
                true,
                myTaxCode);

            // 3. Xây dựng Sheet HoaDon_TongQuat
            BuildTongQuatSheet(wsTongQuat, invoices, taxAccount, "BẢNG KÊ TỔNG QUÁT HÓA ĐƠN ĐIỆN TỬ");

            // 4. Xây dựng Sheet BangKe_BanRa / BangKe_MuaVao
            BuildBangKeGtgtSheet(
                wsBangKe,
                invoices,
                taxAccount,
                isBanRaOverall ? "BẢNG KÊ HÓA ĐƠN CHỨNG TỪ HÀNG HÓA DỊCH VỤ BÁN RA" : "BẢNG KÊ HÓA ĐƠN CHỨNG TỪ HÀNG HÓA DỊCH VỤ MUA VÀO",
                isBanRaOverall);

            using var outStream = new MemoryStream();
            workbook.SaveAs(outStream);
            return Task.FromResult(outStream.ToArray());
        }

        private void BuildSmartKtscSheet(
            IXLWorksheet ws,
            List<Invoice> targetInvoices,
            TaxAccount? taxAccount,
            string sheetTitle,
            XLColor themeColor,
            bool isReviewSheet,
            string myTaxCode)
        {
            ws.ShowGridLines = true;

            // --- 1. HEADER CÔNG TY (Góc trên bên trái) ---
            ws.Cell("A1").Value = taxAccount != null ? $"ĐƠN VỊ: {taxAccount.CompanyName.ToUpper()}" : "ĐƠN VỊ: CÔNG TY QUẢN LÝ TÀI CHÍNH KẾ TOÁN";
            ws.Cell("A1").Style.Font.Bold = true;
            ws.Cell("A1").Style.Font.FontSize = 10;
            ws.Range("A1:H1").Merge();

            ws.Cell("A2").Value = taxAccount != null ? $"MÃ SỐ THUẾ: {taxAccount.TaxCode}  -  ĐỊA CHỈ: {taxAccount.Address}" : "MÃ SỐ THUẾ: HỆ THỐNG KẾ TOÁN DOANH NGHIỆP";
            ws.Cell("A2").Style.Font.Italic = true;
            ws.Cell("A2").Style.Font.FontSize = 9;
            ws.Range("A2:H2").Merge();

            // --- 2. TIÊU ĐỀ BÁO CÁO (Chính giữa, chữ xanh dương đậm) ---
            ws.Cell("A4").Value = sheetTitle.ToUpper();
            ws.Cell("A4").Style.Font.Bold = true;
            ws.Cell("A4").Style.Font.FontSize = 14;
            ws.Cell("A4").Style.Font.FontColor = themeColor;
            ws.Range("A4:U4").Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            var fromDate = targetInvoices.Any() ? targetInvoices.Min(i => i.IssueDate) : DateTime.Now;
            var toDate = targetInvoices.Any() ? targetInvoices.Max(i => i.IssueDate) : DateTime.Now;
            ws.Cell("A5").Value = $"Kỳ hạch toán: Từ ngày {fromDate:dd/MM/yyyy} đến ngày {toDate:dd/MM/yyyy}  |  Tổng số chứng từ: {targetInvoices.Count:N0}";
            ws.Range("A5:U5").Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Font.SetItalic(true).Font.SetFontSize(9);

            // --- 3. TIÊU ĐỀ CỘT BẢNG (Dòng 7) ---
            int startRow = 7;
            string[] ktscHeaders = new[]
            {
                "NIBOT_GHICHU", "LCT", "SR_HD", "SOCT", "NGAYCT", "SO_HD", "NGAY_HD",
                "DIENGIAI", "TKNO", "MADTPNNO", "TKCO", "MADTPNCO", "MADMNO", "MADMCO",
                "DVT", "SOLUONG", "DONGIA", "THANHTIEN", "THUESUAT", "TIENTHUE", "TONGTIEN"
            };

            for (int col = 0; col < ktscHeaders.Length; col++)
            {
                var cell = ws.Cell(startRow, col + 1);
                cell.Value = ktscHeaders[col];
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Fill.BackgroundColor = themeColor;
                cell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                cell.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
                cell.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                cell.Style.Border.OutsideBorderColor = XLColor.FromHtml("#CBD5E1");
            }

            // Khối 3 cột đối soát/bổ trợ bên phải (Cột W, X, Y - cách cột V trắng)
            ws.Column(22).Width = 3; // Cột V ngăn cách
            string[] auxHeaders = new[] { "LOAI_HD", "CQT_CODE", "TRANG_THAI" };
            for (int col = 0; col < auxHeaders.Length; col++)
            {
                var cell = ws.Cell(startRow, 23 + col);
                cell.Value = auxHeaders[col];
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1E293B"); // Dark Slate
                cell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                cell.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
                cell.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                cell.Style.Border.OutsideBorderColor = XLColor.FromHtml("#CBD5E1");
            }
            ws.Row(startRow).Height = 26;

            // --- 4. CÁC DÒNG DỮ LIỆU CHỨNG TỪ (Bắt đầu từ dòng 8) ---
            int curRow = startRow + 1;
            int dataStartRow = curRow;

            foreach (var inv in targetInvoices)
            {
                bool isBanRa = inv.InvoiceType == "BanRa";
                string lctDefault = isBanRa ? "HDBR" : "HDMV";
                string cleanSymbol = (inv.InvoiceSymbol ?? "").Trim();
                string cleanNumber = (inv.InvoiceNumber ?? "").Trim();
                string soHdShort = cleanNumber.TrimStart('0');
                if (string.IsNullOrEmpty(soHdShort)) soHdShort = "1";

                string srHd = $"{cleanSymbol}{soHdShort}";
                string ngayHd = inv.IssueDate.ToString("dd/MM/yyyy");

                string sellerMst = (inv.SellerTaxCode ?? "").Trim();
                string buyerMst = (inv.BuyerTaxCode ?? "").Trim();
                string partnerName = isBanRa ? (inv.BuyerName ?? "") : (inv.SellerName ?? "");
                if (string.IsNullOrEmpty(partnerName)) partnerName = isBanRa ? "Khách hàng vãng lai" : "Nhà cung cấp";

                bool isCancelled = inv.Status.Contains("hủy", StringComparison.OrdinalIgnoreCase);
                bool isReplaced = inv.Status.Contains("thay thế", StringComparison.OrdinalIgnoreCase);
                bool isAdjusted = inv.Status.Contains("điều chỉnh", StringComparison.OrdinalIgnoreCase);

                string notePrefix = isReviewSheet
                    ? (isCancelled ? "HĐ_ĐÃ_HỦY" : (isReplaced ? "HĐ_THAY_THẾ" : (isAdjusted ? "HĐ_ĐIỀU_CHỈNH" : "CẦN_KIỂM_TRA")))
                    : "NIBOT_OK";

                var details = inv.Details.OrderBy(d => d.LineNumber).ToList();
                if (!details.Any())
                {
                    details.Add(new InvoiceDetail
                    {
                        LineNumber = 1,
                        ItemCode = GenerateSmartSlug(partnerName),
                        ItemName = $"Bán hàng hóa/dịch vụ theo HĐ số {soHdShort}",
                        Unit = "Lần",
                        Quantity = 1,
                        UnitPrice = inv.AmountBeforeTax,
                        AmountBeforeTax = inv.AmountBeforeTax,
                        TaxRate = inv.AmountBeforeTax > 0 ? Math.Round((inv.TaxAmount / inv.AmountBeforeTax) * 100, 0) : 0,
                        TaxAmount = inv.TaxAmount,
                        TotalAmount = inv.TotalAmount
                    });
                }

                // 4.1. Điền từng dòng hàng hóa
                foreach (var item in details)
                {
                    string madm = !string.IsNullOrEmpty(item.ItemCode)
                        ? item.ItemCode.Trim().ToUpper()
                        : GenerateSmartSlug(item.ItemName);

                    string dienGiai = isBanRa
                        ? $"Bán hàng cho {partnerName.ToUpper()}"
                        : $"Mua hàng của {partnerName.ToUpper()}";

                    if (!string.IsNullOrEmpty(item.ItemName) && !item.ItemName.StartsWith("Bán hàng"))
                    {
                        dienGiai += $" - {item.ItemName}";
                    }

                    string tkNo = isBanRa ? "131" : "1561";
                    string tkCo = isBanRa ? "5111" : "331";

                    ws.Cell(curRow, 1).Value = notePrefix;
                    ws.Cell(curRow, 2).Value = lctDefault;
                    ws.Cell(curRow, 3).Value = srHd;
                    ws.Cell(curRow, 4).Value = soHdShort;
                    ws.Cell(curRow, 5).Value = ngayHd;
                    if (int.TryParse(soHdShort, out var num)) ws.Cell(curRow, 6).Value = num;
                    else ws.Cell(curRow, 6).Value = soHdShort;
                    ws.Cell(curRow, 7).Value = ngayHd;
                    ws.Cell(curRow, 8).Value = dienGiai;

                    ws.Cell(curRow, 9).Value = tkNo;
                    ws.Cell(curRow, 10).Value = isBanRa ? (string.IsNullOrEmpty(buyerMst) ? "KHACHLE" : buyerMst) : myTaxCode;
                    ws.Cell(curRow, 11).Value = tkCo;
                    ws.Cell(curRow, 12).Value = isBanRa ? myTaxCode : sellerMst;
                    ws.Cell(curRow, 13).Value = "";
                    ws.Cell(curRow, 14).Value = madm;

                    ws.Cell(curRow, 15).Value = item.Unit ?? "";
                    ws.Cell(curRow, 16).Value = item.Quantity;
                    ws.Cell(curRow, 17).Value = item.UnitPrice;
                    ws.Cell(curRow, 18).Value = item.AmountBeforeTax;
                    ws.Cell(curRow, 19).Value = item.TaxRate;
                    ws.Cell(curRow, 20).Value = item.TaxAmount;
                    ws.Cell(curRow, 21).Value = item.TotalAmount;

                    // Khối 3 cột phụ trợ bên phải (Chữ màu xanh dương)
                    ws.Cell(curRow, 23).Value = isBanRa ? "BÁN RA" : "MUA VÀO";
                    ws.Cell(curRow, 24).Value = !string.IsNullOrEmpty(inv.TaxAuthorityCode) ? inv.TaxAuthorityCode : (inv.HasTaxCode ? "CÓ MÃ" : "KHÔNG MÃ");
                    ws.Cell(curRow, 25).Value = inv.Status;

                    for (int c = 23; c <= 25; c++)
                    {
                        ws.Cell(curRow, c).Style.Font.FontColor = XLColor.FromHtml("#1D4ED8"); // Blue text
                        ws.Cell(curRow, c).Style.Font.Bold = true;
                        ws.Cell(curRow, c).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    }

                    // Định dạng số & viền
                    ws.Cell(curRow, 16).Style.NumberFormat.Format = "#,##0.00";
                    ws.Cell(curRow, 17).Style.NumberFormat.Format = "#,##0";
                    ws.Cell(curRow, 18).Style.NumberFormat.Format = "#,##0";
                    ws.Cell(curRow, 20).Style.NumberFormat.Format = "#,##0";
                    ws.Cell(curRow, 21).Style.NumberFormat.Format = "#,##0";

                    for (int c = 1; c <= 21; c++)
                    {
                        ws.Cell(curRow, c).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                        ws.Cell(curRow, c).Style.Border.OutsideBorderColor = XLColor.FromHtml("#E2E8F0");
                    }
                    for (int c = 23; c <= 25; c++)
                    {
                        ws.Cell(curRow, c).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                        ws.Cell(curRow, c).Style.Border.OutsideBorderColor = XLColor.FromHtml("#E2E8F0");
                    }

                    // Nếu hóa đơn có trạng thái cảnh báo, highlight nhẹ dòng
                    if (isCancelled || isReplaced || isAdjusted)
                    {
                        ws.Cell(curRow, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#FEE2E2");
                        ws.Cell(curRow, 1).Style.Font.FontColor = XLColor.FromHtml("#B91C1C");
                        ws.Cell(curRow, 1).Style.Font.Bold = true;
                    }

                    curRow++;
                }

                // 4.2. Điền dòng thuế GTGT riêng (nếu thuế > 0)
                if (inv.TaxAmount > 0)
                {
                    string tkNoThue = isBanRa ? "131" : "1331";
                    string tkCoThue = isBanRa ? "33311" : "331";

                    ws.Cell(curRow, 1).Value = notePrefix.Replace("OK", "THUE");
                    ws.Cell(curRow, 2).Value = isBanRa ? "HDTAN" : lctDefault;
                    ws.Cell(curRow, 3).Value = srHd;
                    ws.Cell(curRow, 4).Value = soHdShort;
                    ws.Cell(curRow, 5).Value = ngayHd;
                    if (int.TryParse(soHdShort, out var numT)) ws.Cell(curRow, 6).Value = numT;
                    else ws.Cell(curRow, 6).Value = soHdShort;
                    ws.Cell(curRow, 7).Value = ngayHd;
                    ws.Cell(curRow, 8).Value = $"Thuế GTGT HĐ số {cleanNumber} - {cleanSymbol}";

                    ws.Cell(curRow, 9).Value = tkNoThue;
                    ws.Cell(curRow, 10).Value = isBanRa ? (string.IsNullOrEmpty(buyerMst) ? "KHACHLE" : buyerMst) : myTaxCode;
                    ws.Cell(curRow, 11).Value = tkCoThue;
                    ws.Cell(curRow, 12).Value = isBanRa ? myTaxCode : sellerMst;
                    ws.Cell(curRow, 13).Value = "";
                    ws.Cell(curRow, 14).Value = "";

                    ws.Cell(curRow, 15).Value = "";
                    ws.Cell(curRow, 16).Value = 0;
                    ws.Cell(curRow, 17).Value = 0;
                    ws.Cell(curRow, 18).Value = 0;
                    ws.Cell(curRow, 19).Value = inv.AmountBeforeTax > 0 ? Math.Round((inv.TaxAmount / inv.AmountBeforeTax) * 100, 0) : 0;
                    ws.Cell(curRow, 20).Value = inv.TaxAmount;
                    ws.Cell(curRow, 21).Value = inv.TaxAmount;

                    // Khối 3 cột phụ trợ bên phải cho dòng thuế
                    ws.Cell(curRow, 23).Value = isBanRa ? "THUẾ BÁN RA" : "THUẾ MUA VÀO";
                    ws.Cell(curRow, 24).Value = !string.IsNullOrEmpty(inv.TaxAuthorityCode) ? inv.TaxAuthorityCode : "THUẾ GTGT";
                    ws.Cell(curRow, 25).Value = inv.Status;

                    for (int c = 23; c <= 25; c++)
                    {
                        ws.Cell(curRow, c).Style.Font.FontColor = XLColor.FromHtml("#1D4ED8");
                        ws.Cell(curRow, c).Style.Font.Bold = true;
                        ws.Cell(curRow, c).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    }

                    // HIGHLIGHT MÀU ĐỎ NỔI BẬT DÒNG THUẾ GTGT (Y hệt các ô màu đỏ xuất hiện định kỳ trong ảnh mẫu!)
                    ws.Cell(curRow, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#FEE2E2");
                    ws.Cell(curRow, 1).Style.Font.FontColor = XLColor.FromHtml("#B91C1C");
                    ws.Cell(curRow, 2).Style.Fill.BackgroundColor = XLColor.FromHtml("#EF4444"); // Đỏ tươi
                    ws.Cell(curRow, 2).Style.Font.FontColor = XLColor.White;
                    ws.Cell(curRow, 2).Style.Font.Bold = true;

                    ws.Cell(curRow, 20).Style.NumberFormat.Format = "#,##0";
                    ws.Cell(curRow, 21).Style.NumberFormat.Format = "#,##0";

                    for (int c = 1; c <= 21; c++)
                    {
                        ws.Cell(curRow, c).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                        ws.Cell(curRow, c).Style.Border.OutsideBorderColor = XLColor.FromHtml("#E2E8F0");
                    }
                    for (int c = 23; c <= 25; c++)
                    {
                        ws.Cell(curRow, c).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                        ws.Cell(curRow, c).Style.Border.OutsideBorderColor = XLColor.FromHtml("#E2E8F0");
                    }

                    curRow++;
                }
            }

            int lastDataRow = Math.Max(dataStartRow, curRow - 1);

            // --- 5. DÒNG TỔNG CỘNG CHÍNH ---
            ws.Cell(curRow, 1).Value = "TỔNG CỘNG PHÁT SINH SỔ KTSC:";
            ws.Range(curRow, 1, curRow, 17).Merge().Style.Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);

            ws.Cell(curRow, 18).FormulaA1 = lastDataRow >= dataStartRow ? $"SUM(R{dataStartRow}:R{lastDataRow})" : "0";
            ws.Cell(curRow, 20).FormulaA1 = lastDataRow >= dataStartRow ? $"SUM(T{dataStartRow}:T{lastDataRow})" : "0";
            ws.Cell(curRow, 21).FormulaA1 = lastDataRow >= dataStartRow ? $"SUM(U{dataStartRow}:U{lastDataRow})" : "0";

            ws.Cell(curRow, 18).Style.Font.Bold = true;
            ws.Cell(curRow, 20).Style.Font.Bold = true;
            ws.Cell(curRow, 21).Style.Font.Bold = true;

            ws.Cell(curRow, 18).Style.NumberFormat.Format = "#,##0";
            ws.Cell(curRow, 20).Style.NumberFormat.Format = "#,##0";
            ws.Cell(curRow, 21).Style.NumberFormat.Format = "#,##0";

            ws.Range(curRow, 1, curRow, 21).Style.Fill.BackgroundColor = XLColor.FromHtml("#E2E8F0");
            ws.Range(curRow, 1, curRow, 21).Style.Border.SetTopBorder(XLBorderStyleValues.Thin);
            ws.Range(curRow, 1, curRow, 21).Style.Border.SetBottomBorder(XLBorderStyleValues.Double);

            int totalRow = curRow;
            curRow++;

            // --- 6. KHỐI TỔNG KẾT MÀU VÀNG NỔI BẬT (#FFFF00) Ở CHÂN BẢNG (Như trong ảnh mẫu) ---
            void FormatYellowRow(int r)
            {
                for (int c = 1; c <= 21; c++)
                {
                    ws.Cell(r, c).Style.Fill.BackgroundColor = XLColor.FromHtml("#FFFF00"); // Yellow
                    ws.Cell(r, c).Style.Font.Bold = true;
                    ws.Cell(r, c).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                    ws.Cell(r, c).Style.Border.OutsideBorderColor = XLColor.Black;
                }
                for (int c = 23; c <= 25; c++)
                {
                    ws.Cell(r, c).Style.Fill.BackgroundColor = XLColor.FromHtml("#FFFF00");
                    ws.Cell(r, c).Style.Font.Bold = true;
                    ws.Cell(r, c).Style.Font.FontColor = XLColor.FromHtml("#1D4ED8");
                    ws.Cell(r, c).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    ws.Cell(r, c).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                    ws.Cell(r, c).Style.Border.OutsideBorderColor = XLColor.Black;
                }
            }

            // Dòng Vàng 1: Tổng Doanh số tiền hàng chưa thuế
            ws.Range(curRow, 1, curRow, 17).Merge().Value = "TỔNG CỘNG DOANH SỐ TIỀN HÀNG CHƯA THUẾ (THANHTIEN):";
            ws.Range(curRow, 1, curRow, 17).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
            ws.Cell(curRow, 18).FormulaA1 = $"=R{totalRow}";
            ws.Cell(curRow, 18).Style.NumberFormat.Format = "#,##0";
            ws.Range(curRow, 19, curRow, 21).Merge();
            ws.Range(curRow, 23, curRow, 25).Merge().Value = "[KHỚP TIỀN HÀNG]";
            FormatYellowRow(curRow);
            curRow++;

            // Dòng Vàng 2: Tổng Tiền thuế GTGT
            ws.Range(curRow, 1, curRow, 17).Merge().Value = "TỔNG CỘNG TIỀN THUẾ GIÁ TRỊ GIA TĂNG (TIENTHUE):";
            ws.Range(curRow, 1, curRow, 17).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
            ws.Range(curRow, 18, curRow, 19).Merge();
            ws.Cell(curRow, 20).FormulaA1 = $"=T{totalRow}";
            ws.Cell(curRow, 20).Style.NumberFormat.Format = "#,##0";
            ws.Cell(curRow, 21).Value = "";
            ws.Range(curRow, 23, curRow, 25).Merge().Value = "[KHỚP TIỀN THUẾ]";
            FormatYellowRow(curRow);
            curRow++;

            // Dòng Vàng 3: Tổng Tiền thanh toán toàn bộ
            ws.Range(curRow, 1, curRow, 17).Merge().Value = "TỔNG CỘNG TIỀN THANH TOÁN TOÀN BỘ HÓA ĐƠN (TONGTIEN):";
            ws.Range(curRow, 1, curRow, 17).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
            ws.Range(curRow, 18, curRow, 20).Merge();
            ws.Cell(curRow, 21).FormulaA1 = $"=U{totalRow}";
            ws.Cell(curRow, 21).Style.NumberFormat.Format = "#,##0";
            ws.Range(curRow, 23, curRow, 25).Merge().Value = "[KHỚP TỔNG THANH TOÁN]";
            FormatYellowRow(curRow);
            curRow++;

            // Dòng Vàng 4: Trong đó Doanh số thuế suất 0% / KCT
            decimal sum0 = targetInvoices.Where(i => i.TaxAmount == 0).Sum(i => i.AmountBeforeTax);
            ws.Range(curRow, 1, curRow, 17).Merge().Value = "TRONG ĐÓ: DOANH SỐ HÀNG HÓA THUẾ SUẤT 0% & KCT:";
            ws.Range(curRow, 1, curRow, 17).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
            ws.Cell(curRow, 18).Value = sum0;
            ws.Cell(curRow, 18).Style.NumberFormat.Format = "#,##0";
            ws.Range(curRow, 19, curRow, 21).Merge();
            ws.Range(curRow, 23, curRow, 25).Merge().Value = "[THUẾ SUẤT 0% / KCT]";
            FormatYellowRow(curRow);
            curRow++;

            // Dòng Vàng 5: Trong đó Doanh số thuế suất 5%
            decimal sum5 = targetInvoices.Where(i => i.TaxAmount > 0 && Math.Round((i.TaxAmount / (i.AmountBeforeTax > 0 ? i.AmountBeforeTax : 1)) * 100, 0) == 5).Sum(i => i.AmountBeforeTax);
            ws.Range(curRow, 1, curRow, 17).Merge().Value = "TRONG ĐÓ: DOANH SỐ HÀNG HÓA THUẾ SUẤT 5%:";
            ws.Range(curRow, 1, curRow, 17).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
            ws.Cell(curRow, 18).Value = sum5;
            ws.Cell(curRow, 18).Style.NumberFormat.Format = "#,##0";
            ws.Range(curRow, 19, curRow, 21).Merge();
            ws.Range(curRow, 23, curRow, 25).Merge().Value = "[THUẾ SUẤT 5%]";
            FormatYellowRow(curRow);
            curRow++;

            // Dòng Vàng 6: Trong đó Doanh số thuế suất 8% & 10%
            decimal sum10 = targetInvoices.Where(i => i.TaxAmount > 0 && Math.Round((i.TaxAmount / (i.AmountBeforeTax > 0 ? i.AmountBeforeTax : 1)) * 100, 0) >= 8).Sum(i => i.AmountBeforeTax);
            ws.Range(curRow, 1, curRow, 17).Merge().Value = "TRONG ĐÓ: DOANH SỐ HÀNG HÓA THUẾ SUẤT 8% & 10%:";
            ws.Range(curRow, 1, curRow, 17).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
            ws.Cell(curRow, 18).Value = sum10;
            ws.Cell(curRow, 18).Style.NumberFormat.Format = "#,##0";
            ws.Range(curRow, 19, curRow, 21).Merge();
            ws.Range(curRow, 23, curRow, 25).Merge().Value = "[THUẾ SUẤT 8% / 10%]";
            FormatYellowRow(curRow);
            curRow++;

            // --- 7. PHẦN CHỮ KÝ (Signatures) ---
            curRow += 2;
            ws.Range(curRow, 15, curRow, 21).Merge().Value = $"Ngày {DateTime.Now:dd} tháng {DateTime.Now:MM} năm {DateTime.Now:yyyy}";
            ws.Range(curRow, 15, curRow, 21).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Font.SetItalic(true);

            curRow++;
            ws.Range(curRow, 2, curRow, 5).Merge().Value = "NGƯỜI LẬP BIỂU";
            ws.Range(curRow, 8, curRow, 12).Merge().Value = "KẾ TOÁN TRƯỞNG";
            ws.Range(curRow, 15, curRow, 21).Merge().Value = "GIÁM ĐỐC / ĐẠI DIỆN PHÁP LUẬT";

            ws.Range(curRow, 2, curRow, 5).Style.Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            ws.Range(curRow, 8, curRow, 12).Style.Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            ws.Range(curRow, 15, curRow, 21).Style.Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            curRow++;
            ws.Range(curRow, 2, curRow, 5).Merge().Value = "(Ký, ghi rõ họ tên)";
            ws.Range(curRow, 8, curRow, 12).Merge().Value = "(Ký, ghi rõ họ tên)";
            ws.Range(curRow, 15, curRow, 21).Merge().Value = "(Ký, đóng dấu, ghi rõ họ tên)";

            ws.Range(curRow, 2, curRow, 5).Style.Font.SetItalic(true).Font.SetFontSize(9).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            ws.Range(curRow, 8, curRow, 12).Style.Font.SetItalic(true).Font.SetFontSize(9).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            ws.Range(curRow, 15, curRow, 21).Style.Font.SetItalic(true).Font.SetFontSize(9).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            // Tối ưu tốc độ cao: Đặt độ rộng chuẩn cho các cột
            ws.Column(1).Width = 15;
            ws.Column(2).Width = 12;
            ws.Column(3).Width = 12;
            ws.Column(4).Width = 14;
            ws.Column(5).Width = 14;
            ws.Column(6).Width = 10;
            ws.Column(7).Width = 10;
            ws.Column(8).Width = 35; // Diễn giải
            ws.Column(9).Width = 16;
            ws.Column(10).Width = 16;
            ws.Column(11).Width = 16;
            ws.Column(12).Width = 14;
            ws.Column(13).Width = 16;
            ws.Column(14).Width = 14;
            ws.Column(15).Width = 16;
            ws.Column(16).Width = 16;
            ws.Column(17).Width = 16;
            ws.Column(18).Width = 16;
            ws.Column(19).Width = 16;
            ws.Column(20).Width = 16;
            ws.Column(21).Width = 16;
            ws.Column(22).Width = 3; // Cột V ngăn cách
        }

        private void BuildTongQuatSheet(
            IXLWorksheet ws,
            List<Invoice> invoices,
            TaxAccount? taxAccount,
            string sheetTitle)
        {
            ws.ShowGridLines = true;

            ws.Cell("A1").Value = taxAccount != null ? $"ĐƠN VỊ: {taxAccount.CompanyName.ToUpper()}" : "ĐƠN VỊ: DOANH NGHIỆP NỘP THUẾ";
            ws.Cell("A1").Style.Font.Bold = true;
            ws.Cell("A1").Style.Font.FontSize = 10;
            ws.Range("A1:H1").Merge();

            ws.Cell("A2").Value = taxAccount != null ? $"MÃ SỐ THUẾ: {taxAccount.TaxCode}  -  ĐỊA CHỈ: {taxAccount.Address}" : "";
            ws.Cell("A2").Style.Font.Italic = true;
            ws.Cell("A2").Style.Font.FontSize = 9;
            ws.Range("A2:H2").Merge();

            ws.Cell("A4").Value = sheetTitle.ToUpper();
            ws.Cell("A4").Style.Font.Bold = true;
            ws.Cell("A4").Style.Font.FontSize = 14;
            ws.Cell("A4").Style.Font.FontColor = XLColor.FromHtml("#D97706"); // Amber
            ws.Range("A4:O4").Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            var fromDate = invoices.Any() ? invoices.Min(i => i.IssueDate) : DateTime.Now;
            var toDate = invoices.Any() ? invoices.Max(i => i.IssueDate) : DateTime.Now;
            ws.Cell("A5").Value = $"Kỳ báo cáo: Từ ngày {fromDate:dd/MM/yyyy} đến ngày {toDate:dd/MM/yyyy}  |  Tổng số hóa đơn: {invoices.Count:N0}";
            ws.Range("A5:O5").Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Font.SetItalic(true).Font.SetFontSize(9);

            int startRow = 7;
            string[] tqHeaders = new[]
            {
                "STT", "Loại HĐ", "Ký hiệu HĐ", "Số HĐ", "Ngày lập",
                "MST Người bán", "Tên Người bán", "MST Người mua", "Tên Người mua",
                "Tiền chưa thuế (VND)", "Tiền thuế GTGT (VND)", "Tổng cộng (VND)",
                "Số mặt hàng", "Trạng thái", "Mã CQT"
            };

            for (int col = 0; col < tqHeaders.Length; col++)
            {
                var cell = ws.Cell(startRow, col + 1);
                cell.Value = tqHeaders[col];
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#D97706");
                cell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                cell.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            }
            ws.Row(startRow).Height = 26;

            int rowTq = startRow + 1;
            int sttTq = 1;
            foreach (var inv in invoices.OrderBy(i => i.IssueDate))
            {
                ws.Cell(rowTq, 1).Value = sttTq++;
                ws.Cell(rowTq, 1).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(rowTq, 2).Value = inv.InvoiceType == "BanRa" ? "BÁN RA" : "MUA VÀO";
                ws.Cell(rowTq, 3).Value = inv.InvoiceSymbol;
                ws.Cell(rowTq, 4).Value = inv.InvoiceNumber;
                ws.Cell(rowTq, 5).Value = inv.IssueDate.ToString("dd/MM/yyyy");
                ws.Cell(rowTq, 6).Value = inv.SellerTaxCode;
                ws.Cell(rowTq, 7).Value = inv.SellerName;
                ws.Cell(rowTq, 8).Value = inv.BuyerTaxCode ?? "";
                ws.Cell(rowTq, 9).Value = inv.BuyerName ?? "";
                ws.Cell(rowTq, 10).Value = inv.AmountBeforeTax;
                ws.Cell(rowTq, 11).Value = inv.TaxAmount;
                ws.Cell(rowTq, 12).Value = inv.TotalAmount;
                ws.Cell(rowTq, 13).Value = inv.Details.Count;
                ws.Cell(rowTq, 14).Value = inv.Status;
                ws.Cell(rowTq, 15).Value = inv.TaxAuthorityCode ?? "";

                ws.Cell(rowTq, 10).Style.NumberFormat.Format = "#,##0";
                ws.Cell(rowTq, 11).Style.NumberFormat.Format = "#,##0";
                ws.Cell(rowTq, 12).Style.NumberFormat.Format = "#,##0";

                for (int c = 1; c <= 15; c++)
                {
                    ws.Cell(rowTq, c).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                    ws.Cell(rowTq, c).Style.Border.OutsideBorderColor = XLColor.FromHtml("#E2E8F0");
                }

                rowTq++;
            }

            int lastDataRow = rowTq - 1;
            ws.Cell(rowTq, 1).Value = "TỔNG CỘNG:";
            ws.Range(rowTq, 1, rowTq, 9).Merge().Style.Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
            ws.Cell(rowTq, 10).FormulaA1 = lastDataRow >= startRow + 1 ? $"SUM(J{startRow + 1}:J{lastDataRow})" : "0";
            ws.Cell(rowTq, 11).FormulaA1 = lastDataRow >= startRow + 1 ? $"SUM(K{startRow + 1}:K{lastDataRow})" : "0";
            ws.Cell(rowTq, 12).FormulaA1 = lastDataRow >= startRow + 1 ? $"SUM(L{startRow + 1}:L{lastDataRow})" : "0";

            ws.Cell(rowTq, 10).Style.Font.Bold = true;
            ws.Cell(rowTq, 11).Style.Font.Bold = true;
            ws.Cell(rowTq, 12).Style.Font.Bold = true;

            ws.Cell(rowTq, 10).Style.NumberFormat.Format = "#,##0";
            ws.Cell(rowTq, 11).Style.NumberFormat.Format = "#,##0";
            ws.Cell(rowTq, 12).Style.NumberFormat.Format = "#,##0";

            ws.Range(rowTq, 1, rowTq, 15).Style.Fill.BackgroundColor = XLColor.FromHtml("#FEF3C7");
            ws.Range(rowTq, 1, rowTq, 15).Style.Border.SetTopBorder(XLBorderStyleValues.Thin);
            ws.Range(rowTq, 1, rowTq, 15).Style.Border.SetBottomBorder(XLBorderStyleValues.Double);

            // Tối ưu tốc độ cao: Đặt độ rộng chuẩn cho các cột
            ws.Column(1).Width = 7;
            ws.Column(2).Width = 12;
            ws.Column(3).Width = 14;
            ws.Column(4).Width = 12;
            ws.Column(5).Width = 12;
            ws.Column(6).Width = 16;
            ws.Column(7).Width = 35;
            ws.Column(8).Width = 16;
            ws.Column(9).Width = 35;
            ws.Column(10).Width = 16;
            ws.Column(11).Width = 16;
            ws.Column(12).Width = 16;
            ws.Column(13).Width = 16;
            ws.Column(14).Width = 18;
            ws.Column(15).Width = 20;
        }

        private static (int templateNum, string cleanSymbol) SplitTemplateAndSymbol(Invoice inv)
        {
            string rawSym = (inv.InvoiceSymbol ?? "").Trim();
            string rawTpl = (inv.TemplateCode ?? "").Trim();
            int tpl = 1;
            if (!string.IsNullOrEmpty(rawTpl) && int.TryParse(rawTpl, out var parsedTpl) && parsedTpl > 0)
            {
                tpl = parsedTpl;
            }
            else if (rawSym.Length > 1 && char.IsDigit(rawSym[0]))
            {
                tpl = rawSym[0] - '0';
            }

            string sym = rawSym.Length > 1 && char.IsDigit(rawSym[0]) ? rawSym.Substring(1) : rawSym;
            return (tpl, sym);
        }

        private static string ResolveVerificationResult(Invoice inv)
        {
            if (!string.IsNullOrWhiteSpace(inv.VerificationResult))
                return inv.VerificationResult;
            var (_, sym) = SplitTemplateAndSymbol(inv);
            if (!string.IsNullOrWhiteSpace(inv.TaxAuthorityCode) || sym.StartsWith("C", StringComparison.OrdinalIgnoreCase))
                return "Đã cấp mã hoá đơn";
            return "Tổng cục thuế đã nhận không mã";
        }

        private void BuildDanhSachHoaDonVaoSheet(IXLWorksheet ws, List<Invoice> invoices, TaxAccount? taxAccount, DateTime fromDate, DateTime toDate)
        {
            ws.ShowGridLines = true;

            var (compName, compTaxCode, compAddress) = ResolveCompanyInfo(taxAccount, invoices, false);

            ws.Cell("A1").Value = $"ĐƠN VỊ: {compName.ToUpper()}";
            ws.Cell("A1").Style.Font.Bold = true;
            ws.Cell("A1").Style.Font.FontSize = 10;
            ws.Range("A1:G1").Merge();

            ws.Cell("A2").Value = $"MÃ SỐ THUẾ: {compTaxCode}  -  ĐỊA CHỈ: {compAddress}";
            ws.Cell("A2").Style.Font.Italic = true;
            ws.Cell("A2").Style.Font.FontSize = 9;
            ws.Range("A2:G2").Merge();

            ws.Cell("A3").Value = "DANH SÁCH HÓA ĐƠN";
            ws.Cell("A3").Style.Font.Bold = true;
            ws.Cell("A3").Style.Font.FontSize = 14;
            ws.Range("A3:V3").Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            ws.Cell("A4").Value = $"Từ ngày {fromDate:dd-MM-yyyy} đến ngày {toDate:dd-MM-yyyy}";
            ws.Cell("A4").Style.Font.FontSize = 11;
            ws.Range("A4:V4").Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            int startRow = 6;
            string[] headers = new[]
            {
                "STT", "Ký hiệu mẫu số", "Ký hiệu hóa đơn", "Số hóa đơn", "Ngày lập",
                "MST người bán/MST người xuất hàng", "Tên người bán/Tên người xuất hàng", "Địa chỉ người bán",
                "MST người mua/MST người nhận hàng", "Tên người mua/Tên người nhận hàng",
                "Tổng tiền chưa thuế", "Tổng tiền thuế", "Tổng tiền chiết khấu thương mại", "Tổng tiền phí", "Tổng tiền thanh toán",
                "Đơn vị tiền tệ", "Tỷ giá", "Trạng thái hóa đơn", "Đường dẫn tra cứu hóa đơn",
                "Mã tra cứu hóa đơn", "Kết quả kiểm tra hóa đơn", "Tên file xuất hóa đơn (XML/HTML/PDF)"
            };

            var headerFill = XLColor.FromHtml("#FFC000");
            for (int col = 0; col < headers.Length; col++)
            {
                var cell = ws.Cell(startRow, col + 1);
                cell.Value = headers[col];
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontSize = 11;
                cell.Style.Font.FontColor = XLColor.Black;
                cell.Style.Fill.BackgroundColor = headerFill;
                cell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                cell.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
                cell.Style.Alignment.SetWrapText(true);
                cell.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            }
            ws.Row(startRow).Height = 30;

            int r = startRow + 1;
            int stt = 1;

            foreach (var inv in invoices)
            {
                var (tplNum, cleanSym) = SplitTemplateAndSymbol(inv);
                bool hasLongNum = long.TryParse(inv.InvoiceNumber, out var sn);
                string soHdStr = hasLongNum ? sn.ToString() : inv.InvoiceNumber;
                string sellerMst = inv.SellerTaxCode ?? "";
                string fileName = $"{inv.IssueDate:yyyy-MM-dd}_{soHdStr}_{sellerMst}";

                ws.Cell(r, 1).Value = stt++;
                ws.Cell(r, 2).Value = tplNum;
                ws.Cell(r, 3).Value = cleanSym;
                if (hasLongNum) ws.Cell(r, 4).Value = sn; else ws.Cell(r, 4).Value = soHdStr;
                ws.Cell(r, 5).Value = inv.IssueDate.ToString("dd/MM/yyyy");
                ws.Cell(r, 6).Value = sellerMst;
                ws.Cell(r, 7).Value = inv.SellerName ?? "";
                ws.Cell(r, 8).Value = inv.SellerAddress ?? "";
                ws.Cell(r, 9).Value = !string.IsNullOrEmpty(inv.BuyerTaxCode) ? inv.BuyerTaxCode : compTaxCode;
                ws.Cell(r, 10).Value = !string.IsNullOrEmpty(inv.BuyerName) ? inv.BuyerName : compName;
                ws.Cell(r, 11).Value = inv.AmountBeforeTax;
                ws.Cell(r, 12).Value = inv.TaxAmount;
                ws.Cell(r, 13).Value = inv.DiscountAmount;
                if (inv.FeeAmount > 0) ws.Cell(r, 14).Value = inv.FeeAmount; else ws.Cell(r, 14).Value = "";
                ws.Cell(r, 15).Value = inv.TotalAmount;
                ws.Cell(r, 16).Value = !string.IsNullOrEmpty(inv.Currency) ? inv.Currency : "VND";
                ws.Cell(r, 17).Value = inv.ExchangeRate > 0 ? inv.ExchangeRate : 1m;
                ws.Cell(r, 18).Value = string.IsNullOrEmpty(inv.Status) ? "Hóa đơn mới" : inv.Status;
                ws.Cell(r, 19).Value = inv.LookupUrl ?? "";
                ws.Cell(r, 20).Value = !string.IsNullOrEmpty(inv.LookupCode) ? inv.LookupCode : (inv.TaxAuthorityCode ?? "");
                ws.Cell(r, 21).Value = ResolveVerificationResult(inv);
                ws.Cell(r, 22).Value = fileName;

                ws.Cell(r, 1).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(r, 2).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(r, 3).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(r, 4).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(r, 5).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(r, 6).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(r, 9).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(r, 16).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(r, 17).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(r, 18).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                ws.Cell(r, 11).Style.NumberFormat.Format = "#,##0";
                ws.Cell(r, 12).Style.NumberFormat.Format = "#,##0";
                ws.Cell(r, 13).Style.NumberFormat.Format = "#,##0";
                ws.Cell(r, 15).Style.NumberFormat.Format = "#,##0";

                for (int c = 1; c <= headers.Length; c++)
                {
                    ws.Cell(r, c).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                    ws.Cell(r, c).Style.Border.OutsideBorderColor = XLColor.FromHtml("#D1D5DB");
                }
                r++;
            }

            // Preset column widths for sub-second generation
            int[] dsvColWidths = { 6, 10, 14, 12, 12, 16, 35, 36, 16, 32, 16, 16, 16, 16, 18, 8, 10, 16, 20, 30, 36, 28 };
            for (int i = 0; i < dsvColWidths.Length; i++)
            {
                ws.Column(i + 1).Width = dsvColWidths[i];
            }
        }

        private void BuildDanhSachHoaDonRaSheet(IXLWorksheet ws, List<Invoice> invoices, TaxAccount? taxAccount, DateTime fromDate, DateTime toDate)
        {
            ws.ShowGridLines = true;

            var (compName, compTaxCode, compAddress) = ResolveCompanyInfo(taxAccount, invoices, true);

            ws.Cell("A1").Value = $"ĐƠN VỊ: {compName.ToUpper()}";
            ws.Cell("A1").Style.Font.Bold = true;
            ws.Cell("A1").Style.Font.FontSize = 10;
            ws.Range("A1:G1").Merge();

            ws.Cell("A2").Value = $"MÃ SỐ THUẾ: {compTaxCode}  -  ĐỊA CHỈ: {compAddress}";
            ws.Cell("A2").Style.Font.Italic = true;
            ws.Cell("A2").Style.Font.FontSize = 9;
            ws.Range("A2:G2").Merge();

            ws.Cell("A3").Value = "DANH SÁCH HÓA ĐƠN";
            ws.Cell("A3").Style.Font.Bold = true;
            ws.Cell("A3").Style.Font.FontSize = 14;
            ws.Range("A3:W3").Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            ws.Cell("A4").Value = $"Từ ngày {fromDate:dd-MM-yyyy} đến ngày {toDate:dd-MM-yyyy}";
            ws.Cell("A4").Style.Font.FontSize = 11;
            ws.Range("A4:W4").Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            int startRow = 6;
            string[] headers = new[]
            {
                "STT", "Ký hiệu mẫu số", "Ký hiệu hóa đơn", "Số hóa đơn", "Ngày lập",
                "MST người bán/MST người xuất hàng", "Tên người bán/Tên người xuất hàng",
                "MST người mua/MST người nhận hàng", "Tên người mua/Tên người nhận hàng", "Địa chỉ người mua",
                "Tổng tiền chưa thuế", "Tổng tiền thuế", "Tổng tiền chiết khấu thương mại", "Tổng tiền phí", "Tổng tiền thanh toán",
                "Đơn vị tiền tệ", "Tỷ giá", "Trạng thái hóa đơn", "Kết quả kiểm tra hóa đơn",
                "Đường dẫn tra cứu hóa đơn", "Mã tra cứu hóa đơn", "Kết quả kiểm tra hóa đơn", "Tên file xuất hóa đơn (XML/HTML/PDF)"
            };

            var headerFill = XLColor.FromHtml("#FFC000");
            for (int col = 0; col < headers.Length; col++)
            {
                var cell = ws.Cell(startRow, col + 1);
                cell.Value = headers[col];
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontSize = 11;
                cell.Style.Font.FontColor = XLColor.Black;
                cell.Style.Fill.BackgroundColor = headerFill;
                cell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                cell.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
                cell.Style.Alignment.SetWrapText(true);
                cell.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            }
            ws.Row(startRow).Height = 30;

            int r = startRow + 1;
            int stt = 1;

            foreach (var inv in invoices)
            {
                var (tplNum, cleanSym) = SplitTemplateAndSymbol(inv);
                bool hasLongNum = long.TryParse(inv.InvoiceNumber, out var sn);
                string soHdStr = hasLongNum ? sn.ToString() : inv.InvoiceNumber;
                string sellerMst = !string.IsNullOrEmpty(inv.SellerTaxCode) ? inv.SellerTaxCode : compTaxCode;
                string fileName = $"{inv.IssueDate:yyyy-MM-dd}_{soHdStr}_{sellerMst}";
                string verifyRes = ResolveVerificationResult(inv);

                ws.Cell(r, 1).Value = stt++;
                ws.Cell(r, 2).Value = tplNum;
                ws.Cell(r, 3).Value = cleanSym;
                if (hasLongNum) ws.Cell(r, 4).Value = sn; else ws.Cell(r, 4).Value = soHdStr;
                ws.Cell(r, 5).Value = inv.IssueDate.ToString("dd/MM/yyyy");
                ws.Cell(r, 6).Value = sellerMst;
                ws.Cell(r, 7).Value = !string.IsNullOrEmpty(inv.SellerName) ? inv.SellerName : compName;
                ws.Cell(r, 8).Value = inv.BuyerTaxCode ?? "";
                ws.Cell(r, 9).Value = inv.BuyerName ?? "";
                ws.Cell(r, 10).Value = inv.BuyerAddress ?? "";
                ws.Cell(r, 11).Value = inv.AmountBeforeTax;
                ws.Cell(r, 12).Value = inv.TaxAmount;
                ws.Cell(r, 13).Value = inv.DiscountAmount;
                if (inv.FeeAmount > 0) ws.Cell(r, 14).Value = inv.FeeAmount; else ws.Cell(r, 14).Value = "";
                ws.Cell(r, 15).Value = inv.TotalAmount;
                ws.Cell(r, 16).Value = !string.IsNullOrEmpty(inv.Currency) ? inv.Currency : "VND";
                ws.Cell(r, 17).Value = inv.ExchangeRate > 0 ? inv.ExchangeRate : 1m;
                ws.Cell(r, 18).Value = string.IsNullOrEmpty(inv.Status) ? "Hóa đơn mới" : inv.Status;
                ws.Cell(r, 19).Value = "Đã cấp mã hóa đơn";
                ws.Cell(r, 20).Value = inv.LookupUrl ?? "";
                ws.Cell(r, 21).Value = !string.IsNullOrEmpty(inv.LookupCode) ? inv.LookupCode : (inv.TaxAuthorityCode ?? "");
                ws.Cell(r, 22).Value = verifyRes;
                ws.Cell(r, 23).Value = fileName;

                ws.Cell(r, 1).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(r, 2).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(r, 3).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(r, 4).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(r, 5).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(r, 6).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(r, 8).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(r, 16).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(r, 17).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(r, 18).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                ws.Cell(r, 11).Style.NumberFormat.Format = "#,##0";
                ws.Cell(r, 12).Style.NumberFormat.Format = "#,##0";
                ws.Cell(r, 13).Style.NumberFormat.Format = "#,##0";
                ws.Cell(r, 15).Style.NumberFormat.Format = "#,##0";

                for (int c = 1; c <= headers.Length; c++)
                {
                    ws.Cell(r, c).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                    ws.Cell(r, c).Style.Border.OutsideBorderColor = XLColor.FromHtml("#D1D5DB");
                }
                r++;
            }

            // Preset column widths for sub-second generation
            int[] dsrColWidths = { 6, 10, 14, 12, 12, 16, 35, 16, 32, 36, 16, 16, 16, 16, 18, 8, 10, 16, 20, 20, 30, 36, 28 };
            for (int i = 0; i < dsrColWidths.Length; i++)
            {
                ws.Column(i + 1).Width = dsrColWidths[i];
            }
        }

        private void BuildBangKeSheet(
            IXLWorksheet ws,
            List<Invoice> muaVaoInvoices,
            List<Invoice> banRaInvoices,
            TaxAccount? taxAccount,
            DateTime fromDate,
            DateTime toDate)
        {
            ws.ShowGridLines = true;

            var allInvoices = muaVaoInvoices.Concat(banRaInvoices).ToList();
            var (compName, compTaxCode, compAddress) = ResolveCompanyInfo(taxAccount, allInvoices, false);

            ws.Cell("A1").Value = $"ĐƠN VỊ: {compName.ToUpper()}";
            ws.Cell("A1").Style.Font.Bold = true;
            ws.Cell("A1").Style.Font.FontSize = 10;
            ws.Range("A1:G1").Merge();

            ws.Cell("A2").Value = $"MÃ SỐ THUẾ: {compTaxCode}  -  ĐỊA CHỈ: {compAddress}";
            ws.Cell("A2").Style.Font.Italic = true;
            ws.Cell("A2").Style.Font.FontSize = 9;
            ws.Range("A2:G2").Merge();

            int r = 25;
            ws.Cell(r, 2).Value = "I. Hàng hóa, dịch vụ mua vào trong kỳ được áp dụng mức thuế suất thuế giá trị gia tăng 8% (áp dụng cho người nộp thuế kê khai theo phương pháp khấu trừ thuế)";
            ws.Cell(r, 2).Style.Font.Bold = true;
            ws.Cell(r, 2).Style.Font.FontSize = 11;
            r++;

            int hdrStartI = r;
            ws.Range(hdrStartI, 2, hdrStartI + 2, 2).Merge().Value = "STT";
            ws.Range(hdrStartI, 3, hdrStartI + 2, 3).Merge().Value = "Tên hàng hóa, dịch vụ";
            ws.Range(hdrStartI, 4, hdrStartI + 2, 4).Merge().Value = "Giá trị hàng hóa, dịch vụ mua vào chưa có thuế GTGT được khấu trừ trong kỳ";
            ws.Range(hdrStartI, 5, hdrStartI + 2, 5).Merge().Value = "Thuế GTGT của hàng hóa, dịch vụ mua vào được khấu trừ trong kỳ";

            ws.Cell(hdrStartI, 8).Value = "Ghi chú:";
            ws.Cell(hdrStartI + 1, 8).Value = "Bảng kê chi tiết mua vào chưa bao gồm hàng nhập khẩu chịu thuế 8% => Kế toán tự thêm vào";
            ws.Cell(hdrStartI + 2, 8).Value = "Thuế Vat đầu vào trên bảng kê = tiền trước thuế *8% được làm tròn theo cách htkk. Nên có thể bị lệch do làm tròn nếu so với vat trên sheet chi tiết mua vào";
            for (int nr = hdrStartI; nr <= hdrStartI + 2; nr++)
            {
                ws.Cell(nr, 8).Style.Fill.BackgroundColor = XLColor.FromHtml("#FFFF00");
                ws.Cell(nr, 8).Style.Font.FontSize = 9;
            }

            var headerFill = XLColor.FromHtml("#D9E1F2");
            for (int c = 2; c <= 5; c++)
            {
                var rng = ws.Range(hdrStartI, c, hdrStartI + 2, c);
                rng.Style.Font.Bold = true;
                rng.Style.Font.FontSize = 9;
                rng.Style.Fill.BackgroundColor = headerFill;
                rng.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                rng.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
                rng.Style.Alignment.SetWrapText(true);
                rng.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            }

            r = hdrStartI + 3;
            ws.Cell(r, 1).Value = "";
            ws.Cell(r, 2).Value = "(1)";
            ws.Cell(r, 3).Value = "(2)";
            ws.Cell(r, 4).Value = "(3)";
            ws.Cell(r, 5).Value = "(4)";
            ws.Cell(r, 6).Value = "Số hóa  đơn";
            ws.Cell(r, 7).Value = "Tên file hóa đơn (XML/HTML/PDF)";
            ws.Cell(r, 8).Value = "Ghi chú";

            for (int c = 2; c <= 8; c++)
            {
                ws.Cell(r, c).Style.Font.Bold = true;
                ws.Cell(r, c).Style.Font.FontSize = 9;
                ws.Cell(r, c).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(r, c).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                if (c <= 5) ws.Cell(r, c).Style.Fill.BackgroundColor = headerFill;
            }
            r++;

            int sttI = 1;
            foreach (var inv in muaVaoInvoices)
            {
                if (inv.Status.Contains("bị thay thế", StringComparison.OrdinalIgnoreCase) ||
                    inv.Status.Contains("hủy", StringComparison.OrdinalIgnoreCase))
                    continue;

                var items8 = inv.Details.Where(d => Math.Round(d.TaxRate) == 8 || d.TaxRate == 0.08m).OrderBy(d => d.LineNumber).ToList();
                if (!items8.Any() && inv.AmountBeforeTax > 0 && Math.Round(inv.TaxAmount / inv.AmountBeforeTax * 100) == 8)
                {
                    items8.Add(new InvoiceDetail
                    {
                        ItemName = $"Hàng hóa/dịch vụ theo HĐ số {inv.InvoiceNumber}",
                        AmountBeforeTax = inv.AmountBeforeTax,
                        TaxRate = 8,
                        TaxAmount = inv.TaxAmount,
                        TotalAmount = inv.TotalAmount
                    });
                }

                bool hasLongSoHd = long.TryParse(inv.InvoiceNumber, out var sn);
                string soHdStr = hasLongSoHd ? sn.ToString() : inv.InvoiceNumber;
                string fileName = $"{inv.IssueDate:yyyy-MM-dd}_{soHdStr}_{inv.SellerTaxCode}";

                foreach (var item in items8)
                {
                    string itemNote = !string.IsNullOrEmpty(inv.ReplacedOrAdjustedNote)
                        ? inv.ReplacedOrAdjustedNote
                        : (item.AmountBeforeTax < 0 ? "Kế toán tự bù trừ vào mặt hàng tương ứng của hóa đơn gốc" : "");

                    ws.Cell(r, 1).Value = "";
                    ws.Cell(r, 2).Value = sttI++;
                    ws.Cell(r, 3).Value = item.ItemName;
                    ws.Cell(r, 4).Value = item.AmountBeforeTax;
                    ws.Cell(r, 5).Value = item.TaxAmount;
                    if (hasLongSoHd) ws.Cell(r, 6).Value = sn; else ws.Cell(r, 6).Value = soHdStr;
                    ws.Cell(r, 7).Value = fileName;
                    ws.Cell(r, 8).Value = itemNote;
                    ws.Cell(r, 9).Value = "";

                    ws.Cell(r, 2).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    ws.Cell(r, 6).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    ws.Cell(r, 4).Style.NumberFormat.Format = "#,##0";
                    ws.Cell(r, 5).Style.NumberFormat.Format = "#,##0";

                    for (int c = 2; c <= 8; c++)
                    {
                        ws.Cell(r, c).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                        ws.Cell(r, c).Style.Border.OutsideBorderColor = XLColor.FromHtml("#D1D5DB");
                    }
                    r++;
                }
            }

            ws.Cell(r, 2).Value = "II. Hàng hóa, dịch vụ bán ra trong kỳ";
            ws.Cell(r, 2).Style.Font.Bold = true;
            ws.Cell(r, 2).Style.Font.FontSize = 11;
            r++;

            int hdrStartII = r;
            ws.Range(hdrStartII, 2, hdrStartII + 2, 2).Merge().Value = "STT";
            ws.Range(hdrStartII, 3, hdrStartII + 2, 3).Merge().Value = "Tên hàng hóa, dịch vụ";
            ws.Range(hdrStartII, 4, hdrStartII + 2, 4).Merge().Value = "Giá trị hàng hóa, dịch vụ chưa có thuế GTGT";
            ws.Range(hdrStartII, 5, hdrStartII + 2, 5).Merge().Value = "Thuế suất thuế GTGT theo quy định";
            ws.Range(hdrStartII, 6, hdrStartII + 2, 6).Merge().Value = "Thuế suất  thuế GTGT sau giảm";
            ws.Range(hdrStartII, 7, hdrStartII + 2, 7).Merge().Value = "Thuế GTGT của hàng hóa, dịch vụ bán ra được giảm";

            for (int c = 2; c <= 7; c++)
            {
                var rng = ws.Range(hdrStartII, c, hdrStartII + 2, c);
                rng.Style.Font.Bold = true;
                rng.Style.Font.FontSize = 9;
                rng.Style.Fill.BackgroundColor = headerFill;
                rng.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                rng.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
                rng.Style.Alignment.SetWrapText(true);
                rng.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            }

            r = hdrStartII + 3;
            ws.Cell(r, 1).Value = "";
            ws.Cell(r, 2).Value = "(1)";
            ws.Cell(r, 3).Value = "(2)";
            ws.Cell(r, 4).Value = "(3)";
            ws.Cell(r, 5).Value = "(4)";
            ws.Cell(r, 6).Value = "(5)=(4)x80%";
            ws.Cell(r, 7).Value = "(6)=(3)x[(4)-(5)]";
            ws.Cell(r, 8).Value = "Số hóa  đơn";
            ws.Cell(r, 9).Value = "Tên file hóa đơn (XML/HTML/PDF)";
            ws.Cell(r, 10).Value = "Ghi chú";

            for (int c = 2; c <= 10; c++)
            {
                ws.Cell(r, c).Style.Font.Bold = true;
                ws.Cell(r, c).Style.Font.FontSize = 9;
                ws.Cell(r, c).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(r, c).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                if (c <= 7) ws.Cell(r, c).Style.Fill.BackgroundColor = headerFill;
            }
            r++;

            int sttII = 1;
            (_, compTaxCode, _) = ResolveCompanyInfo(taxAccount, banRaInvoices, true);

            foreach (var inv in banRaInvoices)
            {
                if (inv.Status.Contains("bị thay thế", StringComparison.OrdinalIgnoreCase) ||
                    inv.Status.Contains("hủy", StringComparison.OrdinalIgnoreCase))
                    continue;

                var items8 = inv.Details
                    .Where(d => (Math.Round(d.TaxRate) == 8 || d.TaxRate == 0.08m) && d.AmountBeforeTax != 0)
                    .OrderBy(d => d.LineNumber)
                    .ToList();

                if (!items8.Any() && inv.AmountBeforeTax > 0 && Math.Round(inv.TaxAmount / inv.AmountBeforeTax * 100) == 8)
                {
                    items8.Add(new InvoiceDetail
                    {
                        ItemName = $"Hàng hóa/dịch vụ theo HĐ số {inv.InvoiceNumber}",
                        AmountBeforeTax = inv.AmountBeforeTax,
                        TaxRate = 8,
                        TaxAmount = inv.TaxAmount,
                        TotalAmount = inv.TotalAmount
                    });
                }

                bool hasLongSoHd = long.TryParse(inv.InvoiceNumber, out var sn);
                string soHdStr = hasLongSoHd ? sn.ToString() : inv.InvoiceNumber;
                string sellerMst = !string.IsNullOrEmpty(inv.SellerTaxCode) ? inv.SellerTaxCode : compTaxCode;
                string fileName = $"{inv.IssueDate:yyyy-MM-dd}_{soHdStr}_{sellerMst}";
                string noteBr = !string.IsNullOrEmpty(inv.ReplacedOrAdjustedNote) ? inv.ReplacedOrAdjustedNote : "";

                foreach (var item in items8)
                {
                    ws.Cell(r, 1).Value = "";
                    ws.Cell(r, 2).Value = sttII++;
                    ws.Cell(r, 3).Value = item.ItemName;
                    ws.Cell(r, 4).Value = item.AmountBeforeTax;
                    ws.Cell(r, 5).Value = "";
                    ws.Cell(r, 6).Value = "";
                    ws.Cell(r, 7).Value = "";
                    if (hasLongSoHd) ws.Cell(r, 8).Value = sn; else ws.Cell(r, 8).Value = soHdStr;
                    ws.Cell(r, 9).Value = fileName;
                    ws.Cell(r, 10).Value = noteBr;
                    ws.Cell(r, 11).Value = "";

                    ws.Cell(r, 2).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    ws.Cell(r, 8).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    ws.Cell(r, 4).Style.NumberFormat.Format = "#,##0";

                    for (int c = 2; c <= 10; c++)
                    {
                        ws.Cell(r, c).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                        ws.Cell(r, c).Style.Border.OutsideBorderColor = XLColor.FromHtml("#D1D5DB");
                    }
                    r++;
                }
            }

            ws.Column(1).Width = 3;
            ws.Column(2).Width = 7;
            ws.Column(3).Width = 48;
            ws.Column(4).Width = 22;
            ws.Column(5).Width = 18;
            ws.Column(6).Width = 16;
            ws.Column(7).Width = 24;
            ws.Column(8).Width = 26;
            ws.Column(9).Width = 28;
            ws.Column(10).Width = 28;
        }

        private void BuildBangKeGtgtSheet(
            IXLWorksheet ws,
            List<Invoice> invoices,
            TaxAccount? taxAccount,
            string sheetTitle,
            bool isBanRaOverall,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            DateTime fDate = fromDate ?? (invoices.Count > 0 ? invoices.Min(i => i.IssueDate) : DateTime.Today.AddMonths(-1));
            DateTime tDate = toDate ?? (invoices.Count > 0 ? invoices.Max(i => i.IssueDate) : DateTime.Today);
            ws.ShowGridLines = true;

            var (compName, compTaxCode, compAddress) = ResolveCompanyInfo(taxAccount, invoices, isBanRaOverall);

            ws.Cell("A1").Value = $"ĐƠN VỊ: {compName.ToUpper()}";
            ws.Cell("A1").Style.Font.Bold = true;
            ws.Cell("A1").Style.Font.FontSize = 10;
            ws.Range("A1:G1").Merge();

            ws.Cell("A2").Value = $"MÃ SỐ THUẾ: {compTaxCode}  -  ĐỊA CHỈ: {compAddress}";
            ws.Cell("A2").Style.Font.Italic = true;
            ws.Cell("A2").Style.Font.FontSize = 9;
            ws.Range("A2:G2").Merge();

            ws.Cell("A4").Value = sheetTitle.ToUpper();
            ws.Cell("A4").Style.Font.Bold = true;
            ws.Cell("A4").Style.Font.FontSize = 14;
            ws.Cell("A4").Style.Font.FontColor = XLColor.FromHtml("#059669");
            ws.Range("A4:M4").Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            // Bố cục 14 cột chuẩn theo đúng file mẫu
            int startRow = 7;
            string[] bkHeaders = new[]
            {
                "STT", "Mẫu số HD", "Ký hiệu HĐ", "Số HĐ", "Ngày lập",
                "Tên đơn vị đối tác", "Mã số thuế", "Tên hàng hóa, dịch vụ",
                "Doanh số chưa thuế", "Thuế suất", "Thuế GTGT", "Tổng cộng",
                "Trạng thái hóa đơn", "Kết quả kiểm tra hóa đơn"
            };

            var greenBg = XLColor.FromHtml("#059669");
            for (int col = 0; col < bkHeaders.Length; col++)
            {
                var cell = ws.Cell(startRow, col + 1);
                cell.Value = bkHeaders[col];
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontSize = 11;
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Fill.BackgroundColor = greenBg;
                cell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                cell.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
                cell.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            }
            ws.Row(startRow).Height = 28;

            int rowBk = startRow + 1;
            int sttBk = 1;

            var orderedInvoices = invoices
                .OrderBy(i => i.IssueDate)
                .ThenBy(i => long.TryParse(i.InvoiceNumber, out var n) ? n : 0)
                .ThenBy(i => i.InvoiceNumber)
                .ToList();

            foreach (var inv in orderedInvoices)
            {
                var (tplNum, symHd) = SplitTemplateAndSymbol(inv);
                string partnerName = isBanRaOverall ? (inv.BuyerName ?? "") : (inv.SellerName ?? "");
                string partnerTaxCode = isBanRaOverall ? (inv.BuyerTaxCode ?? "") : (inv.SellerTaxCode ?? "");
                bool hasLongSoHd = long.TryParse(inv.InvoiceNumber, out var sn);
                string soHdStr = hasLongSoHd ? sn.ToString() : inv.InvoiceNumber;
                string statusText = string.IsNullOrEmpty(inv.Status) ? "Hóa đơn mới" : inv.Status;
                string verifyText = "Đã cấp mã hóa đơn";
                if (!isBanRaOverall && !string.IsNullOrEmpty(symHd) && symHd.StartsWith("K", StringComparison.OrdinalIgnoreCase) && string.IsNullOrEmpty(inv.TaxAuthorityCode))
                {
                    verifyText = "Tổng cục thuế đã nhận không mã";
                }

                var validDetails = inv.Details
                    .Where(d => d.AmountBeforeTax != 0 || d.TaxAmount != 0 || d.TotalAmount != 0)
                    .OrderBy(d => d.LineNumber)
                    .ToList();

                if (!validDetails.Any())
                {
                    decimal defaultRate = inv.AmountBeforeTax > 0 ? Math.Round((inv.TaxAmount / inv.AmountBeforeTax) * 100, 0) : 0;
                    string fallbackItemName = inv.Details.FirstOrDefault()?.ItemName ?? $"Hàng hóa, dịch vụ theo HĐ {symHd}-{soHdStr}";
                    validDetails.Add(new InvoiceDetail
                    {
                        LineNumber = 1,
                        ItemName = fallbackItemName,
                        AmountBeforeTax = inv.AmountBeforeTax,
                        TaxRate = defaultRate,
                        TaxAmount = inv.TaxAmount,
                        TotalAmount = inv.TotalAmount > 0 ? inv.TotalAmount : (inv.AmountBeforeTax + inv.TaxAmount)
                    });
                }

                // 1 hóa đơn lấy tổng theo thuế suất, diễn giải dòng đầu tiên của loại thuế suất đó
                var groups = validDetails
                    .GroupBy(d => d.TaxRate > 0 && d.TaxRate < 1 ? Math.Round(d.TaxRate * 100, 0) : Math.Round(d.TaxRate, 0))
                    .OrderBy(g => g.Key)
                    .ToList();

                foreach (var grp in groups)
                {
                    var firstItem = grp.First();
                    string firstItemName = string.IsNullOrWhiteSpace(firstItem.ItemName) ? "0" : firstItem.ItemName;
                    decimal sumAmountBeforeTax = grp.Sum(d => d.AmountBeforeTax);
                    decimal sumTaxAmount = grp.Sum(d => d.TaxAmount);
                    decimal sumTotalAmount = grp.Sum(d => d.TotalAmount > 0 ? d.TotalAmount : (d.AmountBeforeTax + d.TaxAmount));

                    if (groups.Count == 1)
                    {
                        sumAmountBeforeTax = inv.AmountBeforeTax;
                        sumTaxAmount = inv.TaxAmount;
                        sumTotalAmount = inv.TotalAmount > 0 ? inv.TotalAmount : (inv.AmountBeforeTax + inv.TaxAmount);
                    }

                    ws.Cell(rowBk, 1).Value = sttBk++;
                    if (isBanRaOverall) ws.Cell(rowBk, 2).Value = tplNum; else ws.Cell(rowBk, 2).Value = "";
                    ws.Cell(rowBk, 3).Value = symHd;
                    if (hasLongSoHd) ws.Cell(rowBk, 4).Value = sn; else ws.Cell(rowBk, 4).Value = soHdStr;
                    ws.Cell(rowBk, 5).Value = inv.IssueDate.ToString("dd/MM/yyyy");
                    ws.Cell(rowBk, 6).Value = partnerName;
                    ws.Cell(rowBk, 7).Value = partnerTaxCode;
                    if (firstItemName == "0") ws.Cell(rowBk, 8).Value = 0; else ws.Cell(rowBk, 8).Value = firstItemName;
                    ws.Cell(rowBk, 9).Value = sumAmountBeforeTax;

                    if (isBanRaOverall)
                    {
                        if (grp.Key < 0) ws.Cell(rowBk, 10).Value = "KCT";
                        else ws.Cell(rowBk, 10).Value = grp.Key / 100m;
                    }
                    else
                    {
                        if (grp.Key < 0) ws.Cell(rowBk, 10).Value = "KCT";
                        else ws.Cell(rowBk, 10).Value = $"{grp.Key:0}%";
                    }

                    ws.Cell(rowBk, 11).Value = sumTaxAmount;
                    ws.Cell(rowBk, 12).Value = sumTotalAmount;
                    ws.Cell(rowBk, 13).Value = statusText;
                    ws.Cell(rowBk, 14).Value = verifyText;

                    ws.Cell(rowBk, 1).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    ws.Cell(rowBk, 2).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    ws.Cell(rowBk, 3).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    ws.Cell(rowBk, 4).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    ws.Cell(rowBk, 5).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    ws.Cell(rowBk, 7).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    ws.Cell(rowBk, 10).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                    ws.Cell(rowBk, 9).Style.NumberFormat.Format = "#,##0";
                    ws.Cell(rowBk, 11).Style.NumberFormat.Format = "#,##0";
                    ws.Cell(rowBk, 12).Style.NumberFormat.Format = "#,##0";

                    for (int c = 1; c <= 14; c++)
                    {
                        ws.Cell(rowBk, c).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                        ws.Cell(rowBk, c).Style.Border.OutsideBorderColor = XLColor.FromHtml("#E2E8F0");
                    }

                    rowBk++;
                }
            }

            int totalRowsCount = sttBk - 1;
            ws.Cell("A5").Value = $"Kỳ kê khai: Từ ngày {fDate:dd/MM/yyyy} đến ngày {tDate:dd/MM/yyyy}  |  Tổng số hóa đơn: {totalRowsCount:N0}";
            ws.Range("A5:M5").Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Font.SetItalic(true).Font.SetFontSize(9);

            int lastDataRow = rowBk - 1;
            ws.Cell(rowBk, 1).Value = "TỔNG CỘNG:";
            ws.Range(rowBk, 1, rowBk, 7).Merge().Style.Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
            ws.Cell(rowBk, 9).FormulaA1 = lastDataRow >= startRow + 1 ? $"SUM(I{startRow + 1}:I{lastDataRow})" : "0";
            ws.Cell(rowBk, 11).FormulaA1 = lastDataRow >= startRow + 1 ? $"SUM(K{startRow + 1}:K{lastDataRow})" : "0";

            ws.Cell(rowBk, 9).Style.Font.Bold = true;
            ws.Cell(rowBk, 11).Style.Font.Bold = true;

            ws.Cell(rowBk, 9).Style.NumberFormat.Format = "#,##0";
            ws.Cell(rowBk, 11).Style.NumberFormat.Format = "#,##0";

            ws.Range(rowBk, 1, rowBk, 14).Style.Fill.BackgroundColor = XLColor.FromHtml("#FEF3C7");
            ws.Range(rowBk, 1, rowBk, 14).Style.Border.SetTopBorder(XLBorderStyleValues.Thin);
            ws.Range(rowBk, 1, rowBk, 14).Style.Border.SetBottomBorder(XLBorderStyleValues.Double);
            ws.Row(rowBk).Height = 26;

            ws.Column(1).Width = 6;
            ws.Column(2).Width = 10;
            ws.Column(3).Width = 12;
            ws.Column(4).Width = 10;
            ws.Column(5).Width = 13;
            ws.Column(6).Width = 38;
            ws.Column(7).Width = 16;
            ws.Column(8).Width = 45;
            ws.Column(9).Width = 18;
            ws.Column(10).Width = 12;
            ws.Column(11).Width = 16;
            ws.Column(12).Width = 18;
            ws.Column(13).Width = 22;
            ws.Column(14).Width = 26;
        }

        private void BuildChiTietSheet(
            IXLWorksheet ws,
            List<Invoice> invoices,
            TaxAccount? taxAccount,
            string sheetTitle,
            bool isBanRa,
            DateTime fromDate,
            DateTime toDate)
        {
            ws.ShowGridLines = true;

            var (compName, compTaxCode, compAddress) = ResolveCompanyInfo(taxAccount, invoices, isBanRa);

            // 1. Header thông tin đơn vị & kỳ kê khai đồng bộ với mẫu sheet "bang ke ban ra" / "bang ke mua vao"
            ws.Cell("A1").Value = $"ĐƠN VỊ: {compName.ToUpper()}";
            ws.Cell("A1").Style.Font.Bold = true;
            ws.Cell("A1").Style.Font.FontSize = 10;
            ws.Range("A1:G1").Merge();

            ws.Cell("A2").Value = $"MÃ SỐ THUẾ: {compTaxCode}  -  ĐỊA CHỈ: {compAddress}";
            ws.Cell("A2").Style.Font.Italic = true;
            ws.Cell("A2").Style.Font.FontSize = 9;
            ws.Range("A2:G2").Merge();

            ws.Cell("A4").Value = sheetTitle.ToUpper();
            ws.Cell("A4").Style.Font.Bold = true;
            ws.Cell("A4").Style.Font.FontSize = 14;
            ws.Cell("A4").Style.Font.FontColor = XLColor.FromHtml("#059669");
            ws.Range("A4:M4").Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            ws.Cell("A5").Value = $"Kỳ kê khai: Từ ngày {fromDate:dd/MM/yyyy} đến ngày {toDate:dd/MM/yyyy}  |  Tổng số hóa đơn: {invoices.Count:N0}";
            ws.Range("A5:M5").Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Font.SetItalic(true).Font.SetFontSize(9);

            int startRow = 7;
            string[] headers = new[]
            {
                "Mẫu số HD", "Ký hiệu hóa đơn", "Số hóa đơn", "Ngày lập hóa đơn", "Ngày người bán ký số",
                "Tên người bán", "MST người bán", "Địa chỉ người bán",
                "Tên người mua", "MST người mua", "Địa chỉ người mua",
                "Mã VT", "Tên hàng hóa, dịch vụ", "Đơn vị tính", "Số lượng", "Đơn giá", "Chiết khấu", "Thuế suất",
                "Tiền chưa thuế nguyên tệ", "Tiền thuế nguyên tệ", "Tiền sau thuế nguyên tệ",
                "Tiền chưa thuế (VND)", "Tiền thuế (VND)", "Tiền sau thuế (VND)",
                "Số tiền chiết khấu", "Tổng tiền chiết khấu thương mại", "Tổng tiền phí",
                "Tổng tiền thanh toán", "Tổng tiền thanh toán (VND)",
                "Tên file hóa đơn (XML/HTML/PDF)",
                "Ghi chú: Hóa đơn thay thế, điều chỉnh, bị thay thế, bị điều chỉnh",
                "Ghi Chú: Các trường hợp đặc biệt kế toán xem xét kỹ hơn",
                "Ghi chú 1", "Hình thức thanh toán", "Tính chất", "Trạng thái hóa đơn",
                "Kết quả kiểm tra hóa đơn", "Biển số xe", "tra cứu hóa đơn gốc", "Mã tra cứu hóa đơn gốc",
                "Đơn vị tiền tệ", "Tỷ giá", "MCCQT", "Ngày CQT ký số"
            };

            var headerBlueBg = XLColor.FromHtml("#9BC2E6");
            for (int col = 0; col < headers.Length; col++)
            {
                var cell = ws.Cell(startRow, col + 1);
                cell.Value = headers[col];
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontSize = 11;
                cell.Style.Font.FontColor = XLColor.Black;
                cell.Style.Fill.BackgroundColor = headerBlueBg;
                cell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                cell.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
                cell.Style.Alignment.SetWrapText(true);
                cell.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            }
            ws.Row(startRow).Height = 30;

            int r = startRow + 1;

            foreach (var inv in invoices.OrderBy(i => i.IssueDate).ThenBy(i => i.InvoiceNumber))
            {
                var (tplNum, cleanSym) = SplitTemplateAndSymbol(inv);
                bool hasLongSoHd = long.TryParse(inv.InvoiceNumber, out var sn);
                string soHdStr = hasLongSoHd ? sn.ToString() : inv.InvoiceNumber;

                string sellerName = isBanRa ? (!string.IsNullOrEmpty(inv.SellerName) ? inv.SellerName : compName) : (inv.SellerName ?? "");
                string sellerMst = isBanRa ? (!string.IsNullOrEmpty(inv.SellerTaxCode) ? inv.SellerTaxCode : compTaxCode) : (inv.SellerTaxCode ?? "");
                string sellerAddress = isBanRa ? (!string.IsNullOrEmpty(inv.SellerAddress) ? inv.SellerAddress : compAddress) : (inv.SellerAddress ?? "");

                string buyerName = !isBanRa ? (!string.IsNullOrEmpty(inv.BuyerName) ? inv.BuyerName : compName) : (inv.BuyerName ?? "");
                string buyerMst = !isBanRa ? (!string.IsNullOrEmpty(inv.BuyerTaxCode) ? inv.BuyerTaxCode : compTaxCode) : (inv.BuyerTaxCode ?? "");
                string buyerAddress = !isBanRa ? (!string.IsNullOrEmpty(inv.BuyerAddress) ? inv.BuyerAddress : compAddress) : (inv.BuyerAddress ?? "");

                string fileName = $"{inv.IssueDate:yyyy-MM-dd}_{soHdStr}_{sellerMst}";
                string issueDateStr = inv.IssueDate.ToString("dd/MM/yyyy");
                string signedDateStr = (inv.SignedDate ?? inv.IssueDate).ToString("dd/MM/yyyy");
                string statusText = string.IsNullOrEmpty(inv.Status) ? "Hóa đơn mới" : inv.Status;
                string verifyRes = ResolveVerificationResult(inv);
                string currency = !string.IsNullOrEmpty(inv.Currency) ? inv.Currency : "VND";
                decimal exRate = inv.ExchangeRate > 0 ? inv.ExchangeRate : 1m;

                bool isReplaced = statusText.Contains("bị thay thế", StringComparison.OrdinalIgnoreCase) || statusText.Contains("hủy", StringComparison.OrdinalIgnoreCase);
                bool isReplacing = !isReplaced && statusText.Contains("thay thế", StringComparison.OrdinalIgnoreCase);

                string specialNote = isReplaced ? "Hóa đơn này không được kê khai" : "";
                if (string.IsNullOrEmpty(specialNote) && !isBanRa && string.IsNullOrWhiteSpace(inv.BuyerAddress))
                {
                    specialNote = "Thiếu địa chỉ người mua";
                }

                var details = inv.Details.OrderBy(d => d.LineNumber).ToList();
                if (!details.Any())
                {
                    decimal defaultRate = inv.AmountBeforeTax > 0 ? Math.Round((inv.TaxAmount / inv.AmountBeforeTax) * 100, 0) : 8;
                    details.Add(new InvoiceDetail
                    {
                        LineNumber = 1,
                        ItemCode = "0",
                        ItemName = $"Hàng hóa/dịch vụ theo HĐ số {soHdStr}",
                        Unit = "",
                        Quantity = 1,
                        UnitPrice = inv.AmountBeforeTax,
                        AmountBeforeTax = inv.AmountBeforeTax,
                        TaxRate = defaultRate,
                        TaxAmount = inv.TaxAmount,
                        TotalAmount = inv.TotalAmount > 0 ? inv.TotalAmount : (inv.AmountBeforeTax + inv.TaxAmount)
                    });
                }

                for (int idx = 0; idx < details.Count; idx++)
                {
                    var item = details[idx];
                    bool isFirstLine = idx == 0;
                    bool isFreeNoteLine = item.AmountBeforeTax == 0 && item.TaxAmount == 0 && item.TotalAmount == 0 && item.UnitPrice == 0;

                    decimal amtBeforeForeign = item.AmountBeforeTaxForeign != 0 ? item.AmountBeforeTaxForeign : item.AmountBeforeTax;
                    decimal taxForeign = item.TaxAmountForeign != 0 ? item.TaxAmountForeign : item.TaxAmount;
                    decimal totalForeign = item.TotalAmountForeign != 0 ? item.TotalAmountForeign : (item.TotalAmount != 0 ? item.TotalAmount : amtBeforeForeign + taxForeign);

                    decimal amtBeforeVnd = item.AmountBeforeTaxVnd != 0 ? item.AmountBeforeTaxVnd : Math.Round(amtBeforeForeign * exRate, 0);
                    decimal taxVnd = item.TaxAmountVnd != 0 ? item.TaxAmountVnd : Math.Round(taxForeign * exRate, 0);
                    decimal totalVnd = item.TotalAmountVnd != 0 ? item.TotalAmountVnd : (amtBeforeVnd + taxVnd);

                    decimal normalizedRate = item.TaxRate > 0 && item.TaxRate < 1 ? item.TaxRate : (item.TaxRate >= 1 ? item.TaxRate / 100m : item.TaxRate);

                    ws.Cell(r, 1).Value = tplNum;
                    ws.Cell(r, 2).Value = cleanSym;
                    if (hasLongSoHd) ws.Cell(r, 3).Value = sn; else ws.Cell(r, 3).Value = soHdStr;
                    ws.Cell(r, 4).Value = issueDateStr;
                    ws.Cell(r, 5).Value = signedDateStr;
                    ws.Cell(r, 6).Value = sellerName;
                    ws.Cell(r, 7).Value = sellerMst;
                    ws.Cell(r, 8).Value = sellerAddress;
                    ws.Cell(r, 9).Value = buyerName;
                    ws.Cell(r, 10).Value = buyerMst;
                    ws.Cell(r, 11).Value = buyerAddress;

                    if (string.IsNullOrEmpty(item.ItemCode) || item.ItemCode == "0")
                        ws.Cell(r, 12).Value = 0;
                    else
                        ws.Cell(r, 12).Value = item.ItemCode;

                    ws.Cell(r, 13).Value = item.ItemName ?? "";
                    ws.Cell(r, 14).Value = item.Unit ?? "";

                    if (!isFreeNoteLine && item.Quantity != 0) ws.Cell(r, 15).Value = item.Quantity; else ws.Cell(r, 15).Value = "";
                    if (!isFreeNoteLine && item.UnitPrice != 0) ws.Cell(r, 16).Value = item.UnitPrice; else ws.Cell(r, 16).Value = "";
                    if (!isFreeNoteLine) ws.Cell(r, 17).Value = item.DiscountRate; else ws.Cell(r, 17).Value = "";

                    if (item.TaxRate == -1) ws.Cell(r, 18).Value = "KCT";
                    else if (item.TaxRate == -2) ws.Cell(r, 18).Value = "KKKNT";
                    else ws.Cell(r, 18).Value = normalizedRate;

                    if (!isFreeNoteLine) ws.Cell(r, 19).Value = amtBeforeForeign; else ws.Cell(r, 19).Value = "";
                    ws.Cell(r, 20).Value = taxForeign;
                    ws.Cell(r, 21).Value = totalForeign;
                    ws.Cell(r, 22).Value = amtBeforeVnd;
                    ws.Cell(r, 23).Value = taxVnd;
                    ws.Cell(r, 24).Value = totalVnd;

                    if (item.DiscountAmount != 0) ws.Cell(r, 25).Value = item.DiscountAmount; else ws.Cell(r, 25).Value = "";

                    if (isFirstLine && !isFreeNoteLine)
                    {
                        ws.Cell(r, 26).Value = inv.DiscountAmount;
                        if (inv.FeeAmount > 0) ws.Cell(r, 27).Value = inv.FeeAmount; else ws.Cell(r, 27).Value = "";
                        ws.Cell(r, 28).Value = inv.TotalAmount;
                        ws.Cell(r, 29).Value = inv.TotalAmountVnd > 0 ? inv.TotalAmountVnd : Math.Round(inv.TotalAmount * exRate, 0);
                    }
                    else
                    {
                        ws.Cell(r, 26).Value = "";
                        ws.Cell(r, 27).Value = "";
                        ws.Cell(r, 28).Value = "";
                        ws.Cell(r, 29).Value = "";
                    }

                    ws.Cell(r, 30).Value = fileName;
                    ws.Cell(r, 31).Value = inv.ReplacedOrAdjustedNote ?? "";
                    ws.Cell(r, 32).Value = specialNote;
                    ws.Cell(r, 33).Value = item.Notes ?? (inv.Notes ?? "");
                    ws.Cell(r, 34).Value = !string.IsNullOrEmpty(inv.PaymentMethod) ? inv.PaymentMethod : "TM/CK";
                    ws.Cell(r, 35).Value = isFreeNoteLine ? "Hàng hoá/dịch vụ không tính tiền" : (!string.IsNullOrEmpty(inv.InvoiceProperty) ? inv.InvoiceProperty : "Hàng hoá/dịch vụ");
                    ws.Cell(r, 36).Value = statusText;
                    ws.Cell(r, 37).Value = verifyRes;
                    ws.Cell(r, 38).Value = inv.VehicleNumber ?? "";
                    ws.Cell(r, 39).Value = inv.LookupUrl ?? "";
                    ws.Cell(r, 40).Value = !string.IsNullOrEmpty(inv.LookupCode) ? inv.LookupCode : "";
                    ws.Cell(r, 41).Value = currency;
                    ws.Cell(r, 42).Value = exRate;
                    ws.Cell(r, 43).Value = inv.TaxAuthorityCode ?? "";
                    ws.Cell(r, 44).Value = !string.IsNullOrEmpty(inv.TaxAuthorityCode) ? signedDateStr : "";

                    ws.Cell(r, 16).Style.NumberFormat.Format = "#,##0.##";
                    ws.Cell(r, 19).Style.NumberFormat.Format = "#,##0";
                    ws.Cell(r, 20).Style.NumberFormat.Format = "#,##0";
                    ws.Cell(r, 21).Style.NumberFormat.Format = "#,##0";
                    ws.Cell(r, 22).Style.NumberFormat.Format = "#,##0";
                    ws.Cell(r, 23).Style.NumberFormat.Format = "#,##0";
                    ws.Cell(r, 24).Style.NumberFormat.Format = "#,##0";
                    ws.Cell(r, 28).Style.NumberFormat.Format = "#,##0";
                    ws.Cell(r, 29).Style.NumberFormat.Format = "#,##0";

                    for (int c = 1; c <= headers.Length; c++)
                    {
                        ws.Cell(r, c).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                        ws.Cell(r, c).Style.Border.OutsideBorderColor = XLColor.FromHtml("#D1D5DB");
                        if (isReplaced)
                        {
                            ws.Cell(r, c).Style.Fill.BackgroundColor = XLColor.FromHtml("#FFFF00");
                        }
                        else if (isReplacing)
                        {
                            ws.Cell(r, c).Style.Fill.BackgroundColor = XLColor.FromHtml("#C5E0B4");
                        }
                    }

                    r++;
                }
            }

            // Preset column widths for sub-second generation
            int[] ctColWidths = {
                8, 12, 10, 12, 14, 30, 16, 34, 30, 16,
                34, 14, 38, 12, 10, 14, 14, 14, 16, 16,
                16, 16, 16, 16, 16, 16, 16, 18, 18, 28,
                20, 20, 20, 12, 24, 16, 24, 16, 20, 24,
                8, 10, 36, 16
            };
            for (int i = 0; i < ctColWidths.Length; i++)
            {
                ws.Column(i + 1).Width = ctColWidths[i];
            }
        }

        private static string GenerateSmartSlug(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "HANGHOA";
            var normalized = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var c in normalized)
            {
                var cat = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c);
                if (cat != System.Globalization.CharUnicodeInfo.GetUnicodeCategory('a') &&
                    char.IsLetterOrDigit(c))
                {
                    sb.Append(c);
                }
                else if (char.IsLetterOrDigit(c))
                {
                    sb.Append(c);
                }
            }
            string result = sb.ToString().ToUpper();
            return result.Length > 12 ? result.Substring(0, 12) : (result.Length == 0 ? "HANGHOA" : result);
        }

        public async Task<byte[]> ExportInvoicesZipAsync(List<Invoice> invoices)
        {
            using var zipStream = new MemoryStream();
            using (var archive = new ZipArchive(zipStream, ZipArchiveMode.Create, true))
            {
                var entryNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var inv in invoices)
                {
                    // 1. Gói file HTML thể hiện chuẩn
                    var htmlContent = GenerateInvoiceHtml(inv);
                    var htmlEntryName = $"HD_{inv.InvoiceSymbol}_{inv.InvoiceNumber}.html";
                    if (entryNames.Contains(htmlEntryName))
                    {
                        htmlEntryName = $"HD_{inv.InvoiceSymbol}_{inv.InvoiceNumber}_{inv.Id}.html";
                    }
                    entryNames.Add(htmlEntryName);

                    var htmlEntry = archive.CreateEntry(htmlEntryName);
                    using (var entryStream = htmlEntry.Open())
                    using (var writer = new StreamWriter(entryStream, Encoding.UTF8))
                    {
                        await writer.WriteAsync(htmlContent);
                    }

                    // 2. Gói file XML gốc (hoặc sinh XML chuẩn NĐ123 nếu chưa có file vật lý)
                    var xmlEntryName = $"XML_Goc_{inv.InvoiceSymbol}_{inv.InvoiceNumber}.xml";
                    if (entryNames.Contains(xmlEntryName))
                    {
                        xmlEntryName = $"XML_Goc_{inv.InvoiceSymbol}_{inv.InvoiceNumber}_{inv.Id}.xml";
                    }
                    entryNames.Add(xmlEntryName);

                    var xmlEntry = archive.CreateEntry(xmlEntryName);
                    if (!string.IsNullOrEmpty(inv.RawXmlPath) && File.Exists(inv.RawXmlPath))
                    {
                        using var fs = File.OpenRead(inv.RawXmlPath);
                        using var entryStream = xmlEntry.Open();
                        await fs.CopyToAsync(entryStream);
                    }
                    else
                    {
                        var xmlContent = GenerateInvoiceXml(inv);
                        using var entryStream = xmlEntry.Open();
                        using var writer = new StreamWriter(entryStream, Encoding.UTF8);
                        await writer.WriteAsync(xmlContent);
                    }

                    // 3. Gói file PDF gốc nếu có
                    if (!string.IsNullOrEmpty(inv.RawPdfPath) && File.Exists(inv.RawPdfPath))
                    {
                        var pdfEntryName = $"PDF_Goc_{inv.InvoiceSymbol}_{inv.InvoiceNumber}.pdf";
                        if (entryNames.Contains(pdfEntryName))
                        {
                            pdfEntryName = $"PDF_Goc_{inv.InvoiceSymbol}_{inv.InvoiceNumber}_{inv.Id}.pdf";
                        }
                        entryNames.Add(pdfEntryName);

                        var pdfEntry = archive.CreateEntry(pdfEntryName);
                        using var fsPdf = File.OpenRead(inv.RawPdfPath);
                        using var entryStreamPdf = pdfEntry.Open();
                        await fsPdf.CopyToAsync(entryStreamPdf);
                    }
                }
            }

            return zipStream.ToArray();
        }

        public async Task<byte[]> ExportInvoicesPdfZipAsync(List<Invoice> invoices)
        {
            using var zipStream = new MemoryStream();
            using (var archive = new ZipArchive(zipStream, ZipArchiveMode.Create, true))
            {
                var entryNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var inv in invoices)
                {
                    try
                    {
                        byte[] pdfBytes = await GenerateInvoicePdfAsync(inv);
                        var entryName = $"HD_{inv.InvoiceSymbol}_{inv.InvoiceNumber}_{inv.SellerTaxCode}.pdf";
                        if (entryNames.Contains(entryName))
                        {
                            entryName = $"HD_{inv.InvoiceSymbol}_{inv.InvoiceNumber}_{inv.SellerTaxCode}_{inv.Id}.pdf";
                        }
                        entryNames.Add(entryName);

                        var entry = archive.CreateEntry(entryName, CompressionLevel.Optimal);
                        using var entryStream = entry.Open();
                        await entryStream.WriteAsync(pdfBytes, 0, pdfBytes.Length);
                    }
                    catch
                    {
                        // Tiếp tục với các hóa đơn khác nếu có lỗi đơn lẻ
                    }
                }
            }

            return zipStream.ToArray();
        }

        public async Task<byte[]> GenerateInvoicePdfAsync(Invoice invoice)
        {
            // 1. Nếu đã có file PDF gốc tải lên hoặc tải từ cổng thuế và là file PDF hợp lệ
            if (!string.IsNullOrEmpty(invoice.RawPdfPath) && File.Exists(invoice.RawPdfPath))
            {
                try
                {
                    var existingBytes = await File.ReadAllBytesAsync(invoice.RawPdfPath);
                    if (existingBytes.Length > 4 && existingBytes[0] == 0x25 && existingBytes[1] == 0x50 && existingBytes[2] == 0x44 && existingBytes[3] == 0x46)
                    {
                        return existingBytes;
                    }
                }
                catch { }
            }

            // 2. Kiểm tra thư mục cache đã sinh PDF trước đó và đảm bảo là file PDF hợp lệ (bắt đầu bằng %PDF)
            var cacheDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "GeneratedPdfs");
            Directory.CreateDirectory(cacheDir);
            var cachedPdfPath = Path.Combine(cacheDir, $"HD_{invoice.Id}_{invoice.InvoiceSymbol}_{invoice.InvoiceNumber}.pdf");
            if (File.Exists(cachedPdfPath))
            {
                try
                {
                    var cachedBytes = await File.ReadAllBytesAsync(cachedPdfPath);
                    if (cachedBytes.Length > 4 && cachedBytes[0] == 0x25 && cachedBytes[1] == 0x50 && cachedBytes[2] == 0x44 && cachedBytes[3] == 0x46)
                    {
                        return cachedBytes;
                    }
                    else
                    {
                        // File cache cũ lỗi hoặc chỉ là text HTML cũ, xóa đi
                        File.Delete(cachedPdfPath);
                    }
                }
                catch { }
            }

            // 3. Ưu tiên sinh PDF chuẩn Nghị định 123 bằng Microsoft Edge Headless (100% biểu mẫu Cổng Thuế từ HTML chuẩn)
            // 3. Ưu tiên sinh PDF chuẩn Nghị định 123 bằng Headless Browser (Edge/Chrome/Chromium trên cả Windows và Linux Docker)
            string? browserPath = null;
            var envChrome = Environment.GetEnvironmentVariable("CHROME_PATH");
            if (!string.IsNullOrEmpty(envChrome) && File.Exists(envChrome))
            {
                browserPath = envChrome;
            }
            else if (File.Exists("/usr/bin/chromium"))
            {
                browserPath = "/usr/bin/chromium";
            }
            else if (File.Exists("/usr/bin/chromium-browser"))
            {
                browserPath = "/usr/bin/chromium-browser";
            }
            else if (File.Exists("/usr/bin/google-chrome"))
            {
                browserPath = "/usr/bin/google-chrome";
            }
            else if (File.Exists(@"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe"))
            {
                browserPath = @"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe";
            }
            else if (File.Exists(@"C:\Program Files\Microsoft\Edge\Application\msedge.exe"))
            {
                browserPath = @"C:\Program Files\Microsoft\Edge\Application\msedge.exe";
            }
            else if (File.Exists(@"C:\Program Files\Google\Chrome\Application\chrome.exe"))
            {
                browserPath = @"C:\Program Files\Google\Chrome\Application\chrome.exe";
            }
            else if (File.Exists(@"C:\Program Files (x86)\Google\Chrome\Application\chrome.exe"))
            {
                browserPath = @"C:\Program Files (x86)\Google\Chrome\Application\chrome.exe";
            }

            var tempDir = Path.Combine(Path.GetTempPath(), "InvoicePdfGen");
            Directory.CreateDirectory(tempDir);
            var tempGuid = Guid.NewGuid().ToString("N");
            var tempHtml = Path.Combine(tempDir, $"{tempGuid}.html");
            var tempPdf = Path.Combine(tempDir, $"{tempGuid}.pdf");

            try
            {
                if (!string.IsNullOrEmpty(browserPath))
                {
                    var html = GenerateInvoiceHtml(invoice);
                    await File.WriteAllTextAsync(tempHtml, html, Encoding.UTF8);

                    var psi = new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = browserPath,
                        Arguments = $"--headless=new --disable-gpu --no-sandbox --disable-dev-shm-usage --no-pdf-header-footer --print-to-pdf=\"{tempPdf}\" \"{tempHtml}\"",
                        CreateNoWindow = true,
                        UseShellExecute = false,
                        WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden
                    };

                    using var proc = System.Diagnostics.Process.Start(psi);
                    if (proc != null)
                    {
                        using var cts = new System.Threading.CancellationTokenSource(TimeSpan.FromSeconds(15));
                        await proc.WaitForExitAsync(cts.Token);

                        if (File.Exists(tempPdf) && new FileInfo(tempPdf).Length > 0)
                        {
                            var pdfBytes = await File.ReadAllBytesAsync(tempPdf);
                            try { File.Copy(tempPdf, cachedPdfPath, true); } catch { }
                            return pdfBytes;
                        }
                    }
                }
            }
            catch (Exception exBrowser)
            {
                System.Diagnostics.Debug.WriteLine($"Headless Browser PDF exception: {exBrowser.Message}");
            }
            finally
            {
                try { if (File.Exists(tempHtml)) File.Delete(tempHtml); } catch { }
                try { if (File.Exists(tempPdf)) File.Delete(tempPdf); } catch { }
            }

            // 4. Phương án dự phòng: Sử dụng QuestPDF nhưng theo đúng biểu mẫu Cổng Tổng cục Thuế
            try
            {
                var pdfBytes = GenerateNativePdf(invoice);
                if (pdfBytes != null && pdfBytes.Length > 0)
                {
                    try { await File.WriteAllBytesAsync(cachedPdfPath, pdfBytes); } catch { }
                    return pdfBytes;
                }
            }
            catch (Exception exQuest)
            {
                System.Diagnostics.Debug.WriteLine($"QuestPDF render exception: {exQuest.Message}");
            }

            return GenerateNativePdf(invoice);
        }

        public byte[] GenerateNativePdf(Invoice invoice)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(20, Unit.Point);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontFamily("Times New Roman").FontSize(9.5f).FontColor(Colors.Black));

                    page.Header().Element(c => ComposePdfHeader(c, invoice));
                    page.Content().Element(c => ComposePdfContent(c, invoice));
                    page.Footer().Element(c => ComposePdfFooter(c, invoice));
                });
            });

            return document.GeneratePdf();
        }

        private void ComposePdfHeader(IContainer container, Invoice invoice)
        {
            var symbolWithMau = (!string.IsNullOrEmpty(invoice.InvoiceSymbol) && !char.IsDigit(invoice.InvoiceSymbol[0]))
                ? $"1{invoice.InvoiceSymbol}"
                : invoice.InvoiceSymbol;

            var title = (invoice.InvoiceSymbol != null && (invoice.InvoiceSymbol.StartsWith("2") || invoice.InvoiceSymbol.Contains("2C")))
                ? "HÓA ĐƠN BÁN HÀNG"
                : "HÓA ĐƠN GIÁ TRỊ GIA TĂNG";

            container.Column(col =>
            {
                // Hàng 1: Quốc hiệu & Ký hiệu mẫu số
                col.Item().Row(row =>
                {
                    row.RelativeItem(3).Column(left =>
                    {
                        left.Item().AlignCenter().Text("CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM").Bold().FontSize(9.5f);
                        left.Item().AlignCenter().Text("Độc lập - Tự do - Hạnh phúc").Bold().FontSize(9f);
                        left.Item().AlignCenter().PaddingTop(2).LineHorizontal(0.8f).LineColor(Colors.Black);
                    });

                    row.RelativeItem(2).AlignRight().Column(right =>
                    {
                        right.Item().Text($"Mẫu số - Ký hiệu: {symbolWithMau}").Bold().FontSize(9.5f).FontColor(Colors.Red.Darken2);
                        right.Item().Text($"Số: {invoice.InvoiceNumber}").Bold().FontSize(13f).FontColor(Colors.Red.Darken2);
                    });
                });

                // Hàng 2: Tiêu đề hóa đơn
                col.Item().PaddingTop(10).AlignCenter().Column(center =>
                {
                    center.Item().AlignCenter().Text(title).Bold().FontSize(15f).FontColor(Colors.Red.Darken2);
                    center.Item().AlignCenter().Text("(Bản thể hiện của hóa đơn điện tử)").Italic().FontSize(8.5f);
                    center.Item().AlignCenter().Text($"Ngày {invoice.IssueDate:dd} tháng {invoice.IssueDate:MM} năm {invoice.IssueDate:yyyy}").FontSize(9f);
                });

                // Hàng 3: Mã CQT
                if (!string.IsNullOrWhiteSpace(invoice.TaxAuthorityCode))
                {
                    col.Item().PaddingTop(6).Border(0.8f).BorderColor(Colors.Blue.Darken2).Background(Colors.Blue.Lighten5).Padding(4).Column(cqt =>
                    {
                        cqt.Item().Text($"Mã của cơ quan thuế: {invoice.TaxAuthorityCode}").Bold().FontSize(8.5f).FontColor(Colors.Blue.Darken3);
                        cqt.Item().Text("(Hóa đơn điện tử có mã của cơ quan thuế được cấp bởi Cổng thông tin Tổng cục Thuế)").Italic().FontSize(7.5f).FontColor(Colors.Blue.Darken2);
                    });
                }
                else
                {
                    col.Item().PaddingTop(4).AlignRight().Text("(Hóa đơn điện tử không có mã của cơ quan thuế)").Italic().FontSize(8f).FontColor(Colors.Grey.Darken2);
                }

                col.Item().PaddingTop(6).LineHorizontal(1).LineColor(Colors.Black);
            });
        }

        private void ComposePdfContent(IContainer container, Invoice invoice)
        {
            container.PaddingTop(6).Column(col =>
            {
                // Thông tin Đơn vị bán hàng
                col.Item().Column(seller =>
                {
                    seller.Item().Text($"Đơn vị bán hàng (Seller): {invoice.SellerName?.ToUpper()}").Bold().FontSize(9.5f);
                    seller.Item().Text($"Mã số thuế (Tax code): {invoice.SellerTaxCode}").Bold().FontSize(9.5f);
                    seller.Item().Text($"Địa chỉ (Address): {invoice.SellerAddress}").FontSize(9f);
                });

                col.Item().PaddingTop(5).LineHorizontal(0.8f).LineColor(Colors.Black);

                // Thông tin Đơn vị mua hàng
                col.Item().PaddingTop(5).Column(buyer =>
                {
                    buyer.Item().Text($"Họ tên người mua hàng (Buyer): {(string.IsNullOrWhiteSpace(invoice.BuyerName) ? "Người mua không lấy hóa đơn" : invoice.BuyerName)}").FontSize(9f);
                    buyer.Item().Text($"Tên đơn vị (Company name): {(string.IsNullOrWhiteSpace(invoice.BuyerName) ? "---" : invoice.BuyerName)}").FontSize(9f);
                    buyer.Item().Text($"Mã số thuế (Tax code): {(string.IsNullOrWhiteSpace(invoice.BuyerTaxCode) ? "---" : invoice.BuyerTaxCode)}").Bold().FontSize(9.5f);
                    buyer.Item().Text($"Địa chỉ (Address): {(string.IsNullOrWhiteSpace(invoice.BuyerAddress) ? "---" : invoice.BuyerAddress)}").FontSize(9f);
                    buyer.Item().Row(r =>
                    {
                        r.RelativeItem().Text("Hình thức thanh toán: TM/CK").FontSize(9f);
                        r.RelativeItem().Text("Đồng tiền thanh toán: VND").FontSize(9f);
                    });
                });

                col.Item().PaddingTop(6).LineHorizontal(0.8f).LineColor(Colors.Black);

                // Bảng danh sách hàng hóa chuẩn Cổng Thuế
                col.Item().PaddingTop(6).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(24);   // STT
                        columns.RelativeColumn(3.4f); // Tên hàng hóa
                        columns.RelativeColumn(0.9f); // ĐVT
                        columns.RelativeColumn(1.0f); // Số lượng
                        columns.RelativeColumn(1.4f); // Đơn giá
                        columns.RelativeColumn(1.6f); // Thành tiền
                        columns.RelativeColumn(0.9f); // Thuế suất
                        columns.RelativeColumn(1.4f); // Tiền thuế
                    });

                    table.Header(header =>
                    {
                        header.Cell().Element(HeaderStyle).AlignCenter().Text("STT");
                        header.Cell().Element(HeaderStyle).Text("Tên hàng hóa, dịch vụ");
                        header.Cell().Element(HeaderStyle).AlignCenter().Text("ĐVT");
                        header.Cell().Element(HeaderStyle).AlignRight().Text("Số lượng");
                        header.Cell().Element(HeaderStyle).AlignRight().Text("Đơn giá");
                        header.Cell().Element(HeaderStyle).AlignRight().Text("Thành tiền");
                        header.Cell().Element(HeaderStyle).AlignCenter().Text("Thuế suất");
                        header.Cell().Element(HeaderStyle).AlignRight().Text("Tiền thuế");

                        static IContainer HeaderStyle(IContainer c) =>
                            c.DefaultTextStyle(x => x.Bold().FontSize(8.5f).FontColor(Colors.Black))
                             .Background(Colors.Grey.Lighten4)
                             .Border(0.5f).BorderColor(Colors.Black)
                             .PaddingVertical(4).PaddingHorizontal(3);
                    });

                    var details = invoice.Details.OrderBy(d => d.LineNumber).ToList();
                    if (!details.Any())
                    {
                        details.Add(new InvoiceDetail
                        {
                            LineNumber = 1,
                            ItemName = "Hàng hóa, dịch vụ theo hóa đơn gốc",
                            Unit = "Lô/Gói",
                            Quantity = 1,
                            UnitPrice = invoice.AmountBeforeTax,
                            AmountBeforeTax = invoice.AmountBeforeTax,
                            TaxRate = invoice.AmountBeforeTax > 0 ? Math.Round((invoice.TaxAmount / invoice.AmountBeforeTax) * 100, 0) : 10,
                            TaxAmount = invoice.TaxAmount,
                            TotalAmount = invoice.TotalAmount
                        });
                    }

                    for (int i = 0; i < details.Count; i++)
                    {
                        var item = details[i];

                        table.Cell().Element(CellStyle).AlignCenter().Text(item.LineNumber.ToString());
                        table.Cell().Element(CellStyle).Text(item.ItemName);
                        table.Cell().Element(CellStyle).AlignCenter().Text(item.Unit ?? "");
                        table.Cell().Element(CellStyle).AlignRight().Text(item.Quantity.ToString("#,##0.##"));
                        table.Cell().Element(CellStyle).AlignRight().Text(item.UnitPrice.ToString("#,##0"));
                        table.Cell().Element(CellStyle).AlignRight().Text(item.AmountBeforeTax.ToString("#,##0"));
                        table.Cell().Element(CellStyle).AlignCenter().Text(item.TaxRate >= 0 ? $"{item.TaxRate:0}%" : "KCT");
                        table.Cell().Element(CellStyle).AlignRight().Text(item.TaxAmount.ToString("#,##0"));
                    }

                    static IContainer CellStyle(IContainer c) =>
                        c.Border(0.5f).BorderColor(Colors.Black)
                         .PaddingVertical(3).PaddingHorizontal(3)
                         .DefaultTextStyle(x => x.FontSize(8f));
                });

                // Khung tổng cộng tiền thanh toán
                col.Item().PaddingTop(4).Border(0.5f).BorderColor(Colors.Black).Padding(6).Column(totals =>
                {
                    totals.Item().Row(r =>
                    {
                        r.RelativeItem().AlignRight().Text("Cộng tiền hàng (chưa có thuế GTGT):").Bold();
                        r.ConstantItem(120).AlignRight().Text($"{invoice.AmountBeforeTax:#,##0} VND").Bold();
                    });
                    totals.Item().Row(r =>
                    {
                        r.RelativeItem().AlignRight().Text("Tiền thuế GTGT:").Bold();
                        r.ConstantItem(120).AlignRight().Text($"{invoice.TaxAmount:#,##0} VND").Bold();
                    });
                    totals.Item().PaddingTop(2).LineHorizontal(0.5f).LineColor(Colors.Grey.Medium);
                    totals.Item().Row(r =>
                    {
                        r.RelativeItem().AlignRight().Text("Tổng cộng tiền thanh toán:").Bold().FontSize(10.5f);
                        r.ConstantItem(120).AlignRight().Text($"{invoice.TotalAmount:#,##0} VND").Bold().FontSize(11f).FontColor(Colors.Red.Darken2);
                    });
                    totals.Item().PaddingTop(3).Text($"Số tiền viết bằng chữ: {NumberToVietnameseWords((long)Math.Round(invoice.TotalAmount))}").Italic().FontSize(8.5f);
                });

                // Chữ ký điện tử Người mua & Người bán
                col.Item().PaddingTop(15).Row(sig =>
                {
                    sig.RelativeItem().AlignCenter().Column(b =>
                    {
                        b.Item().Text("NGƯỜI MUA HÀNG").Bold().FontSize(9f);
                        b.Item().Text("(Ký, ghi rõ họ tên)").FontSize(8f).Italic();
                    });

                    sig.RelativeItem().AlignCenter().Column(s =>
                    {
                        s.Item().Text("NGƯỜI BÁN HÀNG").Bold().FontSize(9f);
                        s.Item().Text("(Chữ ký điện tử, chữ ký số)").FontSize(8f).Italic();
                        s.Item().PaddingTop(4).Border(1f).BorderColor(Colors.Green.Darken2).Background(Colors.Green.Lighten5).Padding(4).Column(stamp =>
                        {
                            stamp.Item().AlignCenter().Text("✓ ĐÃ KÝ ĐIỆN TỬ HỢP LỆ").Bold().FontSize(8f).FontColor(Colors.Green.Darken2);
                            stamp.Item().AlignCenter().Text(invoice.SellerName ?? "").FontSize(7.5f).FontColor(Colors.Green.Darken3);
                            stamp.Item().AlignCenter().Text($"Ngày ký: {invoice.IssueDate:dd/MM/yyyy}").FontSize(7f).FontColor(Colors.Grey.Darken1);
                        });
                    });
                });
            });
        }

        private void ComposePdfFooter(IContainer container, Invoice invoice)
        {
            var symbolWithMau = (!string.IsNullOrEmpty(invoice.InvoiceSymbol) && !char.IsDigit(invoice.InvoiceSymbol[0]))
                ? $"1{invoice.InvoiceSymbol}"
                : invoice.InvoiceSymbol;

            container.Column(col =>
            {
                col.Item().LineHorizontal(0.5f).LineColor(Colors.Grey.Medium);
                col.Item().PaddingTop(3).Row(row =>
                {
                    row.RelativeItem().Text($"Tra cứu hóa đơn tại Cổng HĐĐT: https://hoadondientu.gdt.gov.vn | Mã tra cứu: {symbolWithMau}-{invoice.InvoiceNumber}").FontSize(7.5f).FontColor(Colors.Grey.Darken1);
                    row.AutoItem().Text(x =>
                    {
                        x.Span("Trang ");
                        x.CurrentPageNumber();
                        x.Span(" / ");
                        x.TotalPages();
                    });
                });
            });
        }

        private static readonly string[] Digits = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };

        public static string NumberToVietnameseWords(long number)
        {
            if (number == 0) return "Không đồng.";
            if (number < 0) return "Âm " + NumberToVietnameseWords(-number);

            string result = "";
            string[] units = { "", " nghìn", " triệu", " tỷ", " nghìn tỷ", " triệu tỷ" };
            int unitIndex = 0;

            while (number > 0)
            {
                long group = number % 1000;
                if (group > 0)
                {
                    string groupText = ReadThreeDigits((int)group, number >= 1000);
                    result = groupText + units[unitIndex] + (string.IsNullOrEmpty(result) ? "" : " ") + result;
                }
                number /= 1000;
                unitIndex++;
            }

            result = result.Trim();
            if (!string.IsNullOrEmpty(result))
            {
                result = char.ToUpper(result[0]) + result.Substring(1) + " đồng.";
            }
            return result;
        }

        private static string ReadThreeDigits(int number, bool hasHigherGroups)
        {
            int hundreds = number / 100;
            int tens = (number % 100) / 10;
            int ones = number % 10;

            var sb = new StringBuilder();

            if (hundreds > 0 || hasHigherGroups)
            {
                sb.Append(Digits[hundreds]).Append(" trăm");
            }

            if (tens > 1)
            {
                if (sb.Length > 0) sb.Append(" ");
                sb.Append(Digits[tens]).Append(" mươi");
                if (ones == 1) sb.Append(" mốt");
                else if (ones == 4) sb.Append(" tư");
                else if (ones == 5) sb.Append(" lăm");
                else if (ones > 0) sb.Append(" ").Append(Digits[ones]);
            }
            else if (tens == 1)
            {
                if (sb.Length > 0) sb.Append(" ");
                sb.Append("mười");
                if (ones == 1) sb.Append(" một");
                else if (ones == 5) sb.Append(" lăm");
                else if (ones > 0) sb.Append(" ").Append(Digits[ones]);
            }
            else if (tens == 0 && ones > 0)
            {
                if (sb.Length > 0) sb.Append(" lẻ ");
                sb.Append(Digits[ones]);
            }

            return sb.ToString().Trim();
        }

        public string GenerateInvoiceHtml(Invoice invoice)
        {
            var symbolWithMau = (!string.IsNullOrEmpty(invoice.InvoiceSymbol) && !char.IsDigit(invoice.InvoiceSymbol[0]))
                ? $"1{invoice.InvoiceSymbol}"
                : invoice.InvoiceSymbol;

            var title = (invoice.InvoiceSymbol != null && (invoice.InvoiceSymbol.StartsWith("2") || invoice.InvoiceSymbol.Contains("2C")))
                ? "HÓA ĐƠN BÁN HÀNG"
                : "HÓA ĐƠN GIÁ TRỊ GIA TĂNG";

            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html lang='vi'>");
            sb.AppendLine("<head>");
            sb.AppendLine("<meta charset='utf-8'/>");
            sb.AppendLine($"<title>Hóa đơn điện tử - {symbolWithMau}-{invoice.InvoiceNumber}</title>");
            sb.AppendLine("<style>");
            sb.AppendLine("body { font-family: 'Times New Roman', Times, serif; margin: 0; padding: 15px; color: #000; background: #ffffff; }");
            sb.AppendLine(".invoice-box { max-width: 800px; margin: auto; padding: 25px 35px; border: 1.5px solid #000; background: #ffffff; }");
            sb.AppendLine(".top-row { display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 12px; }");
            sb.AppendLine(".quoc-hieu { text-align: center; width: 45%; }");
            sb.AppendLine(".quoc-hieu-1 { font-size: 12px; font-weight: bold; text-transform: uppercase; }");
            sb.AppendLine(".quoc-hieu-2 { font-size: 11.5px; font-weight: bold; }");
            sb.AppendLine(".quoc-hieu-line { width: 140px; height: 1px; background: #000; margin: 3px auto 0 auto; }");
            sb.AppendLine(".inv-meta { text-align: right; width: 50%; font-size: 12px; line-height: 1.6; }");
            sb.AppendLine(".header-title { text-align: center; margin: 10px 0 14px 0; }");
            sb.AppendLine(".header-title h2 { margin: 0; color: #b91c1c; text-transform: uppercase; font-size: 20px; letter-spacing: 0.5px; font-weight: bold; }");
            sb.AppendLine(".header-title p { margin: 3px 0; font-size: 12px; font-style: italic; color: #374151; }");
            sb.AppendLine(".cqt-box { margin: 8px 0 12px 0; padding: 6px 12px; border: 1px dashed #2563eb; background: #eff6ff; font-size: 11.5px; border-radius: 3px; }");
            sb.AppendLine(".party-seller { border-top: 1px solid #000; border-bottom: 1px solid #000; padding: 7px 0; margin-bottom: 7px; font-size: 12.5px; line-height: 1.6; }");
            sb.AppendLine(".party-buyer { border-bottom: 1px solid #000; padding-bottom: 7px; margin-bottom: 12px; font-size: 12.5px; line-height: 1.6; }");
            sb.AppendLine("table.items { width: 100%; border-collapse: collapse; font-size: 12px; border: 1px solid #000; }");
            sb.AppendLine("table.items th, table.items td { border: 1px solid #000; padding: 6px 8px; }");
            sb.AppendLine("table.items th { background: #f8fafc; color: #000; font-weight: bold; text-align: center; }");
            sb.AppendLine(".text-right { text-align: right; }");
            sb.AppendLine(".text-center { text-align: center; }");
            sb.AppendLine(".totals-box { border: 1px solid #000; border-top: none; padding: 8px 12px; font-size: 12.5px; }");
            sb.AppendLine(".totals-table { width: 100%; }");
            sb.AppendLine(".totals-table td { padding: 3px 0; }");
            sb.AppendLine(".sign-box { display: flex; justify-content: space-between; margin-top: 25px; padding: 0 40px; text-align: center; font-size: 12px; }");
            sb.AppendLine(".stamp { margin-top: 10px; border: 1.5px solid #16a34a; background: #f0fdf4; color: #15803d; padding: 6px 14px; border-radius: 4px; font-size: 11px; font-weight: bold; display: inline-block; }");
            sb.AppendLine(".footer-note { margin-top: 25px; border-top: 1px solid #94a3b8; padding-top: 6px; font-size: 10.5px; color: #64748b; display: flex; justify-content: space-between; }");
            sb.AppendLine("</style>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body>");

            sb.AppendLine("<div class='invoice-box'>");

            // Quốc hiệu & Ký hiệu
            sb.AppendLine("<div class='top-row'>");
            sb.AppendLine("<div class='quoc-hieu'>");
            sb.AppendLine("<div class='quoc-hieu-1'>CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM</div>");
            sb.AppendLine("<div class='quoc-hieu-2'>Độc lập - Tự do - Hạnh phúc</div>");
            sb.AppendLine("<div class='quoc-hieu-line'></div>");
            sb.AppendLine("</div>");
            sb.AppendLine("<div class='inv-meta'>");
            sb.AppendLine($"<div><strong>Mẫu số - Ký hiệu (Serial No.):</strong> <span style='font-weight:bold; color:#b91c1c; font-size:13px;'>{symbolWithMau}</span></div>");
            sb.AppendLine($"<div><strong>Số (Invoice No.):</strong> <span style='font-weight:bold; color:#b91c1c; font-size:16px;'>{invoice.InvoiceNumber}</span></div>");
            sb.AppendLine("</div>");
            sb.AppendLine("</div>");

            // Tiêu đề
            sb.AppendLine("<div class='header-title'>");
            sb.AppendLine($"<h2>{title}</h2>");
            sb.AppendLine("<p>(Bản thể hiện của hóa đơn điện tử)</p>");
            sb.AppendLine($"<p>Ngày {invoice.IssueDate:dd} tháng {invoice.IssueDate:MM} năm {invoice.IssueDate:yyyy}</p>");
            sb.AppendLine("</div>");

            // Khung xác thực CQT
            if (!string.IsNullOrWhiteSpace(invoice.TaxAuthorityCode))
            {
                sb.AppendLine("<div class='cqt-box'>");
                sb.AppendLine($"<strong>Mã của cơ quan thuế:</strong> <span style='font-family:monospace; font-weight:bold; color:#1e40af; font-size:12.5px;'>{invoice.TaxAuthorityCode}</span><br>");
                sb.AppendLine("<span style='font-style:italic; color:#1d4ed8;'>(Hóa đơn điện tử có mã của cơ quan thuế được cấp bởi Cổng thông tin Tổng cục Thuế)</span>");
                sb.AppendLine("</div>");
            }
            else
            {
                sb.AppendLine("<div style='margin:4px 0 10px 0; font-size:11px; font-style:italic; color:#4b5563; text-align:right;'>");
                sb.AppendLine("(Hóa đơn điện tử không có mã của cơ quan thuế)");
                sb.AppendLine("</div>");
            }

            // Đơn vị bán hàng
            sb.AppendLine("<div class='party-seller'>");
            sb.AppendLine($"<div><strong>Đơn vị bán hàng (Seller):</strong> <span style='font-weight:bold; text-transform:uppercase;'>{invoice.SellerName}</span></div>");
            sb.AppendLine($"<div><strong>Mã số thuế (Tax code):</strong> <span style='font-weight:bold; font-family:monospace; font-size:13px;'>{invoice.SellerTaxCode}</span></div>");
            sb.AppendLine($"<div><strong>Địa chỉ (Address):</strong> {invoice.SellerAddress}</div>");
            sb.AppendLine("</div>");

            // Đơn vị mua hàng
            sb.AppendLine("<div class='party-buyer'>");
            sb.AppendLine($"<div><strong>Họ tên người mua hàng (Buyer):</strong> {(string.IsNullOrWhiteSpace(invoice.BuyerName) ? "Người mua không lấy hóa đơn" : invoice.BuyerName)}</div>");
            sb.AppendLine($"<div><strong>Tên đơn vị (Company name):</strong> {(string.IsNullOrWhiteSpace(invoice.BuyerName) ? "---" : invoice.BuyerName)}</div>");
            sb.AppendLine($"<div><strong>Mã số thuế (Tax code):</strong> <span style='font-weight:bold; font-family:monospace; font-size:13px;'>{(string.IsNullOrWhiteSpace(invoice.BuyerTaxCode) ? "---" : invoice.BuyerTaxCode)}</span></div>");
            sb.AppendLine($"<div><strong>Địa chỉ (Address):</strong> {invoice.BuyerAddress}</div>");
            sb.AppendLine("<div><strong>Hình thức thanh toán (Payment method):</strong> TM/CK &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <strong>Đồng tiền thanh toán:</strong> VND</div>");
            sb.AppendLine("</div>");

            // Bảng danh mục hàng hóa chuẩn Cổng Thuế
            sb.AppendLine("<table class='items'>");
            sb.AppendLine("<thead><tr><th style='width:35px;'>STT</th><th>Tên hàng hóa, dịch vụ</th><th style='width:55px;'>ĐVT</th><th style='width:65px;'>Số lượng</th><th style='width:95px;'>Đơn giá</th><th style='width:105px;'>Thành tiền</th><th style='width:65px;'>Thuế suất</th><th style='width:95px;'>Tiền thuế</th></tr></thead>");
            sb.AppendLine("<tbody>");

            var details = invoice.Details.OrderBy(d => d.LineNumber).ToList();
            if (details.Any())
            {
                foreach (var d in details)
                {
                    sb.AppendLine($"<tr><td class='text-center'>{d.LineNumber}</td><td>{d.ItemName}</td><td class='text-center'>{d.Unit}</td><td class='text-right'>{d.Quantity:N0}</td><td class='text-right'>{d.UnitPrice:N0} đ</td><td class='text-right'>{d.AmountBeforeTax:N0} đ</td><td class='text-center'>{(d.TaxRate == -1 ? "KCT" : $"{d.TaxRate}%")}</td><td class='text-right'>{d.TaxAmount:N0} đ</td></tr>");
                }
            }
            else
            {
                sb.AppendLine($"<tr><td class='text-center'>1</td><td>Hàng hóa, dịch vụ theo hóa đơn gốc</td><td class='text-center'>Lô/Gói</td><td class='text-right'>1</td><td class='text-right'>{invoice.AmountBeforeTax:N0} đ</td><td class='text-right'>{invoice.AmountBeforeTax:N0} đ</td><td class='text-center'>10%</td><td class='text-right'>{invoice.TaxAmount:N0} đ</td></tr>");
            }

            sb.AppendLine("</tbody>");
            sb.AppendLine("</table>");

            // Khung tổng tiền
            sb.AppendLine("<div class='totals-box'>");
            sb.AppendLine("<table class='totals-table'>");
            sb.AppendLine($"<tr><td class='text-right'><strong>Cộng tiền hàng (chưa có thuế GTGT):</strong></td><td class='text-right' style='width:130px; font-weight:bold;'>{invoice.AmountBeforeTax:#,##0} VND</td></tr>");
            sb.AppendLine($"<tr><td class='text-right'><strong>Tiền thuế GTGT:</strong></td><td class='text-right' style='font-weight:bold;'>{invoice.TaxAmount:#,##0} VND</td></tr>");
            sb.AppendLine($"<tr style='border-top:1px dashed #64748b;'><td class='text-right' style='padding-top:5px;'><strong style='font-size:13.5px;'>Tổng cộng tiền thanh toán:</strong></td><td class='text-right' style='padding-top:5px; font-weight:bold; font-size:15px; color:#b91c1c;'>{invoice.TotalAmount:#,##0} VND</td></tr>");
            sb.AppendLine("</table>");
            sb.AppendLine("<div style='margin-top:6px; font-style:italic; border-top:1px dashed #cbd5e1; padding-top:5px;'>");
            sb.AppendLine($"<strong>Số tiền viết bằng chữ:</strong> {NumberToVietnameseWords((long)Math.Round(invoice.TotalAmount))}");
            sb.AppendLine("</div>");
            sb.AppendLine("</div>");

            // Chữ ký điện tử
            sb.AppendLine("<div class='sign-box'>");
            sb.AppendLine("<div><div style='font-weight:bold;'>NGƯỜI MUA HÀNG</div><div style='font-style:italic; font-size:11px;'>(Ký, ghi rõ họ tên)</div></div>");
            sb.AppendLine("<div>");
            sb.AppendLine("<div style='font-weight:bold;'>NGƯỜI BÁN HÀNG</div>");
            sb.AppendLine("<div style='font-style:italic; font-size:11px;'>(Chữ ký điện tử, chữ ký số)</div>");
            sb.AppendLine($"<div class='stamp'>✓ ĐÃ KÝ ĐIỆN TỬ HỢP LỆ<br><span style='font-size:11.5px; text-transform:uppercase;'>{invoice.SellerName}</span><br><span style='font-size:10px; font-weight:normal; color:#475569;'>Ngày ký: {invoice.IssueDate:dd/MM/yyyy HH:mm:ss}</span></div>");
            sb.AppendLine("</div>");
            sb.AppendLine("</div>");

            // Footer
            sb.AppendLine("<div class='footer-note'>");
            sb.AppendLine("<div>Tra cứu hóa đơn tại Cổng thông tin HĐĐT - Tổng cục Thuế: https://hoadondientu.gdt.gov.vn</div>");
            sb.AppendLine($"<div>Mã tra cứu: {symbolWithMau}-{invoice.InvoiceNumber}</div>");
            sb.AppendLine("</div>");

            sb.AppendLine("</div>");
            sb.AppendLine("</body>");
            sb.AppendLine("</html>");

            return sb.ToString();
        }

        public string GenerateInvoiceXml(Invoice invoice)
        {
            string EscapeXml(string? s) => System.Security.SecurityElement.Escape(s ?? string.Empty) ?? string.Empty;
            var symbol = invoice.InvoiceSymbol ?? "C26TAA";
            var khmsHDon = char.IsDigit(symbol.FirstOrDefault()) ? symbol.Substring(0, 1) : "1";
            var khHDon = char.IsDigit(symbol.FirstOrDefault()) && symbol.Length > 1 ? symbol.Substring(1) : symbol;

            var sb = new StringBuilder();
            sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
            sb.AppendLine("<HDon>");
            sb.AppendLine("  <DLHDon>");
            sb.AppendLine("    <TTChung>");
            sb.AppendLine("      <PBan>2.0.0</PBan>");
            sb.AppendLine($"      <THDon>{(khmsHDon == "2" ? "Hóa đơn bán hàng" : "Hóa đơn giá trị gia tăng")}</THDon>");
            sb.AppendLine($"      <KHMSHDon>{EscapeXml(khmsHDon)}</KHMSHDon>");
            sb.AppendLine($"      <KHHDon>{EscapeXml(khHDon)}</KHHDon>");
            sb.AppendLine($"      <SHDon>{EscapeXml(invoice.InvoiceNumber)}</SHDon>");
            sb.AppendLine($"      <NLap>{invoice.IssueDate:yyyy-MM-dd}</NLap>");
            sb.AppendLine($"      <DVTTe>{EscapeXml(string.IsNullOrWhiteSpace(invoice.Currency) ? "VND" : invoice.Currency)}</DVTTe>");
            sb.AppendLine($"      <TGia>{invoice.ExchangeRate:0.##}</TGia>");
            sb.AppendLine($"      <HTTToan>{EscapeXml(string.IsNullOrWhiteSpace(invoice.PaymentMethod) ? "TM/CK" : invoice.PaymentMethod)}</HTTToan>");
            sb.AppendLine("    </TTChung>");
            sb.AppendLine("    <NDHDon>");
            sb.AppendLine("      <NBan>");
            sb.AppendLine($"        <Ten>{EscapeXml(invoice.SellerName)}</Ten>");
            sb.AppendLine($"        <MST>{EscapeXml(invoice.SellerTaxCode)}</MST>");
            sb.AppendLine($"        <DChi>{EscapeXml(invoice.SellerAddress)}</DChi>");
            sb.AppendLine("      </NBan>");
            sb.AppendLine("      <NMua>");
            sb.AppendLine($"        <Ten>{EscapeXml(invoice.BuyerName)}</Ten>");
            sb.AppendLine($"        <MST>{EscapeXml(invoice.BuyerTaxCode)}</MST>");
            sb.AppendLine($"        <DChi>{EscapeXml(invoice.BuyerAddress)}</DChi>");
            sb.AppendLine("      </NMua>");
            sb.AppendLine("      <DSHHDVu>");

            var details = invoice.Details.OrderBy(d => d.LineNumber).ToList();
            if (!details.Any())
            {
                details.Add(new InvoiceDetail
                {
                    LineNumber = 1,
                    ItemName = "Hàng hóa, dịch vụ theo hóa đơn gốc",
                    Unit = "Lô/Gói",
                    Quantity = 1,
                    UnitPrice = invoice.AmountBeforeTax,
                    AmountBeforeTax = invoice.AmountBeforeTax,
                    TaxRate = invoice.AmountBeforeTax > 0 ? Math.Round((invoice.TaxAmount / invoice.AmountBeforeTax) * 100, 0) : 10,
                    TaxAmount = invoice.TaxAmount,
                    TotalAmount = invoice.TotalAmount
                });
            }

            foreach (var d in details)
            {
                sb.AppendLine("        <HHDVu>");
                sb.AppendLine("          <TChat>1</TChat>");
                sb.AppendLine($"          <STT>{d.LineNumber}</STT>");
                sb.AppendLine($"          <MHHDVu>{EscapeXml(d.ItemCode)}</MHHDVu>");
                sb.AppendLine($"          <THHDVu>{EscapeXml(d.ItemName)}</THHDVu>");
                sb.AppendLine($"          <DVTinh>{EscapeXml(d.Unit)}</DVTinh>");
                sb.AppendLine($"          <SLuong>{d.Quantity:0.####}</SLuong>");
                sb.AppendLine($"          <DGia>{d.UnitPrice:0.##}</DGia>");
                sb.AppendLine($"          <ThTien>{d.AmountBeforeTax:0.##}</ThTien>");
                sb.AppendLine($"          <TSuat>{(d.TaxRate < 0 ? "KCT" : $"{d.TaxRate:0}%")}</TSuat>");
                sb.AppendLine("        </HHDVu>");
            }

            sb.AppendLine("      </DSHHDVu>");
            sb.AppendLine("      <TToan>");
            sb.AppendLine($"        <TgTCThue>{invoice.AmountBeforeTax:0.##}</TgTCThue>");
            sb.AppendLine($"        <TgTThue>{invoice.TaxAmount:0.##}</TgTThue>");
            sb.AppendLine($"        <TgTTTBSo>{invoice.TotalAmount:0.##}</TgTTTBSo>");
            sb.AppendLine($"        <TgTTTBChu>{EscapeXml(NumberToVietnameseWords((long)Math.Round(invoice.TotalAmount)))}</TgTTTBChu>");
            sb.AppendLine("      </TToan>");
            sb.AppendLine("    </NDHDon>");
            sb.AppendLine("  </DLHDon>");
            if (!string.IsNullOrWhiteSpace(invoice.TaxAuthorityCode))
            {
                sb.AppendLine($"  <MCCQT>{EscapeXml(invoice.TaxAuthorityCode)}</MCCQT>");
            }
            sb.AppendLine("</HDon>");
            return sb.ToString();
        }
        private static (string Name, string TaxCode, string Address) ResolveCompanyInfo(TaxAccount? taxAccount, List<Invoice> invoices, bool isBanRa)
        {
            string name = !string.IsNullOrWhiteSpace(taxAccount?.CompanyName)
                ? taxAccount.CompanyName
                : (invoices.FirstOrDefault(i => !string.IsNullOrEmpty(isBanRa ? i.SellerName : i.BuyerName))?.BuyerName ?? "CÔNG TY TNHH MÔI TRƯỜNG NDT");
            string taxCode = !string.IsNullOrWhiteSpace(taxAccount?.TaxCode)
                ? taxAccount.TaxCode
                : (invoices.FirstOrDefault(i => !string.IsNullOrEmpty(isBanRa ? i.SellerTaxCode : i.BuyerTaxCode))?.BuyerTaxCode ?? "0317668491");
            string address = !string.IsNullOrWhiteSpace(taxAccount?.Address)
                ? taxAccount.Address
                : (invoices.FirstOrDefault(i => !string.IsNullOrEmpty(isBanRa ? i.SellerAddress : i.BuyerAddress))?.BuyerAddress ?? "490/1 An Dương Vương, Phường Bình Phú, TP. Hồ Chí Minh");
            return (name, taxCode, address);
    }
}

}
