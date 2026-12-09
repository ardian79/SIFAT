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
    public partial class FormBudidayaTebu : Form
    {
        private readonly BudidayaTebuController _controller = new BudidayaTebuController();
        private readonly Pengguna _userLogin;
        private int _selectedId = 0;
        private bool _isLoadingFilter = false;

        public FormBudidayaTebu(Pengguna user)
        {
            InitializeComponent();
            this.ForeColor = Color.Black;

            colTglTanam.DefaultCellStyle.Format = "dd/MMM/yyyy";
            colTglPanen.DefaultCellStyle.Format = "dd/MMM/yyyy";
            colJumlah.DefaultCellStyle.Format = "N0";
            dgvBudidayaTebu.DataBindingComplete += (s, e) =>
            {
                AturTinggiTabel();
                dgvBudidayaTebu.ClearSelection();
            };
            this.Resize += (s, e) => AturTinggiTabel();

            _userLogin = user;

            LoadComboLahan();
            LoadComboStatus();
            LoadComboFilterLahan();
            LoadComboFilterStatus();
            cmbStatusBudidaya.SelectedIndexChanged += cmbStatusBudidaya_SelectedIndexChanged;
            LoadData();
        }

        private void LoadComboLahan()
        {
            try
            {
                List<Lahan> listLahan = _controller.GetListLahan();
                cmbLahanBudidaya.DataSource = listLahan;
                cmbLahanBudidaya.DisplayMember = "NamaLokasi";
                cmbLahanBudidaya.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data lahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadComboStatus()
        {
            cmbStatusBudidaya.Items.Clear();
            cmbStatusBudidaya.Items.AddRange(new string[] { "Masa Tanam", "Panen" });
            cmbStatusBudidaya.SelectedIndex = 0;
        }

        private void LoadComboFilterLahan()
        {
            _isLoadingFilter = true;
            try
            {
                List<Lahan> listLahan = new List<Lahan>
                {
                    new Lahan { Id = 0, NamaLokasi = "Semua Lahan" }
                };
                listLahan.AddRange(_controller.GetListLahan());

                cmbFilterLahan.DisplayMember = "NamaLokasi";
                cmbFilterLahan.ValueMember = "Id";
                cmbFilterLahan.DataSource = listLahan;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat filter lahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingFilter = false;
            }
        }

        private void LoadComboFilterStatus()
        {
            _isLoadingFilter = true;
            try
            {
                cmbFilterStatus.Items.Clear();
                cmbFilterStatus.Items.AddRange(new string[] { "Semua Status", "Masa Tanam", "Panen" });
                cmbFilterStatus.SelectedIndex = 0;
            }
            finally
            {
                _isLoadingFilter = false;
            }
        }

        private void FilterBudidaya_Changed(object sender, EventArgs e)
        {
            if (_isLoadingFilter) return;

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                int? idLahan = cmbFilterLahan.SelectedValue is int id && id > 0 ? id : (int?)null;
                string status = cmbFilterStatus.SelectedItem?.ToString() ?? "Semua Status";
                List<BudidayaTebu> list = _controller.FilterBudidaya(idLahan, status);
                dgvBudidayaTebu.AutoGenerateColumns = false;
                dgvBudidayaTebu.DataSource = list;

                if (dgvBudidayaTebu.Columns["colNamaPengguna"] != null)
                {
                    dgvBudidayaTebu.Columns["colNamaPengguna"].Visible = _userLogin.BisaLihatPenginput();
                }

                AturTinggiTabel();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AturTinggiTabel()
        {
            int rowsHeight = dgvBudidayaTebu.Rows.GetRowsHeight(DataGridViewElementStates.Visible);
            int contentHeight = dgvBudidayaTebu.ColumnHeadersHeight + rowsHeight + 2;
            int maxHeight = Math.Max(dgvBudidayaTebu.ColumnHeadersHeight + 2, this.ClientSize.Height - dgvBudidayaTebu.Top - 24);
            dgvBudidayaTebu.ScrollBars = contentHeight > maxHeight ? ScrollBars.Vertical : ScrollBars.None;
            dgvBudidayaTebu.Height = Math.Min(contentHeight, maxHeight);
        }

        private void chkSudahPanen_CheckedChanged(object sender, EventArgs e)
        {
            dtpTanggalPanen.Enabled = chkSudahPanen.Checked;
            string targetStatus = chkSudahPanen.Checked ? "Panen" : "Masa Tanam";
            if (cmbStatusBudidaya.SelectedItem?.ToString() != targetStatus)
            {
                cmbStatusBudidaya.SelectedItem = targetStatus;
            }
        }

        private void cmbStatusBudidaya_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbStatusBudidaya.SelectedItem == null) return;

            bool isPanen = cmbStatusBudidaya.SelectedItem.ToString() == "Panen";
            if (chkSudahPanen.Checked != isPanen)
            {
                chkSudahPanen.Checked = isPanen;
            }
        }

        private void btnTambahBudidayaTebu_Click(object sender, EventArgs e)
        {
            if (cmbLahanBudidaya.SelectedValue == null)
            {
                MessageBox.Show("Pilih lahan terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int idLahan = Convert.ToInt32(cmbLahanBudidaya.SelectedValue);
                string status = cmbStatusBudidaya.SelectedItem?.ToString() ?? "Masa Tanam";
                string pesan = _controller.TambahBudidaya(idLahan, _userLogin.Id, dtpTanggalTanam.Value, chkSudahPanen.Checked, dtpTanggalPanen.Value, txtJumlahTebu.Text, status);

                if (pesan == "OK")
                {
                    MessageBox.Show("Data Budidaya berhasil ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Gagal menambahkan data budidaya: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUbahBudidayaTebu_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Pilih data di tabel terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbLahanBudidaya.SelectedValue == null)
            {
                MessageBox.Show("Lahan sebelumnya sudah tidak aktif. Pilih lahan yang aktif terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int idLahan = Convert.ToInt32(cmbLahanBudidaya.SelectedValue);
                string status = cmbStatusBudidaya.SelectedItem?.ToString() ?? "Masa Tanam";
                string pesan = _controller.UbahBudidaya(_selectedId, idLahan, dtpTanggalTanam.Value, chkSudahPanen.Checked, dtpTanggalPanen.Value, txtJumlahTebu.Text, status);

                if (pesan == "OK")
                {
                    MessageBox.Show("Data Budidaya berhasil diubah!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Gagal mengubah data budidaya: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHapusBudidayaTebu_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Pilih data di tabel terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Yakin ingin menghapus data budidaya ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    _controller.HapusBudidaya(_selectedId);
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

        private void btnResetBudidayaTebu_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            _selectedId = 0;
            if (cmbLahanBudidaya.Items.Count > 0) cmbLahanBudidaya.SelectedIndex = 0;
            dtpTanggalTanam.Value = DateTime.Now;
            chkSudahPanen.Checked = false;
            dtpTanggalPanen.Value = DateTime.Now;
            txtJumlahTebu.Clear();
            cmbStatusBudidaya.SelectedIndex = 0;
            dgvBudidayaTebu.ClearSelection();
        }

        private void dgvBudidayaTebu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvBudidayaTebu.Rows[e.RowIndex];
                if (row.Cells["colId"].Value == null || row.Cells["colId"].Value == DBNull.Value) return;

                _selectedId = Convert.ToInt32(row.Cells["colId"].Value);

                int idLahan = Convert.ToInt32(row.Cells["colIdLahan"].Value);
                cmbLahanBudidaya.SelectedValue = idLahan;
                if (cmbLahanBudidaya.SelectedValue == null || Convert.ToInt32(cmbLahanBudidaya.SelectedValue) != idLahan)
                {
                    cmbLahanBudidaya.SelectedIndex = -1;
                }

                dtpTanggalTanam.Value = Convert.ToDateTime(row.Cells["colTglTanam"].Value);

                if (row.Cells["colTglPanen"].Value != null && row.Cells["colTglPanen"].Value != DBNull.Value)
                {
                    chkSudahPanen.Checked = true;
                    dtpTanggalPanen.Value = Convert.ToDateTime(row.Cells["colTglPanen"].Value);
                }
                else
                {
                    chkSudahPanen.Checked = false;
                }

                txtJumlahTebu.Text = row.Cells["colJumlah"].Value?.ToString() ?? string.Empty;
                cmbStatusBudidaya.SelectedItem = row.Cells["colStatus"].Value?.ToString();
            }
        }
    }
}
