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
    public partial class FormJenisKeuangan : Form
    {
        private readonly JenisKeuanganController _controller = new JenisKeuanganController();
        private int _selectedId = 0;

        public FormJenisKeuangan()
        {
            InitializeComponent();
            this.ForeColor = Color.Black;

            cmbKategoriJenis.Items.Clear();
            cmbKategoriJenis.Items.AddRange(new string[] { "Pemasukan", "Pengeluaran" });
            cmbKategoriJenis.SelectedIndex = 1;
            dgvJenisKeuangan.DataBindingComplete += (s, e) =>
            {
                AturTinggiTabel();
                dgvJenisKeuangan.ClearSelection();
            };
            this.Resize += (s, e) => AturTinggiTabel();

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                List<JenisKeuangan> list = _controller.GetAllJenis();
                dgvJenisKeuangan.AutoGenerateColumns = false;
                dgvJenisKeuangan.DataSource = list;

                AturTinggiTabel();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AturTinggiTabel()
        {
            int rowsHeight = dgvJenisKeuangan.Rows.GetRowsHeight(DataGridViewElementStates.Visible);
            int contentHeight = dgvJenisKeuangan.ColumnHeadersHeight + rowsHeight + 2;
            int maxHeight = Math.Max(dgvJenisKeuangan.ColumnHeadersHeight + 2, this.ClientSize.Height - dgvJenisKeuangan.Top - 24);
            dgvJenisKeuangan.ScrollBars = contentHeight > maxHeight ? ScrollBars.Vertical : ScrollBars.None;
            dgvJenisKeuangan.Height = Math.Min(contentHeight, maxHeight);
        }

        private void btnTambahJenisKeuangan_Click(object sender, EventArgs e)
        {
            try
            {
                string kategori = cmbKategoriJenis.SelectedItem?.ToString() ?? string.Empty;
                string pesan = _controller.TambahJenis(txtNamaJenis.Text, kategori);
                if (pesan == "OK")
                {
                    MessageBox.Show("Data Jenis Keuangan berhasil ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ResetForm();
                }
                else
                {
                    MessageBox.Show(pesan, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menambahkan jenis keuangan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUbahJenisKeuangan_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Pilih data di tabel terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string kategori = cmbKategoriJenis.SelectedItem?.ToString() ?? string.Empty;
                string pesan = _controller.UbahJenis(_selectedId, txtNamaJenis.Text, kategori);
                if (pesan == "OK")
                {
                    MessageBox.Show("Data Jenis Keuangan berhasil diubah!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ResetForm();
                }
                else
                {
                    MessageBox.Show(pesan, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengubah jenis keuangan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHapusJenisKeuangan_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Pilih data di tabel terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Yakin ingin menghapus jenis keuangan ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    _controller.HapusJenis(_selectedId);
                    MessageBox.Show("Data berhasil dihapus!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ResetForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnResetJenisKeuangan_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            _selectedId = 0;
            txtNamaJenis.Clear();
            cmbKategoriJenis.SelectedIndex = 1;
            dgvJenisKeuangan.ClearSelection();
        }

        private void dgvJenisKeuangan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvJenisKeuangan.Rows[e.RowIndex];
                if (row.Cells["colId"].Value == null || row.Cells["colId"].Value == DBNull.Value) return;

                _selectedId = Convert.ToInt32(row.Cells["colId"].Value);
                txtNamaJenis.Text = row.Cells["colNamaJenis"].Value?.ToString() ?? string.Empty;
                cmbKategoriJenis.SelectedItem = row.Cells["colKategori"].Value?.ToString();
            }
        }
    }
}
