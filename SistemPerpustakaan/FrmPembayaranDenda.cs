
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SistemPerpustakaan
{
    public partial class FrmPembayaranDenda : Form
    {
        private DataGridView dgvFines;
        private NumericUpDown nudAmount;
        private ComboBox cmbPaymentMethod;
        private Label lblLoanInfo;
        private Label lblRemaining;

        private Button btnPay;
        private Button btnRefresh;

        private int? selectedLoanId = null;
        private decimal remainingAmount = 0;

        public FrmPembayaranDenda()
        {
            InitializeComponent();

            CreateInterface();
            LoadOutstandingFines();
        }

        // ==========================================
        // 1. MEMBUAT INTERFACE
        // ==========================================

        private void CreateInterface()
        {
            this.Text = "Pembayaran Denda";
            this.ClientSize = new Size(1150, 700);
            this.MinimumSize = new Size(950, 600);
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

            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 150));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));

            this.Controls.Add(layout);

            // HEADER

            Panel header = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(35, 60, 90)
            };

            Label lblTitle = new Label
            {
                Text = "PEMBAYARAN DENDA PERPUSTAKAAN",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                Location = new Point(15, 15),
                AutoSize = true
            };

            header.Controls.Add(lblTitle);
            layout.Controls.Add(header, 0, 0);

            // PANEL INFORMASI

            Panel infoPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 247, 250)
            };

            lblLoanInfo = new Label
            {
                Text = "Pilih transaksi denda yang ingin dibayar.",
                Location = new Point(15, 12),
                Size = new Size(450, 55),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            lblRemaining = new Label
            {
                Text = "Sisa Denda: Rp0",
                Location = new Point(500, 15),
                Size = new Size(300, 30),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.Firebrick
            };

            Label lblAmount = new Label
            {
                Text = "Jumlah Pembayaran",
                Location = new Point(15, 85),
                AutoSize = true
            };

            nudAmount = new NumericUpDown
            {
                Location = new Point(15, 108),
                Size = new Size(190, 28),
                DecimalPlaces = 2,
                Minimum = 0,
                Maximum = 9999999999999999.99m,
                ThousandsSeparator = true,
                Increment = 1000
            };

            Label lblMethod = new Label
            {
                Text = "Metode Pembayaran",
                Location = new Point(235, 85),
                AutoSize = true
            };

            cmbPaymentMethod = new ComboBox
            {
                Location = new Point(235, 108),
                Size = new Size(180, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbPaymentMethod.Items.AddRange(new object[]
            {
                "Cash",
                "Transfer",
                "QRIS"
            });

            cmbPaymentMethod.SelectedIndex = 0;

            infoPanel.Controls.AddRange(new Control[]
            {
                lblLoanInfo,
                lblRemaining,
                lblAmount,
                nudAmount,
                lblMethod,
                cmbPaymentMethod
            });

            layout.Controls.Add(infoPanel, 0, 1);

            // DATAGRIDVIEW

            dgvFines = new DataGridView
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
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            AddGridColumn("LoanId", "LoanId", 0, true);
            AddGridColumn("LoanCode", "Kode Pinjam", 15);
            AddGridColumn("MemberName", "Nama Anggota", 20);
            AddGridColumn("BookTitle", "Judul Buku", 22);
            AddGridColumn("FineAmount", "Total Denda", 14, false, "N2");
            AddGridColumn("TotalPaid", "Sudah Dibayar", 14, false, "N2");
            AddGridColumn("Remaining", "Sisa Denda", 15, false, "N2");

            layout.Controls.Add(dgvFines, 0, 2);

            // PANEL TOMBOL

            Panel buttonPanel = new Panel
            {
                Dock = DockStyle.Fill
            };

            btnPay = CreateButton(
                "Bayar Denda",
                15, 8, 170,
                Color.SeaGreen
            );

            btnRefresh = CreateButton(
                "Refresh",
                205, 8, 130,
                Color.DimGray
            );

            buttonPanel.Controls.Add(btnPay);
            buttonPanel.Controls.Add(btnRefresh);

            layout.Controls.Add(buttonPanel, 0, 3);

            // EVENT

            dgvFines.CellClick += dgvFines_CellClick;
            btnPay.Click += btnPay_Click;
            btnRefresh.Click += btnRefresh_Click;

            btnPay.Enabled = false;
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
                column.DefaultCellStyle.Format = format;

            dgvFines.Columns.Add(column);
        }

        // ==========================================
        // 3. LOAD DENDA YANG BELUM LUNAS
        // ==========================================

        private void LoadOutstandingFines()
        {
            selectedLoanId = null;
            remainingAmount = 0;

            btnPay.Enabled = false;
            nudAmount.Value = 0;

            lblLoanInfo.Text =
                "Pilih transaksi denda yang ingin dibayar.";

            lblRemaining.Text = "Sisa Denda: Rp0";

            string query = @"
                SELECT
                    l.LoanId,
                    l.LoanCode,
                    m.FullName AS MemberName,
                    b.Title AS BookTitle,
                    l.FineAmount,

                    ISNULL(
                        SUM(fp.AmountPaid),
                        CONVERT(DECIMAL(18,2), 0)
                    ) AS TotalPaid,

                    l.FineAmount - ISNULL(
                        SUM(fp.AmountPaid),
                        CONVERT(DECIMAL(18,2), 0)
                    ) AS Remaining

                FROM dbo.Loans l

                INNER JOIN dbo.Members m
                    ON m.MemberId = l.MemberId

                INNER JOIN dbo.Books b
                    ON b.BookId = l.BookId

                LEFT JOIN dbo.FinePayments fp
                    ON fp.LoanId = l.LoanId

                WHERE l.LoanStatus = 'Returned'
                  AND l.FineAmount > 0

                GROUP BY
                    l.LoanId,
                    l.LoanCode,
                    m.FullName,
                    b.Title,
                    l.FineAmount

                HAVING l.FineAmount - ISNULL(
                    SUM(fp.AmountPaid),
                    CONVERT(DECIMAL(18,2), 0)
                ) > 0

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

                        dgvFines.DataSource = dt;
                        dgvFines.ClearSelection();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal memuat data denda:\n" + ex.Message
                );
            }
        }

        // ==========================================
        // 4. MEMILIH DENDA
        // ==========================================

        private void dgvFines_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvFines.Rows[e.RowIndex];

            selectedLoanId = Convert.ToInt32(
                row.Cells["LoanId"].Value
            );

            string loanCode = Convert.ToString(
                row.Cells["LoanCode"].Value
            );

            string memberName = Convert.ToString(
                row.Cells["MemberName"].Value
            );

            remainingAmount = Convert.ToDecimal(
                row.Cells["Remaining"].Value
            );

            lblLoanInfo.Text =
                "Kode Pinjam: " + loanCode +
                "\nNama Anggota: " + memberName;

            lblRemaining.Text =
                "Sisa Denda: Rp " +
                remainingAmount.ToString("N2");

            nudAmount.Minimum = 0.01m;
            nudAmount.Maximum = remainingAmount;
            nudAmount.Value = remainingAmount;

            btnPay.Enabled = true;
        }

        // ==========================================
        // 5. PROSES PEMBAYARAN DENDA
        // ==========================================

        private void btnPay_Click(object sender, EventArgs e)
        {
            if (!selectedLoanId.HasValue)
            {
                MessageBox.Show("Pilih transaksi denda terlebih dahulu.");
                return;
            }

            decimal paymentAmount = nudAmount.Value;

            if (paymentAmount <= 0)
            {
                MessageBox.Show("Jumlah pembayaran harus lebih dari nol.");
                return;
            }

            if (string.IsNullOrEmpty(cmbPaymentMethod.Text))
            {
                MessageBox.Show("Pilih metode pembayaran.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Konfirmasi pembayaran denda:\n\n" +
                "Jumlah: Rp " + paymentAmount.ToString("N2") +
                "\nMetode: " + cmbPaymentMethod.Text,
                "Konfirmasi Pembayaran",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            int loanId = selectedLoanId.Value;
            string paymentMethod = cmbPaymentMethod.Text;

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
                            // PERIKSA DENDA DAN TOTAL PEMBAYARAN

                            string checkQuery = @"
                                SELECT
                                    l.FineAmount,
                                    l.LoanStatus,
                                    ISNULL(
                                        SUM(fp.AmountPaid),
                                        CONVERT(DECIMAL(18,2), 0)
                                    ) AS TotalPaid

                                FROM dbo.Loans l WITH (UPDLOCK, HOLDLOCK)

                                LEFT JOIN dbo.FinePayments fp
                                    ON fp.LoanId = l.LoanId

                                WHERE l.LoanId = @LoanId

                                GROUP BY
                                    l.FineAmount,
                                    l.LoanStatus;
                            ";

                            decimal fineAmount;
                            decimal totalPaid;

                            using (SqlCommand cmd = new SqlCommand(
                                checkQuery, conn, transaction))
                            {
                                cmd.Parameters.Add(
                                    "@LoanId", SqlDbType.Int
                                ).Value = loanId;

                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read())
                                    {
                                        throw new Exception(
                                            "Data peminjaman tidak ditemukan."
                                        );
                                    }

                                    if (Convert.ToString(
                                        reader["LoanStatus"]) != "Returned")
                                    {
                                        throw new Exception(
                                            "Buku belum dikembalikan."
                                        );
                                    }

                                    fineAmount = Convert.ToDecimal(
                                        reader["FineAmount"]
                                    );

                                    totalPaid = Convert.ToDecimal(
                                        reader["TotalPaid"]
                                    );
                                }
                            }

                            // HITUNG SISA DENDA TERKINI

                            decimal currentRemaining =
                                fineAmount - totalPaid;

                            if (currentRemaining <= 0)
                            {
                                throw new Exception(
                                    "Denda sudah lunas."
                                );
                            }

                            if (paymentAmount > currentRemaining)
                            {
                                throw new Exception(
                                    "Pembayaran melebihi sisa denda. " +
                                    "Sisa saat ini: Rp " +
                                    currentRemaining.ToString("N2")
                                );
                            }

                            // SIMPAN PEMBAYARAN

                            string insertQuery = @"
                                INSERT INTO dbo.FinePayments
                                (
                                    LoanId,
                                    AmountPaid,
                                    PaymentMethod
                                )
                                VALUES
                                (
                                    @LoanId,
                                    @AmountPaid,
                                    @PaymentMethod
                                );
                            ";

                            using (SqlCommand cmd = new SqlCommand(
                                insertQuery, conn, transaction))
                            {
                                cmd.Parameters.Add(
                                    "@LoanId", SqlDbType.Int
                                ).Value = loanId;

                                SqlParameter amountParameter =
                                    cmd.Parameters.Add(
                                        "@AmountPaid",
                                        SqlDbType.Decimal
                                    );

                                amountParameter.Precision = 18;
                                amountParameter.Scale = 2;
                                amountParameter.Value = paymentAmount;

                                cmd.Parameters.Add(
                                    "@PaymentMethod",
                                    SqlDbType.VarChar,
                                    20
                                ).Value = paymentMethod;

                                cmd.ExecuteNonQuery();
                            }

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

                decimal newRemaining =
                    remainingAmount - paymentAmount;

                LoadOutstandingFines();

                MessageBox.Show(
                    "Pembayaran berhasil!\n\n" +
                    "Jumlah dibayar: Rp " +
                    paymentAmount.ToString("N2") +
                    "\nSisa denda: Rp " +
                    newRemaining.ToString("N2"),
                    "Pembayaran Berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                LoadOutstandingFines();

                MessageBox.Show(
                    "Pembayaran gagal:\n" + ex.Message,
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
            LoadOutstandingFines();
        }
    }
}
