using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SIFAT.Models;
using SIFAT.Repositories;

namespace SIFAT.Controllers
{
    public class KeuanganController
    {
        private readonly KeuanganRepository _repoKeuangan = new KeuanganRepository();
        private readonly JenisKeuanganRepository _repoJenis = new JenisKeuanganRepository();

        public string TambahKeuangan(int idPengguna, int idJenis, DateTime tanggal, string jumlahStr, string keterangan)
        {
            string validasi = ValidasiKeuangan(idJenis, jumlahStr, out decimal jumlah);
            if (validasi != "OK") return validasi;

            Keuangan keuanganBaru = new Keuangan(idPengguna, idJenis, tanggal, jumlah, keterangan);

            _repoKeuangan.Insert(keuanganBaru);
            return "OK";
        }

        public string UbahKeuangan(int id, int idJenis, DateTime tanggal, string jumlahStr, string keterangan)
        {
            string validasi = ValidasiKeuangan(idJenis, jumlahStr, out decimal jumlah);
            if (validasi != "OK") return validasi;

            Keuangan keuanganEdit = new Keuangan(0, idJenis, tanggal, jumlah, keterangan)
            {
                Id = id
            };

            _repoKeuangan.Update(keuanganEdit);
            return "OK";
        }

        private string ValidasiKeuangan(int idJenis, string jumlahStr, out decimal jumlah)
        {
            jumlah = 0;

            if (idJenis <= 0 || string.IsNullOrWhiteSpace(jumlahStr))
            {
                return "Jenis dan Jumlah wajib diisi!";
            }

            if (!TryParseDecimalAman(jumlahStr, out jumlah) || jumlah <= 0)
            {
                return "Jumlah harus berupa angka lebih dari 0!";
            }

            return "OK";
        }

        private static bool TryParseDecimalAman(string input, out decimal hasil)
        {
            hasil = 0;
            if (string.IsNullOrWhiteSpace(input)) return false;

            string trimmed = input.Trim();
            if (trimmed.Contains('.') && trimmed.Contains(',')) return false;

            string normalized = trimmed.Replace(',', '.');
            return decimal.TryParse(normalized, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out hasil);
        }

        public void HapusKeuangan(int id)
        {
            _repoKeuangan.Delete(id);
        }

        public List<Keuangan> GetAllKeuangan()
        {
            return _repoKeuangan.GetAll();
        }

        public List<Keuangan> FilterKeuangan(string kategori, string keyword)
        {
            return _repoKeuangan.GetFiltered(kategori, keyword);
        }

        public List<JenisKeuangan> GetListJenisKeuangan()
        {
            return _repoJenis.GetAll();
        }
    }
}
