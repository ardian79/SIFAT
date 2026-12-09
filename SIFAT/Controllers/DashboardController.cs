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
    }
}
