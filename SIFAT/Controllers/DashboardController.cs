using SIFAT.Models;
using SIFAT.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace SIFAT.Controllers
{
    public class DashboardController
    {
        private readonly DashboardRepository _repo = new DashboardRepository();

        public (decimal Pemasukan, decimal Pengeluaran, decimal Saldo) GetRingkasanKeuangan()
        {
            decimal pemasukan = _repo.GetTotalPemasukan();
            decimal pengeluaran = _repo.GetTotalPengeluaran();
            decimal saldo = pemasukan - pengeluaran;
            return (pemasukan, pengeluaran, saldo);
        }

        public (decimal Pemasukan, decimal Pengeluaran, decimal Saldo) GetRingkasanKeuangan(int? bulan, int? tahun)
        {
            decimal pemasukan = _repo.GetTotalPemasukan(bulan, tahun);
            decimal pengeluaran = _repo.GetTotalPengeluaran(bulan, tahun);
            decimal saldo = pemasukan - pengeluaran;
            return (pemasukan, pengeluaran, saldo);
        }

        public decimal GetTotalPemasukan()
        {
            return _repo.GetTotalPemasukan();
        }

        public decimal GetTotalPengeluaran()
        {
            return _repo.GetTotalPengeluaran();
        }

        public List<Keuangan> GetRecentKeuangan(int limit)
        {
            return _repo.GetRecentKeuangan(limit);
        }

        public List<Keuangan> GetRecentKeuangan(int limit, int? bulan, int? tahun)
        {
            return _repo.GetRecentKeuangan(limit, bulan, tahun);
        }

        public List<int> GetDaftarTahun()
        {
            List<int> daftarTahun = _repo.GetDaftarTahun();
            int tahunSekarang = DateTime.Now.Year;
            if (!daftarTahun.Contains(tahunSekarang))
            {
                daftarTahun.Add(tahunSekarang);
            }
            daftarTahun.Sort((a, b) => b.CompareTo(a));
            return daftarTahun;
        }
    }
}
