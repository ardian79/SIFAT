using System;
using System.Collections.Generic;
using System.Text;

namespace SIFAT.Models
{
    public class JenisKeuangan
    {
        private string _namaJenis;
        private string _kategori;

        public int Id { get; set; }
        public bool IsDelete { get; set; }

        public string NamaJenis
        {
            get
            {
                return _namaJenis;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Nama jenis keuangan tidak boleh kosong!");
                }
                _namaJenis = value.Trim();
            }
        }

        public string Kategori
        {
            get
            {
                return _kategori;
            }
            set
            {
                if (value != "Pemasukan" && value != "Pengeluaran")
                {
                    throw new ArgumentException("Kategori harus 'Pemasukan' atau 'Pengeluaran'!");
                }
                _kategori = value;
            }
        }

        public JenisKeuangan()
        {
            IsDelete = false;
            _namaJenis = string.Empty;
            _kategori = string.Empty;
        }

        public JenisKeuangan(string namaJenis, string kategori)
        {
            IsDelete = false;
            NamaJenis = namaJenis;
            Kategori = kategori;
        }
    }
}
