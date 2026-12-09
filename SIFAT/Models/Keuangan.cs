using System;
using System.Collections.Generic;
using System.Text;

namespace SIFAT.Models
{
    public class Keuangan
    {
        private decimal _jumlah;
        private string _keterangan;

        public int Id { get; set; }
        public bool IsDelete { get; set; }
        public int IdPengguna { get; set; }
        public int IdJenisKeuangan { get; set; }
        public DateTime Tanggal { get; set; }

        public decimal Jumlah
        {
            get
            {
                return _jumlah;
            }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Jumlah harus lebih dari 0!");
                }
                _jumlah = value;
            }
        }

        public string Keterangan
        {
            get
            {
                return _keterangan;
            }
            set
            {
                _keterangan = value?.Trim() ?? string.Empty;
            }
        }

        public string NamaJenis { get; set; }
        public string Kategori { get; set; }
        public string NamaPengguna { get; set; }

        public Keuangan()
        {
            IsDelete = false;
            _keterangan = string.Empty;
            NamaJenis = string.Empty;
            Kategori = string.Empty;
            NamaPengguna = string.Empty;
        }

        public Keuangan(int idPengguna, int idJenisKeuangan, DateTime tanggal, decimal jumlah, string keterangan)
        {
            IsDelete = false;
            IdPengguna = idPengguna;
            IdJenisKeuangan = idJenisKeuangan;
            Tanggal = tanggal;
            Jumlah = jumlah;
            Keterangan = keterangan;
            NamaJenis = string.Empty;
            Kategori = string.Empty;
            NamaPengguna = string.Empty;
        }
    }
}
