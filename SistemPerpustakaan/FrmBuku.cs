
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SistemPerpustakaan
{
    public partial class FrmBuku : Form
    {
        // KOMPONEN FORM
        private TextBox txtBookCode;
        private TextBox txtTitle;
        private TextBox txtAuthor;
        private TextBox txtCategory;
        private TextBox txtStock;
        private TextBox txtSearch;

        private DataGridView dgvBooks;

        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnSearch;
        private Button btnRefresh;

        private int? selectedBookId = null;

        public FrmBuku()
        {
            InitializeComponent();

            CreateInterface();
            LoadBooks();
        }

        // ==========================================
        // 1. MEMBUAT TAMPILAN FORM
        // ==========================================

        private void CreateInterface()
        {
            this.Text = "Manajemen Buku";
            this.ClientSize = new Size(1200, 720);
            this.MinimumSize = new Size(1000, 650);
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
                new RowStyle(SizeType.Absolute, 145));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 60));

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
                Text = "MANAJEMEN DATA BUKU",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                Location = new Point(15, 15),
                AutoSize = true
            };

            header.Controls.Add(lblTitle);
            layout.Controls.Add(header, 0, 0);

            // FORM INPUT
            Panel inputPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 247, 250)
            };

            AddInputField(inputPanel, "Kode Buku", 15, 10, 170, out txtBookCode);
            AddInputField(inputPanel, "Judul Buku", 205, 10, 300, out txtTitle);
            AddInputField(inputPanel, "Pengarang", 525, 10, 220, out txtAuthor);
            AddInputField(inputPanel, "Kategori", 765, 10, 190, out txtCategory);
            AddInputField(inputPanel, "Stok", 975, 10, 100, out txtStock);

            btnAdd = CreateButton("Tambah", 15, 95, Color.SeaGreen);
            btnUpdate = CreateButton("Ubah", 155, 95, Color.RoyalBlue);
            btnDelete = CreateButton("Hapus", 295, 95, Color.Firebrick);
            btnClear = CreateButton("Bersihkan", 435, 95, Color.DimGray);

            inputPanel.Controls.AddRange(new Control[]
            {
                btnAdd,
                btnUpdate,
                btnDelete,
                btnClear
            });

            layout.Controls.Add(inputPanel, 0, 1);

            // PANEL PENCARIAN
            Panel searchPanel = new Panel
            {
                Dock = DockStyle.Fill
            };

            Label lblSearch = new Label
            {
                Text = "Cari buku:",
                Location = new Point(15, 17),
                AutoSize = true
            };

            txtSearch = new TextBox
            {
                Location = new Point(100, 12),
                Size = new Size(300, 30),
                Font = new Font("Segoe UI", 10)
            };

            btnSearch = CreateButton(
                "Cari", 415, 8, Color.DarkSlateBlue);

            btnRefresh = CreateButton(
                "Refresh", 550, 8, Color.Gray);

            searchPanel.Controls.AddRange(new Control[]
            {
                lblSearch,
                txtSearch,
                btnSearch,
                btnRefresh
            });

            layout.Controls.Add(searchPanel, 0, 2);

            // DATAGRIDVIEW
            dgvBooks = new DataGridView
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

            dgvBooks.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "BookId",
                DataPropertyName = "BookId",
                Visible = false
            });

            dgvBooks.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "BookCode",
                HeaderText = "Kode Buku",
                DataPropertyName = "BookCode",
                FillWeight = 15
            });

            dgvBooks.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Title",
                HeaderText = "Judul Buku",
                DataPropertyName = "Title",
                FillWeight = 30
            });

            dgvBooks.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Author",
                HeaderText = "Pengarang",
                DataPropertyName = "Author",
                FillWeight = 22
            });

            dgvBooks.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Category",
                HeaderText = "Kategori",
                DataPropertyName = "Category",
                FillWeight = 20
            });

            dgvBooks.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Stock",
                HeaderText = "Stok",
                DataPropertyName = "Stock",
                FillWeight = 10
            });

            layout.Controls.Add(dgvBooks, 0, 3);

            // EVENT BUTTON
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnSearch.Click += btnSearch_Click;
            btnRefresh.Click += btnRefresh_Click;

            dgvBooks.CellClick += dgvBooks_CellClick;

            txtSearch.KeyDown += (sender, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    LoadBooks(txtSearch.Text);
                    e.SuppressKeyPress = true;
                }
            };

            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
        }

        // ==========================================
        // 2. HELPER PEMBUAT KOMPONEN
        // ==========================================

        private void AddInputField(
            Panel panel,
            string label,
            int x,
            int y,
            int width,
            out TextBox textBox)
        {
            Label lbl = new Label
            {
                Text = label,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            textBox = new TextBox
            {
                Location = new Point(x, y + 25),
                Size = new Size(width, 30),
                Font = new Font("Segoe UI", 10)
            };

            panel.Controls.Add(lbl);
            panel.Controls.Add(textBox);
        }

        private Button CreateButton(
            string text,
            int x,
            int y,
            Color color)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(125, 35),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        // ==========================================
        // 3. LOAD DATA BUKU
        // ==========================================

        private void LoadBooks(string keyword = null)
        {
            string query = @"
                SELECT
                    BookId,
                    BookCode,
                    Title,
                    Author,
                    Category,
                    Stock
                FROM dbo.Books
                WHERE IsActive = 1
            ";

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query += @"
                    AND (
                        BookCode LIKE @Search
                        OR Title LIKE @Search
                    )
                ";
            }

            query += " ORDER BY BookId DESC;";

            try
            {
                using (SqlConnection conn = Koneksi.GetConnection())
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(keyword))
                        {
                            cmd.Parameters.Add(
                                "@Search",
                                SqlDbType.VarChar,
                                300
                            ).Value = "%" + keyword.Trim() + "%";
                        }

                        using (SqlDataAdapter adapter =
                            new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();

                            adapter.Fill(dt);

                            dgvBooks.DataSource = dt;
                            dgvBooks.ClearSelection();
                        }
                    }
                }

                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal memuat buku:\n" + ex.Message
                );
            }
        }

        // ==========================================
        // 4. VALIDASI INPUT
        // ==========================================

        private bool ValidateInput(out int stock)
        {
            stock = 0;

            if (string.IsNullOrWhiteSpace(txtBookCode.Text))
            {
                MessageBox.Show("Kode buku harus diisi.");
                txtBookCode.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Judul buku harus diisi.");
                txtTitle.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("Pengarang harus diisi.");
                txtAuthor.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCategory.Text))
            {
                MessageBox.Show("Kategori harus diisi.");
                txtCategory.Focus();
                return false;
            }

            if (!int.TryParse(txtStock.Text, out stock) || stock < 0)
            {
                MessageBox.Show(
                    "Stok harus berupa angka bulat dan tidak boleh negatif."
                );

                txtStock.Focus();
                return false;
            }

            return true;
        }

        // ==========================================
        // 5. TAMBAH BUKU
        // ==========================================

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int stock;

            if (!ValidateInput(out stock))
                return;

            string query = @"
                INSERT INTO dbo.Books
                (
                    BookCode,
                    Title,
                    Author,
                    Category,
                    Stock
                )
                VALUES
                (
                    @BookCode,
                    @Title,
                    @Author,
                    @Category,
                    @Stock
                );
            ";

            try
            {
                using (SqlConnection conn = Koneksi.GetConnection())
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add("@BookCode", SqlDbType.VarChar, 20)
                            .Value = txtBookCode.Text.Trim();

                        cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200)
                            .Value = txtTitle.Text.Trim();

                        cmd.Parameters.Add("@Author", SqlDbType.NVarChar, 150)
                            .Value = txtAuthor.Text.Trim();

                        cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 100)
                            .Value = txtCategory.Text.Trim();

                        cmd.Parameters.Add("@Stock", SqlDbType.Int)
                            .Value = stock;

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Buku berhasil ditambahkan.");

                LoadBooks();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    MessageBox.Show("Kode buku sudah digunakan.");
                }
                else
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menambahkan buku: " + ex.Message);
            }
        }

        // ==========================================
        // 6. PILIH DATA DARI DATAGRIDVIEW
        // ==========================================

        private void dgvBooks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvBooks.Rows[e.RowIndex];

            selectedBookId = Convert.ToInt32(
                row.Cells["BookId"].Value
            );

            txtBookCode.Text = Convert.ToString(
                row.Cells["BookCode"].Value
            );

            txtTitle.Text = Convert.ToString(
                row.Cells["Title"].Value
            );

            txtAuthor.Text = Convert.ToString(
                row.Cells["Author"].Value
            );

            txtCategory.Text = Convert.ToString(
                row.Cells["Category"].Value
            );

            txtStock.Text = Convert.ToString(
                row.Cells["Stock"].Value
            );

            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
        }

        // ==========================================
        // 7. UPDATE BUKU
        // ==========================================

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!selectedBookId.HasValue)
            {
                MessageBox.Show("Pilih buku yang ingin diubah.");
                return;
            }

            int stock;

            if (!ValidateInput(out stock))
                return;

            string query = @"
                UPDATE dbo.Books
                SET
                    BookCode = @BookCode,
                    Title = @Title,
                    Author = @Author,
                    Category = @Category,
                    Stock = @Stock
                WHERE BookId = @BookId
                  AND IsActive = 1;
            ";

            try
            {
                using (SqlConnection conn = Koneksi.GetConnection())
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add("@BookCode", SqlDbType.VarChar, 20)
                            .Value = txtBookCode.Text.Trim();

                        cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200)
                            .Value = txtTitle.Text.Trim();

                        cmd.Parameters.Add("@Author", SqlDbType.NVarChar, 150)
                            .Value = txtAuthor.Text.Trim();

                        cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 100)
                            .Value = txtCategory.Text.Trim();

                        cmd.Parameters.Add("@Stock", SqlDbType.Int)
                            .Value = stock;

                        cmd.Parameters.Add("@BookId", SqlDbType.Int)
                            .Value = selectedBookId.Value;

                        int affectedRows = cmd.ExecuteNonQuery();

                        if (affectedRows == 0)
                        {
                            MessageBox.Show("Data buku tidak ditemukan.");
                            return;
                        }
                    }
                }

                MessageBox.Show("Data buku berhasil diperbarui.");

                LoadBooks();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    MessageBox.Show("Kode buku sudah digunakan.");
                }
                else
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memperbarui buku: " + ex.Message);
            }
        }

        // ==========================================
        // 8. HAPUS BUKU (SOFT DELETE)
        // ==========================================

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!selectedBookId.HasValue)
            {
                MessageBox.Show("Pilih buku yang ingin dihapus.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Yakin ingin menghapus buku ini?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
                return;

            string query = @"
                UPDATE dbo.Books
                SET IsActive = 0
                WHERE BookId = @BookId
                  AND IsActive = 1
                  AND NOT EXISTS
                  (
                      SELECT 1
                      FROM dbo.Loans
                      WHERE Loans.BookId = Books.BookId
                        AND LoanStatus = 'Borrowed'
                  );
            ";

            try
            {
                using (SqlConnection conn = Koneksi.GetConnection())
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add("@BookId", SqlDbType.Int)
                            .Value = selectedBookId.Value;

                        int affectedRows = cmd.ExecuteNonQuery();

                        if (affectedRows == 0)
                        {
                            MessageBox.Show(
                                "Buku tidak ditemukan atau masih sedang dipinjam."
                            );

                            return;
                        }
                    }
                }

                MessageBox.Show("Buku berhasil dihapus.");

                LoadBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menghapus buku: " + ex.Message);
            }
        }

        // ==========================================
        // 9. CARI DAN REFRESH
        // ==========================================

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadBooks(txtSearch.Text);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadBooks();
        }

        // ==========================================
        // 10. BERSIHKAN INPUT
        // ==========================================

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void ClearInputs()
        {
            selectedBookId = null;

            txtBookCode.Clear();
            txtTitle.Clear();
            txtAuthor.Clear();
            txtCategory.Clear();
            txtStock.Clear();

            if (dgvBooks != null)
                dgvBooks.ClearSelection();

            if (btnUpdate != null)
                btnUpdate.Enabled = false;

            if (btnDelete != null)
                btnDelete.Enabled = false;

            txtBookCode.Focus();
        }
    }
}
