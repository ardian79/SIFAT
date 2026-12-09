using System;
using System.Collections.Generic;
using System.Text;

namespace SIFAT.Models
{
    public abstract class Pengguna
    {
        private string _username;
        private string _password;
        private string _namaLengkap;

        public int Id { get; set; }
        public bool IsDelete { get; set; }

        public string Username
        {
            get
            {
                return _username;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Username tidak boleh kosong!");
                }
                _username = value.Trim();
            }
        }

        public string Password
        {
            get
            {
                return _password;
            }
            set
            {
                _password = value ?? string.Empty;
            }
        }

        public string NamaLengkap
        {
            get
            {
                return _namaLengkap;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Nama lengkap tidak boleh kosong!");
                }
                _namaLengkap = value.Trim();
            }
        }

        public string Role { get; protected set; }

        public Pengguna()
        {
            IsDelete = false;
            _username = string.Empty;
            _password = string.Empty;
            _namaLengkap = string.Empty;
            Role = string.Empty;
        }

        public Pengguna(string username, string password, string namaLengkap)
        {
            IsDelete = false;
            Username = username;
            Password = password;
            NamaLengkap = namaLengkap;
            Role = string.Empty;
        }

        public abstract string GetHakAkses();

        public virtual bool BisaAksesMenuAdmin()
        {
            return false;
        }

        public virtual bool BisaLihatPenginput()
        {
            return false;
        }
    }

    public class PemilikLahan : Pengguna
    {
        public PemilikLahan()
        {
            Role = "Pemilik Lahan";
        }

        public PemilikLahan(string username, string password, string namaLengkap)
            : base(username, password, namaLengkap)
        {
            Role = "Pemilik Lahan";
        }

        public override string GetHakAkses()
        {
            return "Akses Penuh";
        }

        public override bool BisaAksesMenuAdmin()
        {
            return true;
        }

        public override bool BisaLihatPenginput()
        {
            return true;
        }
    }

    public class BuruhTani : Pengguna
    {
        public BuruhTani()
        {
            Role = "Buruh Tani";
        }

        public BuruhTani(string username, string password, string namaLengkap)
            : base(username, password, namaLengkap)
        {
            Role = "Buruh Tani";
        }

        public override string GetHakAkses()
        {
            return "Akses Terbatas";
        }
    }
}
