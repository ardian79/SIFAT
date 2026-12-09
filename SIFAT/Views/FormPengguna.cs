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
    public partial class FormPengguna : Form
    {
        private readonly PenggunaController _controller = new PenggunaController();
        private int _selectedId = 0;

        public FormPengguna()
        {
            InitializeComponent();
            this.ForeColor = Color.Black;

            txtPasswordPengguna.PlaceholderText = "Masukkan password";
            dgvPengguna.DataBindingComplete += (s, e) =>
            {
                AturTinggiTabel();
                dgvPengguna.ClearSelection();
            };
            this.Resize += (s, e) => AturTinggiTabel();

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                List<BuruhTani> list = _controller.GetAllBuruh();
                dgvPengguna.AutoGenerateColumns = false;
                dgvPengguna.DataSource = list;

                AturTinggiTabel();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AturTinggiTabel()
        {
            int rowsHeight = dgvPengguna.Rows.GetRowsHeight(DataGridViewElementStates.Visible);
            int contentHeight = dgvPengguna.ColumnHeadersHeight + rowsHeight + 2;
            int maxHeight = Math.Max(dgvPengguna.ColumnHeadersHeight + 2, this.ClientSize.Height - dgvPengguna.Top - 24);
            dgvPengguna.ScrollBars = contentHeight > maxHeight ? ScrollBars.Vertical : ScrollBars.None;
            dgvPengguna.Height = Math.Min(contentHeight, maxHeight);
        }

        private void btnTambahPengguna_Click(object sender, EventArgs e)
        {
            try
            {
                string pesan = _controller.TambahBuruh(txtNamaLengkapPengguna.Text, txtUsernamePengguna.Text, txtPasswordPengguna.Text);
                if (pesan == "OK")
                {
                    MessageBox.Show("Akun buruh tani berhasil dibuat!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Gagal membuat akun buruh tani: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUbahPengguna_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Pilih data di tabel terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string pesan = _controller.UbahBuruh(_selectedId, txtNamaLengkapPengguna.Text, txtUsernamePengguna.Text, txtPasswordPengguna.Text);
                if (pesan == "OK")
                {
                    MessageBox.Show("Data akun buruh tani berhasil diubah!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Gagal mengubah akun buruh tani: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHapusPengguna_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Pilih data di tabel terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Yakin ingin menonaktifkan buruh tani ini? Buruh tani tidak akan bisa login lagi.", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    _controller.NonaktifkanBuruh(_selectedId);
                    MessageBox.Show("Akun buruh tani berhasil dinonaktifkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ResetForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnResetPengguna_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            _selectedId = 0;
            txtNamaLengkapPengguna.Clear();
            txtUsernamePengguna.Clear();
            txtPasswordPengguna.Clear();
            txtPasswordPengguna.PlaceholderText = "Masukkan password";
            dgvPengguna.ClearSelection();
        }

        private void dgvPengguna_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPengguna.Rows[e.RowIndex];
                if (row.Cells["colId"].Value == null || row.Cells["colId"].Value == DBNull.Value) return;

                _selectedId = Convert.ToInt32(row.Cells["colId"].Value);
                txtNamaLengkapPengguna.Text = row.Cells["colNamaLengkap"].Value?.ToString() ?? string.Empty;
                txtUsernamePengguna.Text = row.Cells["colUsername"].Value?.ToString() ?? string.Empty;
                txtPasswordPengguna.Clear();
                txtPasswordPengguna.PlaceholderText = "Kosongkan jika tidak diubah";
            }
        }
    }
}
