using System;
using System.Collections.Generic;
using System.Text;

namespace SIFAT.Models
{
    public class Lahan
    {
        private string _namaLokasi;
        private decimal _luasLahan;
        private string _catatan;

        public int Id { get; set; }
        public bool IsDelete { get; set; }

        public string NamaLokasi
        {
            get
            {
                return _namaLokasi;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Nama lokasi tidak boleh kosong!");
                }
                _namaLokasi = value.Trim();
            }
        }

        public decimal LuasLahan
        {
            get
            {
                return _luasLahan;
            }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Luas lahan harus lebih dari 0!");
                }
                _luasLahan = value;
            }
        }

        public string Catatan
        {
            get
            {
                return _catatan;
            }
            set
            {
                _catatan = value?.Trim() ?? string.Empty;
            }
        }

        public Lahan()
        {
            IsDelete = false;
            _namaLokasi = string.Empty;
            _catatan = string.Empty;
        }

        public Lahan(string namaLokasi, decimal luasLahan, string catatan)
        {
            IsDelete = false;
            NamaLokasi = namaLokasi;
            LuasLahan = luasLahan;
            Catatan = catatan;
        }
    }
}
