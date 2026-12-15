
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SistemPerpustakaan
{
    public partial class FrmPeminjaman : Form
    {
        private ComboBox cmbMember;
        private ComboBox cmbBook;

        private DataGridView dgvLoans;

        private Label lblLoanDate;
        private Label lblDueDate;

        private Button btnBorrow;
        private Button btnRefresh;

        public FrmPeminjaman()
        {
            InitializeComponent();

            CreateInterface();
            UpdateDateInfo();

            LoadMembers();
            LoadAvailableBooks();
            LoadLoans();
        }

        // ==========================================
        // 1. MEMBUAT INTERFACE
        // ==========================================

        private void CreateInterface()
        {
            this.Text = "Peminjaman Buku";
            this.ClientSize = new Size(1200, 720);
            this.MinimumSize = new Size(1000, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9);

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(15),
                BackColor = Color.White
            };

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 65));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 160));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            this.Controls.Add(layout);

            // HEADER

            Panel header = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(35, 60, 90)
            };

            Label lblTitle = new Label
            {
                Text = "TRANSAKSI PEMINJAMAN BUKU",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                Location = new Point(15, 15),
                AutoSize = true
            };

            header.Controls.Add(lblTitle);
            layout.Controls.Add(header, 0, 0);

            // PANEL INPUT

            Panel inputPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 247, 250)
            };

            AddComboField(
                inputPanel,
                "Pilih Anggota",
                15, 10, 320,
                out cmbMember
            );

            AddComboField(
                inputPanel,
                "Pilih Buku",
                370, 10, 390,
                out cmbBook
            );

            lblLoanDate = new Label
            {
                Location = new Point(15, 100),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            lblDueDate = new Label
            {
                Location = new Point(370, 100),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            btnBorrow = CreateButton(
                "Pinjam Buku",
                800, 35, 150,
                Color.SeaGreen
            );

            btnRefresh = CreateButton(
                "Refresh",
                970, 35, 130,
                Color.DimGray
            );

            inputPanel.Controls.AddRange(new Control[]
            {
                lblLoanDate,
                lblDueDate,
                btnBorrow,
                btnRefresh
            });

            layout.Controls.Add(inputPanel, 0, 1);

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

            AddGridColumn("LoanCode", "Kode Pinjam", 14);
            AddGridColumn("MemberName", "Nama Anggota", 18);
            AddGridColumn("BookTitle", "Judul Buku", 23);
            AddGridColumn("LoanDate", "Tanggal Pinjam", 13, "dd-MM-yyyy");
            AddGridColumn("DueDate", "Batas Kembali", 13, "dd-MM-yyyy");
            AddGridColumn("ReturnDate", "Tanggal Kembali", 13, "dd-MM-yyyy");
            AddGridColumn("FineAmount", "Denda", 12, "N2");
            AddGridColumn("LoanStatus", "Status", 12);

            layout.Controls.Add(dgvLoans, 0, 2);

            // EVENT

            btnBorrow.Click += btnBorrow_Click;
            btnRefresh.Click += btnRefresh_Click;
        }

        // ==========================================
        // 2. HELPER KOMPONEN
        // ==========================================

        private void AddComboField(
            Panel panel,
            string label,
            int x,
            int y,
            int width,
            out ComboBox combo)
        {
            Label lbl = new Label
            {
                Text = label,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            combo = new ComboBox
            {
                Location = new Point(x, y + 25),
                Size = new Size(width, 30),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            panel.Controls.Add(lbl);
            panel.Controls.Add(combo);
        }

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
                Size = new Size(width, 38),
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
            string format = null)
        {
            DataGridViewTextBoxColumn column =
                new DataGridViewTextBoxColumn
                {
                    Name = name,
                    HeaderText = header,
                    DataPropertyName = name,
                    FillWeight = weight
                };

            if (!string.IsNullOrEmpty(format))
            {
                column.DefaultCellStyle.Format = format;
            }

            dgvLoans.Columns.Add(column);
        }

        // ==========================================
        // 3. INFORMASI TANGGAL OTOMATIS
        // ==========================================

        private void UpdateDateInfo()
        {
            DateTime loanDate = DateTime.Today;
            DateTime dueDate = loanDate.AddDays(7);

            lblLoanDate.Text =
                "Tanggal Pinjam: " + loanDate.ToString("dd-MM-yyyy");

            lblDueDate.Text =
                "Batas Pengembalian: " + dueDate.ToString("dd-MM-yyyy");
        }

        // ==========================================
        // 4. LOAD DATA ANGGOTA
        // ==========================================

        private void LoadMembers()
        {
            string query = @"
                SELECT
                    MemberId,
                    MemberCode + ' - ' + FullName AS DisplayName
                FROM dbo.Members
                WHERE IsActive = 1
                ORDER BY FullName;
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

                        cmbMember.DataSource = dt;
                        cmbMember.DisplayMember = "DisplayName";
                        cmbMember.ValueMember = "MemberId";
                        cmbMember.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal memuat anggota:\n" + ex.Message
                );
            }
        }

        // ==========================================
        // 5. LOAD BUKU YANG MEMILIKI STOK
        // ==========================================

        private void LoadAvailableBooks()
        {
            string query = @"
                SELECT
                    BookId,
                    BookCode + ' - ' + Title
                    + ' (Stok: ' + CAST(Stock AS VARCHAR(10)) + ')'
                    AS DisplayName
                FROM dbo.Books
                WHERE IsActive = 1
                  AND Stock > 0
                ORDER BY Title;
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

                        cmbBook.DataSource = dt;
                        cmbBook.DisplayMember = "DisplayName";
                        cmbBook.ValueMember = "BookId";
                        cmbBook.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal memuat buku:\n" + ex.Message
                );
            }
        }

        // ==========================================
        // 6. LOAD RIWAYAT PEMINJAMAN
        // ==========================================

        private void LoadLoans()
        {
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
                    l.LoanStatus

                FROM dbo.Loans l

                INNER JOIN dbo.Members m
                    ON m.MemberId = l.MemberId

                INNER JOIN dbo.Books b
                    ON b.BookId = l.BookId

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

                        dgvLoans.DataSource = dt;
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
        // 7. PROSES PEMINJAMAN
        // ==========================================

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            if (cmbMember.SelectedIndex < 0)
            {
                MessageBox.Show("Silakan pilih anggota.");
                return;
            }

            if (cmbBook.SelectedIndex < 0)
            {
                MessageBox.Show("Silakan pilih buku.");
                return;
            }

            int memberId = Convert.ToInt32(cmbMember.SelectedValue);
            int bookId = Convert.ToInt32(cmbBook.SelectedValue);

            DateTime loanDate = DateTime.Today;
            DateTime dueDate = loanDate.AddDays(7);

            string loanCode =
                "LN-" +
                Guid.NewGuid().ToString("N").Substring(0, 12).ToUpperInvariant();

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
                            // MEMERIKSA ANGGOTA

                            string checkMemberQuery = @"
                                SELECT COUNT(*)
                                FROM dbo.Members WITH (UPDLOCK, HOLDLOCK)
                                WHERE MemberId = @MemberId
                                  AND IsActive = 1;
                            ";

                            using (SqlCommand cmd = new SqlCommand(
                                checkMemberQuery, conn, transaction))
                            {
                                cmd.Parameters.Add("@MemberId", SqlDbType.Int)
                                    .Value = memberId;

                                int memberExists = Convert.ToInt32(
                                    cmd.ExecuteScalar()
                                );

                                if (memberExists != 1)
                                {
                                    throw new InvalidOperationException(
                                        "Anggota tidak ditemukan atau tidak aktif."
                                    );
                                }
                            }

                            // MEMERIKSA TANGGUNGAN AKTIF

                            string checkLoanQuery = @"
                                SELECT COUNT(*)
                                FROM dbo.Loans WITH (UPDLOCK, HOLDLOCK)
                                WHERE MemberId = @MemberId
                                  AND LoanStatus = 'Borrowed';
                            ";

                            using (SqlCommand cmd = new SqlCommand(
                                checkLoanQuery, conn, transaction))
                            {
                                cmd.Parameters.Add("@MemberId", SqlDbType.Int)
                                    .Value = memberId;

                                int activeLoans = Convert.ToInt32(
                                    cmd.ExecuteScalar()
                                );

                                if (activeLoans > 0)
                                {
                                    throw new InvalidOperationException(
                                        "Anggota masih memiliki buku yang belum dikembalikan."
                                    );
                                }
                            }

                            // MENGURANGI STOK BUKU

                            string updateStockQuery = @"
                                UPDATE dbo.Books
                                SET Stock = Stock - 1
                                WHERE BookId = @BookId
                                  AND IsActive = 1
                                  AND Stock > 0;
                            ";

                            using (SqlCommand cmd = new SqlCommand(
                                updateStockQuery, conn, transaction))
                            {
                                cmd.Parameters.Add("@BookId", SqlDbType.Int)
                                    .Value = bookId;

                                int affectedRows = cmd.ExecuteNonQuery();

                                if (affectedRows != 1)
                                {
                                    throw new InvalidOperationException(
                                        "Buku tidak tersedia atau stok habis."
                                    );
                                }
                            }

                            // MENYIMPAN DATA PEMINJAMAN

                            string insertLoanQuery = @"
                                INSERT INTO dbo.Loans
                                (
                                    LoanCode,
                                    MemberId,
                                    BookId,
                                    LoanDate,
                                    DueDate,
                                    FineAmount,
                                    LoanStatus
                                )
                                VALUES
                                (
                                    @LoanCode,
                                    @MemberId,
                                    @BookId,
                                    @LoanDate,
                                    @DueDate,
                                    0,
                                    'Borrowed'
                                );
                            ";

                            using (SqlCommand cmd = new SqlCommand(
                                insertLoanQuery, conn, transaction))
                            {
                                cmd.Parameters.Add(
                                    "@LoanCode", SqlDbType.VarChar, 30
                                ).Value = loanCode;

                                cmd.Parameters.Add(
                                    "@MemberId", SqlDbType.Int
                                ).Value = memberId;

                                cmd.Parameters.Add(
                                    "@BookId", SqlDbType.Int
                                ).Value = bookId;

                                cmd.Parameters.Add(
                                    "@LoanDate", SqlDbType.Date
                                ).Value = loanDate;

                                cmd.Parameters.Add(
                                    "@DueDate", SqlDbType.Date
                                ).Value = dueDate;

                                cmd.ExecuteNonQuery();
                            }

                            // MENYIMPAN TRANSAKSI

                            transaction.Commit();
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

                // MEMPERBARUI TAMPILAN

                LoadAvailableBooks();
                LoadLoans();

                MessageBox.Show(
                    "Peminjaman berhasil!\n\n" +
                    "Kode: " + loanCode +
                    "\nTanggal Pinjam: " + loanDate.ToString("dd-MM-yyyy") +
                    "\nBatas Kembali: " + dueDate.ToString("dd-MM-yyyy"),
                    "Peminjaman Berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    MessageBox.Show(
                        "Anggota sudah memiliki pinjaman aktif."
                    );
                }
                else
                {
                    MessageBox.Show(
                        "Kesalahan database:\n" + ex.Message
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Peminjaman gagal:\n" + ex.Message
                );
            }
        }

        // ==========================================
        // 8. REFRESH DATA
        // ==========================================

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            UpdateDateInfo();
            LoadMembers();
            LoadAvailableBooks();
            LoadLoans();
        }
    }
}
