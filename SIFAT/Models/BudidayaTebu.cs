using System;
using System.Collections.Generic;
using System.Text;

namespace SIFAT.Models
{
    public class BudidayaTebu
    {
        private int _jumlahTebu;
        private string _status;

        public int Id { get; set; }
        public bool IsDelete { get; set; }
        public int IdLahan { get; set; }
        public int IdPengguna { get; set; }
        public DateTime TanggalTanam { get; set; }
        public DateTime? TanggalPanen { get; set; }

        public int JumlahTebu
        {
            get
            {
                return _jumlahTebu;
            }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Jumlah tebu harus lebih dari 0!");
                }
                _jumlahTebu = value;
            }
        }

        public string Status
        {
            get
            {
                return _status;
            }
            set
            {
                if (value != "Masa Tanam" && value != "Panen")
                {
                    throw new ArgumentException("Status budidaya harus 'Masa Tanam' atau 'Panen'!");
                }
                _status = value;
            }
        }

        public string NamaLokasi { get; set; }
        public string NamaPengguna { get; set; }

        public BudidayaTebu()
        {
            IsDelete = false;
            _status = string.Empty;
            NamaLokasi = string.Empty;
            NamaPengguna = string.Empty;
        }

        public BudidayaTebu(int idLahan, int idPengguna, DateTime tanggalTanam, DateTime? tanggalPanen, int jumlahTebu, string status)
        {
            IsDelete = false;
            IdLahan = idLahan;
            IdPengguna = idPengguna;
            TanggalTanam = tanggalTanam;
            TanggalPanen = tanggalPanen;
            JumlahTebu = jumlahTebu;
            Status = status;
            NamaLokasi = string.Empty;
            NamaPengguna = string.Empty;
        }
    }
}
