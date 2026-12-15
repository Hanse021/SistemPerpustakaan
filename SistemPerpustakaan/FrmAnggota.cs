
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SistemPerpustakaan
{
    public partial class FrmAnggota : Form
    {
        private TextBox txtMemberCode;
        private TextBox txtFullName;
        private TextBox txtPhone;
        private TextBox txtAddress;
        private TextBox txtSearch;

        private DataGridView dgvMembers;

        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnSearch;
        private Button btnRefresh;

        private int? selectedMemberId = null;

        public FrmAnggota()
        {
            InitializeComponent();

            CreateInterface();
            LoadMembers();
        }

        // ==========================================
        // 1. MEMBUAT TAMPILAN FORM
        // ==========================================

        private void CreateInterface()
        {
            this.Text = "Manajemen Anggota";
            this.ClientSize = new Size(1100, 680);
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

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 65));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 155));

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
                Text = "MANAJEMEN ANGGOTA PERPUSTAKAAN",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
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

            AddInputField(
                inputPanel, "Kode Anggota",
                15, 10, 190, out txtMemberCode);

            AddInputField(
                inputPanel, "Nama Lengkap",
                225, 10, 250, out txtFullName);

            AddInputField(
                inputPanel, "Nomor Telepon",
                495, 10, 200, out txtPhone);

            AddInputField(
                inputPanel, "Alamat",
                715, 10, 300, out txtAddress);

            txtMemberCode.MaxLength = 20;
            txtFullName.MaxLength = 100;
            txtPhone.MaxLength = 20;
            txtAddress.MaxLength = 250;

            btnAdd = CreateButton(
                "Tambah", 15, 95, Color.SeaGreen);

            btnUpdate = CreateButton(
                "Ubah", 155, 95, Color.RoyalBlue);

            btnDelete = CreateButton(
                "Nonaktifkan", 295, 95, Color.Firebrick);

            btnClear = CreateButton(
                "Bersihkan", 435, 95, Color.DimGray);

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
                Text = "Cari anggota:",
                Location = new Point(15, 17),
                AutoSize = true
            };

            txtSearch = new TextBox
            {
                Location = new Point(110, 12),
                Size = new Size(300, 30),
                Font = new Font("Segoe UI", 10)
            };

            btnSearch = CreateButton(
                "Cari", 425, 8, Color.DarkSlateBlue);

            btnRefresh = CreateButton(
                "Refresh", 565, 8, Color.Gray);

            searchPanel.Controls.AddRange(new Control[]
            {
                lblSearch,
                txtSearch,
                btnSearch,
                btnRefresh
            });

            layout.Controls.Add(searchPanel, 0, 2);

            // DATAGRIDVIEW

            dgvMembers = new DataGridView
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

            dgvMembers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MemberId",
                DataPropertyName = "MemberId",
                Visible = false
            });

            dgvMembers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MemberCode",
                HeaderText = "Kode Anggota",
                DataPropertyName = "MemberCode",
                FillWeight = 15
            });

            dgvMembers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FullName",
                HeaderText = "Nama Lengkap",
                DataPropertyName = "FullName",
                FillWeight = 25
            });

            dgvMembers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PhoneNumber",
                HeaderText = "Nomor Telepon",
                DataPropertyName = "PhoneNumber",
                FillWeight = 18
            });

            dgvMembers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Address",
                HeaderText = "Alamat",
                DataPropertyName = "Address",
                FillWeight = 25
            });

            dgvMembers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "JoinDate",
                HeaderText = "Tanggal Bergabung",
                DataPropertyName = "JoinDate",
                FillWeight = 17,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "dd-MM-yyyy"
                }
            });

            layout.Controls.Add(dgvMembers, 0, 3);

            // EVENT BUTTON

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnSearch.Click += btnSearch_Click;
            btnRefresh.Click += btnRefresh_Click;

            dgvMembers.CellClick += dgvMembers_CellClick;

            txtSearch.KeyDown += (sender, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    LoadMembers(txtSearch.Text);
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
        // 3. LOAD DATA ANGGOTA
        // ==========================================

        private void LoadMembers(string keyword = null)
        {
            string query = @"
                SELECT
                    MemberId,
                    MemberCode,
                    FullName,
                    PhoneNumber,
                    Address,
                    JoinDate
                FROM dbo.Members
                WHERE IsActive = 1
            ";

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query += @"
                    AND (
                        MemberCode LIKE @Search
                        OR FullName LIKE @Search
                        OR PhoneNumber LIKE @Search
                    )
                ";
            }

            query += " ORDER BY MemberId DESC;";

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
                                SqlDbType.NVarChar,
                                300
                            ).Value = "%" + keyword.Trim() + "%";
                        }

                        using (SqlDataAdapter adapter =
                            new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();

                            adapter.Fill(dt);

                            dgvMembers.DataSource = dt;
                            dgvMembers.ClearSelection();
                        }
                    }
                }

                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal memuat anggota:\n" + ex.Message
                );
            }
        }

        // ==========================================
        // 4. VALIDASI INPUT
        // ==========================================

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtMemberCode.Text))
            {
                MessageBox.Show("Kode anggota harus diisi.");
                txtMemberCode.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Nama anggota harus diisi.");
                txtFullName.Focus();
                return false;
            }

            return true;
        }

        // ==========================================
        // 5. TAMBAH ANGGOTA
        // ==========================================

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            string query = @"
                INSERT INTO dbo.Members
                (
                    MemberCode,
                    FullName,
                    PhoneNumber,
                    Address
                )
                VALUES
                (
                    @MemberCode,
                    @FullName,
                    @PhoneNumber,
                    @Address
                );
            ";

            try
            {
                using (SqlConnection conn = Koneksi.GetConnection())
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add(
                            "@MemberCode", SqlDbType.VarChar, 20
                        ).Value = txtMemberCode.Text.Trim();

                        cmd.Parameters.Add(
                            "@FullName", SqlDbType.NVarChar, 100
                        ).Value = txtFullName.Text.Trim();

                        cmd.Parameters.Add(
                            "@PhoneNumber", SqlDbType.VarChar, 20
                        ).Value = string.IsNullOrWhiteSpace(txtPhone.Text)
                            ? (object)DBNull.Value
                            : txtPhone.Text.Trim();

                        cmd.Parameters.Add(
                            "@Address", SqlDbType.NVarChar, 250
                        ).Value = string.IsNullOrWhiteSpace(txtAddress.Text)
                            ? (object)DBNull.Value
                            : txtAddress.Text.Trim();

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Anggota berhasil ditambahkan.");

                LoadMembers();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    MessageBox.Show("Kode anggota sudah digunakan.");
                }
                else
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal menambahkan anggota: " + ex.Message
                );
            }
        }

        // ==========================================
        // 6. PILIH DATA ANGGOTA
        // ==========================================

        private void dgvMembers_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvMembers.Rows[e.RowIndex];

            selectedMemberId = Convert.ToInt32(
                row.Cells["MemberId"].Value
            );

            txtMemberCode.Text = Convert.ToString(
                row.Cells["MemberCode"].Value
            );

            txtFullName.Text = Convert.ToString(
                row.Cells["FullName"].Value
            );

            txtPhone.Text =
                row.Cells["PhoneNumber"].Value == DBNull.Value
                ? ""
                : Convert.ToString(row.Cells["PhoneNumber"].Value);

            txtAddress.Text =
                row.Cells["Address"].Value == DBNull.Value
                ? ""
                : Convert.ToString(row.Cells["Address"].Value);

            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
        }

        // ==========================================
        // 7. UPDATE ANGGOTA
        // ==========================================

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!selectedMemberId.HasValue)
            {
                MessageBox.Show("Pilih anggota yang ingin diubah.");
                return;
            }

            if (!ValidateInput())
                return;

            string query = @"
                UPDATE dbo.Members
                SET
                    MemberCode = @MemberCode,
                    FullName = @FullName,
                    PhoneNumber = @PhoneNumber,
                    Address = @Address
                WHERE MemberId = @MemberId
                  AND IsActive = 1;
            ";

            try
            {
                using (SqlConnection conn = Koneksi.GetConnection())
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add(
                            "@MemberCode", SqlDbType.VarChar, 20
                        ).Value = txtMemberCode.Text.Trim();

                        cmd.Parameters.Add(
                            "@FullName", SqlDbType.NVarChar, 100
                        ).Value = txtFullName.Text.Trim();

                        cmd.Parameters.Add(
                            "@PhoneNumber", SqlDbType.VarChar, 20
                        ).Value = string.IsNullOrWhiteSpace(txtPhone.Text)
                            ? (object)DBNull.Value
                            : txtPhone.Text.Trim();

                        cmd.Parameters.Add(
                            "@Address", SqlDbType.NVarChar, 250
                        ).Value = string.IsNullOrWhiteSpace(txtAddress.Text)
                            ? (object)DBNull.Value
                            : txtAddress.Text.Trim();

                        cmd.Parameters.Add(
                            "@MemberId", SqlDbType.Int
                        ).Value = selectedMemberId.Value;

                        int affectedRows = cmd.ExecuteNonQuery();

                        if (affectedRows == 0)
                        {
                            MessageBox.Show("Data anggota tidak ditemukan.");
                            return;
                        }
                    }
                }

                MessageBox.Show("Data anggota berhasil diperbarui.");

                LoadMembers();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    MessageBox.Show("Kode anggota sudah digunakan.");
                }
                else
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal memperbarui anggota: " + ex.Message
                );
            }
        }

        // ==========================================
        // 8. NONAKTIFKAN ANGGOTA
        // ==========================================

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!selectedMemberId.HasValue)
            {
                MessageBox.Show("Pilih anggota terlebih dahulu.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Yakin ingin menonaktifkan anggota ini?",
                "Konfirmasi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
                return;

            string query = @"
                UPDATE dbo.Members
                SET IsActive = 0
                WHERE MemberId = @MemberId
                  AND IsActive = 1
                  AND NOT EXISTS
                  (
                      SELECT 1
                      FROM dbo.Loans
                      WHERE Loans.MemberId = Members.MemberId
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
                        cmd.Parameters.Add(
                            "@MemberId", SqlDbType.Int
                        ).Value = selectedMemberId.Value;

                        int affectedRows = cmd.ExecuteNonQuery();

                        if (affectedRows == 0)
                        {
                            MessageBox.Show(
                                "Anggota tidak ditemukan atau masih memiliki pinjaman aktif."
                            );
                            return;
                        }
                    }
                }

                MessageBox.Show("Anggota berhasil dinonaktifkan.");

                LoadMembers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal menonaktifkan anggota: " + ex.Message
                );
            }
        }

        // ==========================================
        // 9. PENCARIAN DAN REFRESH
        // ==========================================

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadMembers(txtSearch.Text);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadMembers();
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
            selectedMemberId = null;

            txtMemberCode.Clear();
            txtFullName.Clear();
            txtPhone.Clear();
            txtAddress.Clear();

            if (dgvMembers != null)
                dgvMembers.ClearSelection();

            if (btnUpdate != null)
                btnUpdate.Enabled = false;

            if (btnDelete != null)
                btnDelete.Enabled = false;

            txtMemberCode.Focus();
        }
    }
}
