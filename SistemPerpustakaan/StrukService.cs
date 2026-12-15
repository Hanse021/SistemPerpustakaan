
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Windows.Forms;
using PdfSharp;

namespace SistemPerpustakaan
{
    public enum ReceiptType
    {
        Loan,
        Return
    }

    public static class StrukService
    {
        // ==========================================
        // 1. DATA TRANSAKSI
        // ==========================================

        private class ReceiptData
        {
            public string LoanCode;
            public string MemberCode;
            public string MemberName;
            public string PhoneNumber;

            public string BookCode;
            public string BookTitle;
            public string Author;

            public DateTime LoanDate;
            public DateTime DueDate;
            public DateTime? ReturnDate;

            public string LoanStatus;

            public decimal FineAmount;
            public decimal TotalPaid;

            public decimal RemainingFine
            {
                get
                {
                    return Math.Max(0m, FineAmount - TotalPaid);
                }
            }

            public int LateDays
            {
                get
                {
                    if (!ReturnDate.HasValue)
                        return 0;

                    return Math.Max(
                        0,
                        (ReturnDate.Value.Date - DueDate.Date).Days
                    );
                }
            }
        }

        // ==========================================
        // 2. MENGAMBIL DATA TRANSAKSI
        // ==========================================

        private static ReceiptData LoadReceiptData(int loanId)
        {
            string query = @"
                SELECT
                    l.LoanCode,
                    l.LoanDate,
                    l.DueDate,
                    l.ReturnDate,
                    l.LoanStatus,
                    l.FineAmount,

                    m.MemberCode,
                    m.FullName AS MemberName,
                    m.PhoneNumber,

                    b.BookCode,
                    b.Title AS BookTitle,
                    b.Author,

                    ISNULL(
                        SUM(fp.AmountPaid),
                        CONVERT(DECIMAL(18,2), 0)
                    ) AS TotalPaid

                FROM dbo.Loans l

                INNER JOIN dbo.Members m
                    ON m.MemberId = l.MemberId

                INNER JOIN dbo.Books b
                    ON b.BookId = l.BookId

                LEFT JOIN dbo.FinePayments fp
                    ON fp.LoanId = l.LoanId

                WHERE l.LoanId = @LoanId

                GROUP BY
                    l.LoanCode,
                    l.LoanDate,
                    l.DueDate,
                    l.ReturnDate,
                    l.LoanStatus,
                    l.FineAmount,
                    m.MemberCode,
                    m.FullName,
                    m.PhoneNumber,
                    b.BookCode,
                    b.Title,
                    b.Author;
            ";

            using (SqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@LoanId", SqlDbType.Int)
                        .Value = loanId;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new Exception(
                                "Data transaksi tidak ditemukan."
                            );
                        }

                        return new ReceiptData
                        {
                            LoanCode = Convert.ToString(reader["LoanCode"]),
                            MemberCode = Convert.ToString(reader["MemberCode"]),
                            MemberName = Convert.ToString(reader["MemberName"]),

                            PhoneNumber =
                                reader["PhoneNumber"] == DBNull.Value
                                ? "-"
                                : Convert.ToString(reader["PhoneNumber"]),

                            BookCode = Convert.ToString(reader["BookCode"]),
                            BookTitle = Convert.ToString(reader["BookTitle"]),
                            Author = Convert.ToString(reader["Author"]),

                            LoanDate = Convert.ToDateTime(reader["LoanDate"]),
                            DueDate = Convert.ToDateTime(reader["DueDate"]),

                            ReturnDate =
                                reader["ReturnDate"] == DBNull.Value
                                ? (DateTime?)null
                                : Convert.ToDateTime(reader["ReturnDate"]),

                            LoanStatus = Convert.ToString(reader["LoanStatus"]),

                            FineAmount = Convert.ToDecimal(reader["FineAmount"]),
                            TotalPaid = Convert.ToDecimal(reader["TotalPaid"])
                        };
                    }
                }
            }
        }

        // ==========================================
        // 3. GENERATE PDF
        // ==========================================

        public static void GeneratePdf(
            int loanId,
            ReceiptType type,
            string filePath)
        {
            ReceiptData data = LoadReceiptData(loanId);

            if (type == ReceiptType.Return &&
                !data.ReturnDate.HasValue)
            {
                throw new Exception(
                    "Bukti pengembalian hanya tersedia setelah buku dikembalikan."
                );
            }

            PdfDocument document = new PdfDocument();

            document.Info.Title = type == ReceiptType.Loan
                ? "Bukti Peminjaman " + data.LoanCode
                : "Bukti Pengembalian " + data.LoanCode;

            document.Info.Creator = "Sistem Perpustakaan Digital";

            PdfPage page = document.AddPage();
            page.Size = PageSize.A5;

            using (XGraphics gfx = XGraphics.FromPdfPage(page))
            {
                DrawPdfReceipt(gfx, page, data, type);
            }

            document.Save(filePath);
        }

        // ==========================================
        // 4. MENGGAMBAR PDF
        // ==========================================

        private static void DrawPdfReceipt(
            XGraphics gfx,
            PdfPage page,
            ReceiptData data,
            ReceiptType type)
        {
            double width = page.Width.Point;

            XFont titleFont = new XFont(
                "Arial", 16, XFontStyleEx.Bold);

            XFont subtitleFont = new XFont(
                "Arial", 11, XFontStyleEx.Bold);

            XFont normalFont = new XFont(
                "Arial", 9, XFontStyleEx.Regular);

            XFont boldFont = new XFont(
                "Arial", 9, XFontStyleEx.Bold);

            XFont smallFont = new XFont(
                "Arial", 8, XFontStyleEx.Regular);

            string receiptTitle = type == ReceiptType.Loan
                ? "BUKTI PEMINJAMAN BUKU"
                : "BUKTI PENGEMBALIAN BUKU";

            gfx.DrawString(
                "PERPUSTAKAAN DIGITAL",
                titleFont,
                XBrushes.Black,
                new XRect(20, 25, width - 40, 25),
                XStringFormats.Center
            );

            gfx.DrawString(
                receiptTitle,
                subtitleFont,
                XBrushes.Black,
                new XRect(20, 55, width - 40, 20),
                XStringFormats.Center
            );

            gfx.DrawLine(
                XPens.DarkGray,
                35, 85,
                width - 35, 85
            );

            double y = 105;

            DrawPdfLine(
                gfx, "Kode Transaksi", data.LoanCode, normalFont, ref y);

            DrawPdfLine(
                gfx, "Kode Anggota", data.MemberCode, normalFont, ref y);

            DrawPdfLine(
                gfx, "Nama Anggota", data.MemberName, normalFont, ref y);

            DrawPdfLine(
                gfx, "Nomor Telepon", data.PhoneNumber, normalFont, ref y);

            gfx.DrawLine(XPens.LightGray, 35, y, width - 35, y);
            y += 18;

            gfx.DrawString(
                "INFORMASI BUKU",
                boldFont,
                XBrushes.Black,
                40, y
            );

            y += 23;

            DrawPdfLine(
                gfx, "Kode Buku", data.BookCode, normalFont, ref y);

            DrawPdfLine(
                gfx, "Judul Buku", data.BookTitle, normalFont, ref y);

            DrawPdfLine(
                gfx, "Pengarang", data.Author, normalFont, ref y);

            gfx.DrawLine(XPens.LightGray, 35, y, width - 35, y);
            y += 18;

            gfx.DrawString(
                "INFORMASI TRANSAKSI",
                boldFont,
                XBrushes.Black,
                40, y
            );

            y += 23;

            DrawPdfLine(
                gfx, "Tanggal Pinjam",
                data.LoanDate.ToString("dd-MM-yyyy"),
                normalFont, ref y);

            DrawPdfLine(
                gfx, "Batas Pengembalian",
                data.DueDate.ToString("dd-MM-yyyy"),
                normalFont, ref y);

            if (type == ReceiptType.Return)
            {
                DrawPdfLine(
                    gfx, "Tanggal Kembali",
                    data.ReturnDate.Value.ToString("dd-MM-yyyy"),
                    normalFont, ref y);

                DrawPdfLine(
                    gfx, "Hari Terlambat",
                    data.LateDays + " hari",
                    normalFont, ref y);

                gfx.DrawLine(XPens.LightGray, 35, y, width - 35, y);
                y += 18;

                gfx.DrawString(
                    "RINCIAN DENDA",
                    boldFont,
                    XBrushes.Black,
                    40, y
                );

                y += 23;

                DrawPdfLine(
                    gfx, "Total Denda",
                    "Rp " + Money(data.FineAmount),
                    normalFont, ref y);

                DrawPdfLine(
                    gfx, "Total Dibayar",
                    "Rp " + Money(data.TotalPaid),
                    normalFont, ref y);

                DrawPdfLine(
                    gfx, "Sisa Denda",
                    "Rp " + Money(data.RemainingFine),
                    boldFont, ref y);
            }
            else
            {
                DrawPdfLine(
                    gfx, "Status Peminjaman",
                    data.LoanStatus,
                    normalFont, ref y);
            }

            gfx.DrawLine(
                XPens.DarkGray,
                35, 535,
                width - 35, 535
            );

            gfx.DrawString(
                "Terima kasih telah menggunakan layanan perpustakaan.",
                smallFont,
                XBrushes.Gray,
                new XRect(25, 542, width - 50, 20),
                XStringFormats.Center
            );
        }

        private static void DrawPdfLine(
            XGraphics gfx,
            string label,
            string value,
            XFont font,
            ref double y)
        {
            gfx.DrawString(
                label + ": " + value,
                font,
                XBrushes.Black,
                new XRect(40, y, 340, 20),
                XStringFormats.TopLeft
            );

            y += 21;
        }

        // ==========================================
        // 5. PRINT PREVIEW
        // ==========================================

        public static void ShowPrintPreview(
            int loanId,
            ReceiptType type,
            IWin32Window owner)
        {
            ReceiptData data = LoadReceiptData(loanId);

            if (type == ReceiptType.Return &&
                !data.ReturnDate.HasValue)
            {
                throw new Exception(
                    "Bukti pengembalian hanya tersedia setelah buku dikembalikan."
                );
            }

            using (PrintDocument document = new PrintDocument())
            using (PrintPreviewDialog preview = new PrintPreviewDialog())
            {
                document.DocumentName =
                    type == ReceiptType.Loan
                    ? "Bukti Peminjaman " + data.LoanCode
                    : "Bukti Pengembalian " + data.LoanCode;

                document.DefaultPageSettings.Margins =
                    new Margins(50, 50, 50, 50);

                document.PrintPage += (sender, e) =>
                {
                    DrawPrintReceipt(
                        e.Graphics,
                        e.MarginBounds,
                        data,
                        type
                    );

                    e.HasMorePages = false;
                };

                preview.Document = document;
                preview.Width = 1000;
                preview.Height = 750;
                preview.StartPosition = FormStartPosition.CenterParent;

                preview.ShowDialog(owner);
            }
        }

        // ==========================================
        // 6. MENGGAMBAR PRINT PREVIEW
        // ==========================================

        private static void DrawPrintReceipt(
            Graphics graphics,
            Rectangle bounds,
            ReceiptData data,
            ReceiptType type)
        {
            float x = bounds.Left;
            float y = bounds.Top;
            float lineWidth = bounds.Width;

            using (Font titleFont =
                new Font("Arial", 16, FontStyle.Bold))
            using (Font subtitleFont =
                new Font("Arial", 11, FontStyle.Bold))
            using (Font normalFont =
                new Font("Arial", 10))
            using (Font boldFont =
                new Font("Arial", 10, FontStyle.Bold))
            using (Font smallFont =
                new Font("Arial", 8))
            {
                string title = "PERPUSTAKAAN DIGITAL";

                string receiptTitle = type == ReceiptType.Loan
                    ? "BUKTI PEMINJAMAN BUKU"
                    : "BUKTI PENGEMBALIAN BUKU";

                graphics.DrawString(
                    title, titleFont, Brushes.Black,
                    x, y
                );

                y += 35;

                graphics.DrawString(
                    receiptTitle, subtitleFont, Brushes.Black,
                    x, y
                );

                y += 35;

                graphics.DrawLine(
                    Pens.Gray, x, y, x + lineWidth, y
                );

                y += 18;

                DrawPrintLine(
                    graphics, "Kode Transaksi",
                    data.LoanCode, normalFont, x, lineWidth, ref y);

                DrawPrintLine(
                    graphics, "Kode Anggota",
                    data.MemberCode, normalFont, x, lineWidth, ref y);

                DrawPrintLine(
                    graphics, "Nama Anggota",
                    data.MemberName, normalFont, x, lineWidth, ref y);

                DrawPrintLine(
                    graphics, "Nomor Telepon",
                    data.PhoneNumber, normalFont, x, lineWidth, ref y);

                y += 8;

                graphics.DrawString(
                    "INFORMASI BUKU",
                    boldFont,
                    Brushes.Black,
                    x, y
                );

                y += 25;

                DrawPrintLine(
                    graphics, "Kode Buku",
                    data.BookCode, normalFont, x, lineWidth, ref y);

                DrawPrintLine(
                    graphics, "Judul Buku",
                    data.BookTitle, normalFont, x, lineWidth, ref y);

                DrawPrintLine(
                    graphics, "Pengarang",
                    data.Author, normalFont, x, lineWidth, ref y);

                y += 8;

                graphics.DrawString(
                    "INFORMASI TRANSAKSI",
                    boldFont,
                    Brushes.Black,
                    x, y
                );

                y += 25;

                DrawPrintLine(
                    graphics, "Tanggal Pinjam",
                    data.LoanDate.ToString("dd-MM-yyyy"),
                    normalFont, x, lineWidth, ref y);

                DrawPrintLine(
                    graphics, "Batas Pengembalian",
                    data.DueDate.ToString("dd-MM-yyyy"),
                    normalFont, x, lineWidth, ref y);

                if (type == ReceiptType.Return)
                {
                    DrawPrintLine(
                        graphics, "Tanggal Kembali",
                        data.ReturnDate.Value.ToString("dd-MM-yyyy"),
                        normalFont, x, lineWidth, ref y);

                    DrawPrintLine(
                        graphics, "Hari Terlambat",
                        data.LateDays + " hari",
                        normalFont, x, lineWidth, ref y);

                    y += 8;

                    graphics.DrawString(
                        "RINCIAN DENDA",
                        boldFont,
                        Brushes.Black,
                        x, y
                    );

                    y += 25;

                    DrawPrintLine(
                        graphics, "Total Denda",
                        "Rp " + Money(data.FineAmount),
                        normalFont, x, lineWidth, ref y);

                    DrawPrintLine(
                        graphics, "Total Dibayar",
                        "Rp " + Money(data.TotalPaid),
                        normalFont, x, lineWidth, ref y);

                    DrawPrintLine(
                        graphics, "Sisa Denda",
                        "Rp " + Money(data.RemainingFine),
                        boldFont, x, lineWidth, ref y);
                }
                else
                {
                    DrawPrintLine(
                        graphics, "Status Peminjaman",
                        data.LoanStatus,
                        normalFont, x, lineWidth, ref y);
                }

                y += 15;

                graphics.DrawLine(
                    Pens.Gray, x, y, x + lineWidth, y
                );

                y += 12;

                graphics.DrawString(
                    "Terima kasih telah menggunakan layanan perpustakaan.",
                    smallFont,
                    Brushes.Gray,
                    x, y
                );
            }
        }

        private static void DrawPrintLine(
            Graphics graphics,
            string label,
            string value,
            Font font,
            float x,
            float width,
            ref float y)
        {
            RectangleF area = new RectangleF(
                x, y, width, 35
            );

            graphics.DrawString(
                label + ": " + value,
                font,
                Brushes.Black,
                area
            );

            y += 25;
        }

        // ==========================================
        // 7. FORMAT UANG
        // ==========================================

        private static string Money(decimal amount)
        {
            return amount.ToString(
                "N0",
                CultureInfo.GetCultureInfo("id-ID")
            );
        }
    }
}
