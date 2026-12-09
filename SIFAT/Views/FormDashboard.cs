using SIFAT.Controllers;
using SIFAT.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SIFAT.Views
{
    public partial class FormDashboard : Form
    {
        private readonly DashboardController _controller = new DashboardController();
        private readonly Pengguna _userLogin;
        private bool _isLoadingFilter = false;

        public FormDashboard(Pengguna user)
        {
            InitializeComponent();
            this.ForeColor = Color.Black;

            _userLogin = user;
            lblSelamatDatang.Text = $"Selamat Datang, {_userLogin.NamaLengkap} ({_userLogin.GetHakAkses()})";

            dgvTransaksiTerbaru.ScrollBars = ScrollBars.None;
            dgvTransaksiTerbaru.AllowUserToResizeRows = false;
            dgvTransaksiTerbaru.RowHeadersVisible = false;
            colJumlah.DefaultCellStyle.Format = "N0";
            colTanggal.DefaultCellStyle.Format = "dd/MMM/yyyy";
            dgvTransaksiTerbaru.DataBindingComplete += (s, e) =>
            {
                AturTinggiTabel();
                dgvTransaksiTerbaru.ClearSelection();
            };

            LoadFilterPeriode();
            LoadData();
        }

        private void LoadFilterPeriode()
        {
            _isLoadingFilter = true;
            try
            {
                cmbBulanDashboard.Items.Clear();
                cmbBulanDashboard.Items.AddRange(new string[]
                {
                    "Semua Bulan",
                    "Januari", "Februari", "Maret", "April", "Mei", "Juni",
                    "Juli", "Agustus", "September", "Oktober", "November", "Desember"
                });
                cmbBulanDashboard.SelectedIndex = 0;

                cmbTahunDashboard.Items.Clear();
                cmbTahunDashboard.Items.Add("Semua Tahun");
                foreach (int tahun in _controller.GetDaftarTahun())
                {
                    cmbTahunDashboard.Items.Add(tahun);
                }
                cmbTahunDashboard.SelectedIndex = 0;
            }
            finally
            {
                _isLoadingFilter = false;
            }
        }

        private void cmbPeriodeDashboard_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoadingFilter) return;

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                decimal pemasukan;
                decimal pengeluaran;
                decimal saldo;
                List<Keuangan> transaksiList;

                int? bulan = cmbBulanDashboard.SelectedIndex > 0 ? cmbBulanDashboard.SelectedIndex : (int?)null;
                int? tahun = cmbTahunDashboard.SelectedItem is int t ? t : (int?)null;

                if (!bulan.HasValue && !tahun.HasValue)
                {
                    (pemasukan, pengeluaran, saldo) = _controller.GetRingkasanKeuangan();
                    transaksiList = _controller.GetRecentKeuangan(5);

                    labelTitlePemasukan.Text = "TOTAL PEMASUKAN";
                    labelTitlePengeluaran.Text = "TOTAL PENGELUARAN";
                    labelTitleSaldo.Text = "SALDO KAS";
                    lblRiwayat.Text = "5 Transaksi Terbaru";
                }
                else
                {
                    (pemasukan, pengeluaran, saldo) = _controller.GetRingkasanKeuangan(bulan, tahun);
                    transaksiList = _controller.GetRecentKeuangan(5, bulan, tahun);

                    if (bulan.HasValue && tahun.HasValue)
                    {
                        labelTitlePemasukan.Text = "PEMASUKAN BULANAN";
                        labelTitlePengeluaran.Text = "PENGELUARAN BULANAN";
                        labelTitleSaldo.Text = "KAS BULAN INI";
                        lblRiwayat.Text = $"5 Transaksi Terbaru - {cmbBulanDashboard.SelectedItem} {tahun}";
                    }
                    else if (!bulan.HasValue && tahun.HasValue)
                    {
                        labelTitlePemasukan.Text = $"PEMASUKAN {tahun}";
                        labelTitlePengeluaran.Text = $"PENGELUARAN {tahun}";
                        labelTitleSaldo.Text = $"KAS TAHUN {tahun}";
                        lblRiwayat.Text = $"5 Transaksi Terbaru - Tahun {tahun}";
                    }
                    else
                    {
                        labelTitlePemasukan.Text = "PEMASUKAN BULANAN";
                        labelTitlePengeluaran.Text = "PENGELUARAN BULANAN";
                        labelTitleSaldo.Text = "KAS BULAN INI";
                        lblRiwayat.Text = $"5 Transaksi Terbaru - Bulan {cmbBulanDashboard.SelectedItem}";
                    }
                }

                lblTotalPemasukan.Text = "Rp " + pemasukan.ToString("N0");
                lblTotalPengeluaran.Text = "Rp " + pengeluaran.ToString("N0");
                lblSaldo.Text = "Rp " + saldo.ToString("N0");

                dgvTransaksiTerbaru.AutoGenerateColumns = false;
                dgvTransaksiTerbaru.DataSource = transaksiList;

                if (dgvTransaksiTerbaru.Columns["colNamaPengguna"] != null)
                {
                    dgvTransaksiTerbaru.Columns["colNamaPengguna"].Visible = _userLogin.BisaLihatPenginput();
                }

                AturTinggiTabel();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data dashboard: " + ex.Message);
            }
        }

        private void AturTinggiTabel()
        {
            int rowsHeight = dgvTransaksiTerbaru.Rows.GetRowsHeight(DataGridViewElementStates.Visible);
            int totalHeight = dgvTransaksiTerbaru.ColumnHeadersHeight + rowsHeight + 2;

            dgvTransaksiTerbaru.Height = totalHeight;
        }
    }
}
