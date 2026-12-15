
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SistemPerpustakaan
{
    public partial class FrmBuktiTransaksi : Form
    {
        // ==========================================
        // 1. DEKLARASI KOMPONEN
        // ==========================================

        private DataGridView dgvTransactions;
        private ComboBox cmbReceiptType;

        private Button btnPreview;
        private Button btnSavePdf;
        private Button btnRefresh;

        private int? selectedLoanId = null;
        private string selectedLoanCode = "";
        private string selectedLoanStatus = "";

        // ==========================================
        // 2. CONSTRUCTOR
        // ==========================================

        public FrmBuktiTransaksi()
        {
            InitializeComponent();

            CreateInterface();
            LoadTransactions();
        }

        // ==========================================
        // 3. MEMBUAT INTERFACE
        // ==========================================

        private void CreateInterface()
        {
            this.Text = "Bukti Transaksi Perpustakaan";
            this.ClientSize = new Size(1250, 720);
            this.MinimumSize = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9);

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(15),
                BackColor = Color.White
            };

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 65));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 85));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 60));

            this.Controls.Add(layout);

            // HEADER

            Panel header = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(35, 60, 90)
            };

            Label lblTitle = new Label
            {
                Text = "BUKTI TRANSAKSI PERPUSTAKAAN",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                Location = new Point(15, 15),
                AutoSize = true
            };

            header.Controls.Add(lblTitle);
            layout.Controls.Add(header, 0, 0);

            // PILIH JENIS BUKTI

            Panel filterPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 247, 250)
            };

            Label lblType = new Label
            {
                Text = "Jenis Bukti:",
                Location = new Point(15, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            cmbReceiptType = new ComboBox
            {
                Location = new Point(110, 15),
                Size = new Size(230, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbReceiptType.Items.AddRange(new object[]
            {
                "Bukti Peminjaman",
                "Bukti Pengembalian"
            });

            cmbReceiptType.SelectedIndex = 0;

            btnRefresh = CreateButton(
                "Refresh",
                365, 12, 120,
                Color.DimGray
            );

            filterPanel.Controls.AddRange(new Control[]
            {
                lblType,
                cmbReceiptType,
                btnRefresh
            });

            layout.Controls.Add(filterPanel, 0, 1);

            // DATAGRIDVIEW

            dgvTransactions = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill
            };

            AddGridColumn("LoanId", "LoanId", 1, true);
            AddGridColumn("LoanCode", "Kode Pinjam", 14);
            AddGridColumn("MemberName", "Nama Anggota", 18);
            AddGridColumn("BookTitle", "Judul Buku", 22);
            AddGridColumn("LoanDate", "Tanggal Pinjam", 12, false, "dd-MM-yyyy");
            AddGridColumn("DueDate", "Batas Kembali", 12, false, "dd-MM-yyyy");
            AddGridColumn("ReturnDate", "Tanggal Kembali", 12, false, "dd-MM-yyyy");
            AddGridColumn("FineAmount", "Denda", 12, false, "N0");
            AddGridColumn("LoanStatus", "Status", 10);

            layout.Controls.Add(dgvTransactions, 0, 2);

            // TOMBOL

            Panel buttonPanel = new Panel
            {
                Dock = DockStyle.Fill
            };

            btnPreview = CreateButton(
                "Print Preview",
                15, 8, 160,
                Color.RoyalBlue
            );

            btnSavePdf = CreateButton(
                "Simpan PDF",
                190, 8, 150,
                Color.SeaGreen
            );

            buttonPanel.Controls.AddRange(new Control[]
            {
                btnPreview,
                btnSavePdf
            });

            layout.Controls.Add(buttonPanel, 0, 3);

            // EVENT

            dgvTransactions.CellClick += dgvTransactions_CellClick;

            cmbReceiptType.SelectedIndexChanged +=
                (sender, e) => UpdateActionButtons();

            btnRefresh.Click += btnRefresh_Click;
            btnPreview.Click += btnPreview_Click;
            btnSavePdf.Click += btnSavePdf_Click;

            UpdateActionButtons();
        }

        // ==========================================
        // 4. HELPER BUTTON
        // ==========================================

        private Button CreateButton(
            string text,
            int x,
            int y,
            int width,
            Color color)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 40),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        // ==========================================
        // 5. HELPER DATAGRIDVIEW
        // ==========================================

        private void AddGridColumn(
            string name,
            string header,
            float weight,
            bool hidden = false,
            string format = null)
        {
            DataGridViewTextBoxColumn column =
                new DataGridViewTextBoxColumn
                {
                    Name = name,
                    HeaderText = header,
                    DataPropertyName = name,
                    FillWeight = weight,
                    Visible = !hidden
                };

            if (!string.IsNullOrEmpty(format))
            {
                column.DefaultCellStyle.Format = format;
            }

            dgvTransactions.Columns.Add(column);
        }

        // ==========================================
        // 6. LOAD DATA TRANSAKSI
        // ==========================================

        private void LoadTransactions()
        {
            selectedLoanId = null;
            selectedLoanCode = "";
            selectedLoanStatus = "";

            UpdateActionButtons();

            string query = @"
                SELECT
                    l.LoanId,
                    l.LoanCode,
                    m.FullName AS MemberName,
                    b.Title AS BookTitle,
                    l.LoanDate,
                    l.DueDate,
                    l.ReturnDate,
                    l.FineAmount,
                    l.LoanStatus,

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

                GROUP BY
                    l.LoanId,
                    l.LoanCode,
                    m.FullName,
                    b.Title,
                    l.LoanDate,
                    l.DueDate,
                    l.ReturnDate,
                    l.FineAmount,
                    l.LoanStatus

                ORDER BY l.LoanId DESC;
            ";

            try
            {
                using (SqlConnection conn = Koneksi.GetConnection())
                {
                    conn.Open();

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();

                        adapter.Fill(dt);

                        dgvTransactions.DataSource = dt;
                        dgvTransactions.ClearSelection();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal memuat transaksi:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==========================================
        // 7. MEMILIH TRANSAKSI
        // ==========================================

        private void dgvTransactions_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvTransactions.Rows[e.RowIndex];

            selectedLoanId = Convert.ToInt32(
                row.Cells["LoanId"].Value
            );

            selectedLoanCode = Convert.ToString(
                row.Cells["LoanCode"].Value
            );

            selectedLoanStatus = Convert.ToString(
                row.Cells["LoanStatus"].Value
            );

            UpdateActionButtons();
        }

        // ==========================================
        // 8. MENENTUKAN JENIS BUKTI
        // ==========================================

        private ReceiptType GetReceiptType()
        {
            return cmbReceiptType.SelectedIndex == 0
                ? ReceiptType.Loan
                : ReceiptType.Return;
        }

        // ==========================================
        // 9. VALIDASI TOMBOL
        // ==========================================

        private void UpdateActionButtons()
        {
            bool canPrint = selectedLoanId.HasValue;

            if (canPrint &&
                cmbReceiptType.SelectedIndex == 1 &&
                selectedLoanStatus != "Returned")
            {
                canPrint = false;
            }

            btnPreview.Enabled = canPrint;
            btnSavePdf.Enabled = canPrint;
        }

        // ==========================================
        // 10. PRINT PREVIEW
        // ==========================================

        private void btnPreview_Click(object sender, EventArgs e)
        {
            if (!selectedLoanId.HasValue)
                return;

            try
            {
                StrukService.ShowPrintPreview(
                    selectedLoanId.Value,
                    GetReceiptType(),
                    this
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal membuka Print Preview:\n" + ex.Message,
                    "Kesalahan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==========================================
        // 11. SIMPAN PDF
        // ==========================================

        private void btnSavePdf_Click(object sender, EventArgs e)
        {
            if (!selectedLoanId.HasValue)
                return;

            ReceiptType type = GetReceiptType();

            string prefix = type == ReceiptType.Loan
                ? "Bukti_Peminjaman_"
                : "Bukti_Pengembalian_";

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Simpan Bukti Transaksi";
                dialog.Filter = "PDF File (*.pdf)|*.pdf";

                dialog.FileName =
                    prefix + selectedLoanCode + ".pdf";

                dialog.DefaultExt = "pdf";
                dialog.AddExtension = true;

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    StrukService.GeneratePdf(
                        selectedLoanId.Value,
                        type,
                        dialog.FileName
                    );

                    MessageBox.Show(
                        "PDF berhasil dibuat!\n\n" +
                        dialog.FileName,
                        "Berhasil",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Gagal membuat PDF:\n" + ex.Message,
                        "Kesalahan",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        // ==========================================
        // 12. REFRESH DATA
        // ==========================================

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadTransactions();
        }
    }
}
