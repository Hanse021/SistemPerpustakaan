
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemPerpustakaan
{
    public partial class FrmDashboard : Form
    {
        public FrmDashboard()
        {
            InitializeComponent();
            CreateDashboard();
        }

        private void CreateDashboard()
        {
            this.Text = "Sistem Perpustakaan Digital";
            this.ClientSize = new Size(1000, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 120,
                BackColor = Color.FromArgb(35, 60, 90)
            };

            Label lblTitle = new Label
            {
                Text = "SISTEM PERPUSTAKAAN DIGITAL",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                Location = new Point(30, 30),
                AutoSize = true
            };

            Label lblSubtitle = new Label
            {
                Text = "Manajemen buku, anggota, peminjaman, dan denda",
                ForeColor = Color.WhiteSmoke,
                Font = new Font("Segoe UI", 10),
                Location = new Point(33, 75),
                AutoSize = true
            };

            header.Controls.Add(lblTitle);
            header.Controls.Add(lblSubtitle);

            this.Controls.Add(header);

            Label lblMenu = new Label
            {
                Text = "MENU UTAMA",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                Location = new Point(35, 150),
                AutoSize = true
            };

            this.Controls.Add(lblMenu);

            // MENU 1: BUKU

            Button btnBuku = CreateMenuButton(
                "MANAJEMEN BUKU",
                35, 205,
                Color.SeaGreen
            );

            btnBuku.Click += (sender, e) =>
            {
                using (FrmBuku form = new FrmBuku())
                    form.ShowDialog(this);
            };

            // MENU 2: ANGGOTA

            Button btnAnggota = CreateMenuButton(
                "MANAJEMEN ANGGOTA",
                355, 205,
                Color.RoyalBlue
            );

            btnAnggota.Click += (sender, e) =>
            {
                using (FrmAnggota form = new FrmAnggota())
                    form.ShowDialog(this);
            };

            // MENU 3: PEMINJAMAN

            Button btnPeminjaman = CreateMenuButton(
                "PEMINJAMAN BUKU",
                675, 205,
                Color.DarkOrange
            );

            btnPeminjaman.Click += (sender, e) =>
            {
                using (FrmPeminjaman form = new FrmPeminjaman())
                    form.ShowDialog(this);
            };

            // MENU 4: PENGEMBALIAN

            Button btnPengembalian = CreateMenuButton(
                "PENGEMBALIAN BUKU",
                35, 335,
                Color.Teal
            );

            btnPengembalian.Click += (sender, e) =>
            {
                using (FrmPengembalian form = new FrmPengembalian())
                    form.ShowDialog(this);
            };

            // MENU 5: PEMBAYARAN DENDA

            Button btnPembayaran = CreateMenuButton(
                "PEMBAYARAN DENDA",
                355, 335,
                Color.DarkSlateBlue
            );

            btnPembayaran.Click += (sender, e) =>
            {
                using (FrmPembayaranDenda form =
                    new FrmPembayaranDenda())
                {
                    form.ShowDialog(this);
                }
            };

            // MENU 6: BUKTI TRANSAKSI

            Button btnBukti = CreateMenuButton(
                "BUKTI TRANSAKSI PDF",
                675, 335,
                Color.FromArgb(160, 80, 150)
            );

            btnBukti.Click += (sender, e) =>
            {
                using (FrmBuktiTransaksi form =
                    new FrmBuktiTransaksi())
                {
                    form.ShowDialog(this);
                }
            };

            this.Controls.AddRange(new Control[]
            {
                btnBuku,
                btnAnggota,
                btnPeminjaman,
                btnPengembalian,
                btnPembayaran,
                btnBukti
            });

            // TOMBOL KELUAR

            Button btnExit = new Button
            {
                Text = "KELUAR",
                Size = new Size(140, 40),
                Location = new Point(35, 500),
                BackColor = Color.Firebrick,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            btnExit.Click += (sender, e) => this.Close();

            this.Controls.Add(btnExit);
        }

        private Button CreateMenuButton(
            string text,
            int x,
            int y,
            Color color)
        {
            return new Button
            {
                Text = text,
                Size = new Size(280, 95),
                Location = new Point(x, y),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }
    }
}
