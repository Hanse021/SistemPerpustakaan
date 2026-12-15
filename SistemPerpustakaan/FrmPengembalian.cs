
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SistemPerpustakaan
{
    public partial class FrmPengembalian : Form
    {
        private DataGridView dgvLoans;
        private Label lblLoanInfo;
        private Label lblFinePreview;
        private Button btnReturn;
        private Button btnRefresh;

        private int? selectedLoanId = null;
        private decimal selectedFine = 0;
        private int selectedLateDays = 0;

        private const decimal FINE_PER_DAY = 1000m;

        public FrmPengembalian()
        {
            InitializeComponent();

            CreateInterface();
            LoadActiveLoans();
        }

        // ==========================================
        // 1. MEMBUAT INTERFACE
        // ==========================================

        private void CreateInterface()
        {
            this.Text = "Pengembalian Buku";
            this.ClientSize = new Size(1100, 680);
            this.MinimumSize = new Size(950, 580);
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
                new RowStyle(SizeType.Absolute, 115));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 65));

            this.Controls.Add(layout);

            // HEADER

            Panel header = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(35, 60, 90)
            };

            Label lblTitle = new Label
            {
                Text = "TRANSAKSI PENGEMBALIAN BUKU",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                Location = new Point(15, 15),
                AutoSize = true
            };

            header.Controls.Add(lblTitle);
            layout.Controls.Add(header, 0, 0);

            // INFORMASI PEMINJAMAN DAN DENDA

            Panel infoPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 247, 250)
            };

            lblLoanInfo = new Label
            {
                Text = "Pilih peminjaman yang ingin dikembalikan.",
                Location = new Point(15, 15),
                Size = new Size(550, 65),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            lblFinePreview = new Label
            {
                Text = "Estimasi Denda: Rp0",
                Location = new Point(600, 25),
                Size = new Size(400, 35),
                ForeColor = Color.DarkGreen,
                Font = new Font("Segoe UI", 13, FontStyle.Bold)
            };

            infoPanel.Controls.Add(lblLoanInfo);
            infoPanel.Controls.Add(lblFinePreview);

            layout.Controls.Add(infoPanel, 0, 1);

            // DATAGRIDVIEW

            dgvLoans = new DataGridView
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

            AddGridColumn("LoanId", "LoanId", 0, true);
            AddGridColumn("LoanCode", "Kode Pinjam", 18);
            AddGridColumn("MemberName", "Nama Anggota", 22);
            AddGridColumn("BookTitle", "Judul Buku", 25);
            AddGridColumn("LoanDate", "Tanggal Pinjam", 17, false, "dd-MM-yyyy");
            AddGridColumn("DueDate", "Batas Kembali", 18, false, "dd-MM-yyyy");

            layout.Controls.Add(dgvLoans, 0, 2);

            // PANEL TOMBOL

            Panel buttonPanel = new Panel
            {
                Dock = DockStyle.Fill
            };

            btnReturn = CreateButton(
                "Proses Pengembalian",
                15, 10, 190,
                Color.SeaGreen
            );

            btnRefresh = CreateButton(
                "Refresh",
                220, 10, 130,
                Color.DimGray
            );

            buttonPanel.Controls.Add(btnReturn);
            buttonPanel.Controls.Add(btnRefresh);

            layout.Controls.Add(buttonPanel, 0, 3);

            // EVENT

            dgvLoans.SelectionChanged += dgvLoans_SelectionChanged;
            btnReturn.Click += btnReturn_Click;
            btnRefresh.Click += btnRefresh_Click;

            btnReturn.Enabled = false;
        }

        // ==========================================
        // 2. HELPER KOMPONEN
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

            dgvLoans.Columns.Add(column);
        }

        // ==========================================
        // 3. LOAD PEMINJAMAN AKTIF
        // ==========================================

        private void LoadActiveLoans()
        {
            selectedLoanId = null;
            selectedFine = 0;
            selectedLateDays = 0;

            btnReturn.Enabled = false;

            lblLoanInfo.Text =
                "Pilih peminjaman yang ingin dikembalikan.";

            lblFinePreview.Text = "Estimasi Denda: Rp0";
            lblFinePreview.ForeColor = Color.DarkGreen;

            string query = @"
                SELECT
                    l.LoanId,
                    l.LoanCode,
                    m.FullName AS MemberName,
                    b.Title AS BookTitle,
                    l.LoanDate,
                    l.DueDate

                FROM dbo.Loans l

                INNER JOIN dbo.Members m
                    ON m.MemberId = l.MemberId

                INNER JOIN dbo.Books b
                    ON b.BookId = l.BookId

                WHERE l.LoanStatus = 'Borrowed'
                  AND l.ReturnDate IS NULL

                ORDER BY l.DueDate ASC;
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

                        dgvLoans.DataSource = dt;
                        dgvLoans.ClearSelection();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal memuat peminjaman:\n" + ex.Message
                );
            }
        }

        // ==========================================
        // 4. MEMILIH PEMINJAMAN
        // ==========================================

        private void dgvLoans_SelectionChanged(
            object sender,
            EventArgs e)
        {
            if (dgvLoans.CurrentRow == null ||
                dgvLoans.CurrentRow.IsNewRow ||
                !dgvLoans.CurrentRow.Selected)
            {
                return;
            }

            DataGridViewRow row = dgvLoans.CurrentRow;

            if (row.Cells["LoanId"].Value == null)
                return;

            selectedLoanId = Convert.ToInt32(
                row.Cells["LoanId"].Value
            );

            string loanCode = Convert.ToString(
                row.Cells["LoanCode"].Value
            );

            string memberName = Convert.ToString(
                row.Cells["MemberName"].Value
            );

            string bookTitle = Convert.ToString(
                row.Cells["BookTitle"].Value
            );

            DateTime dueDate = Convert.ToDateTime(
                row.Cells["DueDate"].Value
            ).Date;

            DateTime returnDate = DateTime.Today;

            // HITUNG KETERLAMBATAN

            selectedLateDays = Math.Max(
                0,
                (returnDate - dueDate).Days
            );

            // HITUNG DENDA

            selectedFine = selectedLateDays * FINE_PER_DAY;

            lblLoanInfo.Text =
                "Kode Pinjam: " + loanCode +
                "\nAnggota: " + memberName +
                "\nBuku: " + bookTitle;

            lblFinePreview.Text =
                "Estimasi Denda: Rp " +
                selectedFine.ToString("N0") +
                " (" + selectedLateDays + " hari terlambat)";

            lblFinePreview.ForeColor =
                selectedFine > 0
                ? Color.Firebrick
                : Color.DarkGreen;

            btnReturn.Enabled = true;
        }

        // ==========================================
        // 5. PROSES PENGEMBALIAN
        // ==========================================

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (!selectedLoanId.HasValue)
            {
                MessageBox.Show("Pilih peminjaman terlebih dahulu.");
                return;
            }

            int loanId = selectedLoanId.Value;

            DateTime returnDate = DateTime.Today;

            DialogResult result = MessageBox.Show(
                "Yakin ingin memproses pengembalian ini?\n\n" +
                "Hari terlambat: " + selectedLateDays +
                "\nDenda: Rp " + selectedFine.ToString("N0"),
                "Konfirmasi Pengembalian",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conn = Koneksi.GetConnection())
                {
                    conn.Open();

                    using (SqlTransaction transaction =
                        conn.BeginTransaction(IsolationLevel.Serializable))
                    {
                        try
                        {
                            // 1. AMBIL DATA PINJAMAN DAN KUNCI BARIS

                            string checkQuery = @"
                                SELECT
                                    BookId,
                                    DueDate
                                FROM dbo.Loans WITH (UPDLOCK, HOLDLOCK)
                                WHERE LoanId = @LoanId
                                  AND LoanStatus = 'Borrowed'
                                  AND ReturnDate IS NULL;
                            ";

                            int bookId;
                            DateTime dueDate;

                            using (SqlCommand cmd = new SqlCommand(
                                checkQuery, conn, transaction))
                            {
                                cmd.Parameters.Add(
                                    "@LoanId", SqlDbType.Int
                                ).Value = loanId;

                                using (SqlDataReader reader =
                                    cmd.ExecuteReader())
                                {
                                    if (!reader.Read())
                                    {
                                        throw new Exception(
                                            "Peminjaman sudah dikembalikan atau tidak ditemukan."
                                        );
                                    }

                                    bookId = Convert.ToInt32(
                                        reader["BookId"]
                                    );

                                    dueDate = Convert.ToDateTime(
                                        reader["DueDate"]
                                    ).Date;
                                }
                            }

                            // 2. HITUNG ULANG DENDA

                            int lateDays = Math.Max(
                                0,
                                (returnDate - dueDate).Days
                            );

                            decimal fineAmount =
                                lateDays * FINE_PER_DAY;

                            // 3. UPDATE STATUS PEMINJAMAN

                            string updateLoanQuery = @"
                                UPDATE dbo.Loans
                                SET
                                    ReturnDate = @ReturnDate,
                                    FineAmount = @FineAmount,
                                    LoanStatus = 'Returned'
                                WHERE LoanId = @LoanId
                                  AND LoanStatus = 'Borrowed'
                                  AND ReturnDate IS NULL;
                            ";

                            using (SqlCommand cmd = new SqlCommand(
                                updateLoanQuery, conn, transaction))
                            {
                                cmd.Parameters.Add(
                                    "@ReturnDate", SqlDbType.Date
                                ).Value = returnDate;

                                SqlParameter fineParameter =
                                    cmd.Parameters.Add(
                                        "@FineAmount",
                                        SqlDbType.Decimal
                                    );

                                fineParameter.Precision = 18;
                                fineParameter.Scale = 2;
                                fineParameter.Value = fineAmount;

                                cmd.Parameters.Add(
                                    "@LoanId", SqlDbType.Int
                                ).Value = loanId;

                                if (cmd.ExecuteNonQuery() != 1)
                                {
                                    throw new Exception(
                                        "Gagal memperbarui status peminjaman."
                                    );
                                }
                            }

                            // 4. KEMBALIKAN STOK BUKU

                            string updateStockQuery = @"
                                UPDATE dbo.Books
                                SET Stock = Stock + 1
                                WHERE BookId = @BookId;
                            ";

                            using (SqlCommand cmd = new SqlCommand(
                                updateStockQuery, conn, transaction))
                            {
                                cmd.Parameters.Add(
                                    "@BookId", SqlDbType.Int
                                ).Value = bookId;

                                if (cmd.ExecuteNonQuery() != 1)
                                {
                                    throw new Exception(
                                        "Gagal mengembalikan stok buku."
                                    );
                                }
                            }

                            // 5. COMMIT TRANSACTION

                            transaction.Commit();

                            // PERBARUI HASIL

                            selectedFine = fineAmount;
                            selectedLateDays = lateDays;
                        }
                        catch
                        {
                            try
                            {
                                transaction.Rollback();
                            }
                            catch
                            {
                                // Transaksi mungkin sudah selesai.
                            }

                            throw;
                        }
                    }
                }

                // 6. REFRESH TAMPILAN

                decimal finalFine = selectedFine;
                int finalLateDays = selectedLateDays;

                LoadActiveLoans();

                MessageBox.Show(
                    "Pengembalian berhasil!\n\n" +
                    "Hari terlambat: " + finalLateDays +
                    "\nTotal denda: Rp " + finalFine.ToString("N0") +
                    "\nStok buku berhasil dikembalikan.",
                    "Berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Pengembalian gagal:\n" + ex.Message,
                    "Kesalahan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==========================================
        // 6. REFRESH
        // ==========================================

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadActiveLoans();
        }
    }
}
