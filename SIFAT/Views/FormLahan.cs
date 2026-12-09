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
    public partial class FormLahan : Form
    {
        private readonly LahanController _controller = new LahanController();
        private int _selectedId = 0;

        public FormLahan()
        {
            InitializeComponent();
            this.ForeColor = Color.Black;

            colLuas.DefaultCellStyle.Format = "0.##";
            dgvLahan.DataBindingComplete += (s, e) =>
            {
                AturTinggiTabel();
                dgvLahan.ClearSelection();
            };
            this.Resize += (s, e) => AturTinggiTabel();

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                List<Lahan> list = _controller.GetAllLahan();
                dgvLahan.AutoGenerateColumns = false;
                dgvLahan.DataSource = list;

                AturTinggiTabel();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AturTinggiTabel()
        {
            int rowsHeight = dgvLahan.Rows.GetRowsHeight(DataGridViewElementStates.Visible);
            int contentHeight = dgvLahan.ColumnHeadersHeight + rowsHeight + 2;
            int maxHeight = Math.Max(dgvLahan.ColumnHeadersHeight + 2, this.ClientSize.Height - dgvLahan.Top - 24);
            dgvLahan.ScrollBars = contentHeight > maxHeight ? ScrollBars.Vertical : ScrollBars.None;
            dgvLahan.Height = Math.Min(contentHeight, maxHeight);
        }

        private void btnTambahLahan_Click(object sender, EventArgs e)
        {
            try
            {
                string pesan = _controller.TambahLahan(txtNamaLahan.Text, txtLuasLahan.Text, txtCatatanLahan.Text);
                if (pesan == "OK")
                {
                    MessageBox.Show("Data Lahan berhasil ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Gagal menambahkan data lahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUbahLahan_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Pilih data di tabel terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string pesan = _controller.UbahLahan(_selectedId, txtNamaLahan.Text, txtLuasLahan.Text, txtCatatanLahan.Text);
                if (pesan == "OK")
                {
                    MessageBox.Show("Data Lahan berhasil diubah!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Gagal mengubah data lahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHapusLahan_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Pilih data di tabel terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Yakin ingin menghapus lahan ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    _controller.HapusLahan(_selectedId);
                    MessageBox.Show("Data Lahan berhasil dihapus!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ResetForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnResetLahan_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            _selectedId = 0;
            txtNamaLahan.Clear();
            txtLuasLahan.Clear();
            txtCatatanLahan.Clear();
            dgvLahan.ClearSelection();
        }

        private void dgvLahan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvLahan.Rows[e.RowIndex];
                if (row.Cells["colId"].Value == null || row.Cells["colId"].Value == DBNull.Value) return;

                _selectedId = Convert.ToInt32(row.Cells["colId"].Value);
                txtNamaLahan.Text = row.Cells["colNamaLokasi"].Value?.ToString() ?? string.Empty;
                txtLuasLahan.Text = row.Cells["colLuas"].Value?.ToString() ?? string.Empty;
                txtCatatanLahan.Text = row.Cells["colCatatan"].Value?.ToString() ?? string.Empty;
            }
        }
    }
}
