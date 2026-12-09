using Npgsql;
using SIFAT.Database;
using SIFAT.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SIFAT.Repositories
{
    public class DashboardRepository
    {
        public decimal GetTotalPemasukan()
        {
            return GetTotalByKategori("Pemasukan");
        }

        public decimal GetTotalPengeluaran()
        {
            return GetTotalByKategori("Pengeluaran");
        }

        public decimal GetTotalPemasukan(int bulan, int tahun)
        {
            return GetTotalByKategori("Pemasukan", bulan, tahun);
        }

        public decimal GetTotalPengeluaran(int bulan, int tahun)
        {
            return GetTotalByKategori("Pengeluaran", bulan, tahun);
        }

        private decimal GetTotalByKategori(string kategori, int? bulan = null, int? tahun = null)
        {
            decimal total = 0;
            using (NpgsqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();
                string query = "SELECT COALESCE(SUM(k.jumlah), 0) FROM keuangan k JOIN jenis_keuangan j ON k.id_jenis_keuangan = j.id WHERE j.kategori = @kategori AND k.is_delete = false";
                if (bulan.HasValue && tahun.HasValue)
                {
                    query += " AND EXTRACT(MONTH FROM k.tanggal) = @bulan AND EXTRACT(YEAR FROM k.tanggal) = @tahun";
                }
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@kategori", kategori);
                    if (bulan.HasValue && tahun.HasValue)
                    {
                        cmd.Parameters.AddWithValue("@bulan", bulan.Value);
                        cmd.Parameters.AddWithValue("@tahun", tahun.Value);
                    }
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        total = Convert.ToDecimal(result);
                    }
                }
            }
            return total;
        }

        public List<Keuangan> GetRecentKeuangan(int limit)
        {
            List<Keuangan> list = new List<Keuangan>();
            using (NpgsqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();
                string query = @"SELECT k.id, k.tanggal, j.nama_jenis, j.kategori, k.jumlah, k.keterangan, p.nama_lengkap 
                         FROM keuangan k 
                         JOIN jenis_keuangan j ON k.id_jenis_keuangan = j.id 
                         JOIN pengguna p ON k.id_pengguna = p.id 
                         WHERE k.is_delete = false 
                         ORDER BY k.tanggal DESC, k.id DESC 
                         LIMIT @limit";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@limit", limit);
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(MapKeuangan(reader));
                        }
                    }
                }
            }
            return list;
        }

        public List<Keuangan> GetKeuanganByBulan(int bulan, int tahun)
        {
            List<Keuangan> list = new List<Keuangan>();
            using (NpgsqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();
                string query = @"SELECT k.id, k.tanggal, j.nama_jenis, j.kategori, k.jumlah, k.keterangan, p.nama_lengkap 
                         FROM keuangan k 
                         JOIN jenis_keuangan j ON k.id_jenis_keuangan = j.id 
                         JOIN pengguna p ON k.id_pengguna = p.id 
                         WHERE k.is_delete = false 
                         AND EXTRACT(MONTH FROM k.tanggal) = @bulan 
                         AND EXTRACT(YEAR FROM k.tanggal) = @tahun 
                         ORDER BY k.tanggal DESC, k.id DESC";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@bulan", bulan);
                    cmd.Parameters.AddWithValue("@tahun", tahun);
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(MapKeuangan(reader));
                        }
                    }
                }
            }
            return list;
        }

        public List<int> GetDaftarTahun()
        {
            List<int> list = new List<int>();
            using (NpgsqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();
                string query = "SELECT DISTINCT EXTRACT(YEAR FROM tanggal)::INT AS tahun FROM keuangan WHERE is_delete = false ORDER BY tahun DESC";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(Convert.ToInt32(reader["tahun"]));
                        }
                    }
                }
            }
            return list;
        }

        private static Keuangan MapKeuangan(NpgsqlDataReader reader)
        {
            return new Keuangan
            {
                Id = Convert.ToInt32(reader["id"]),
                Tanggal = reader.GetDateTime(reader.GetOrdinal("tanggal")),
                NamaJenis = reader["nama_jenis"].ToString(),
                Kategori = reader["kategori"].ToString(),
                Jumlah = Convert.ToDecimal(reader["jumlah"]),
                Keterangan = reader["keterangan"].ToString(),
                NamaPengguna = reader["nama_lengkap"].ToString()
            };
        }
    }
}
