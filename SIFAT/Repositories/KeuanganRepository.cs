using Npgsql;
using SIFAT.Database;
using SIFAT.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SIFAT.Repositories
{
    public class KeuanganRepository
    {
        public void Insert(Keuangan keuangan)
        {
            using (NpgsqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO keuangan (id_pengguna, id_jenis_keuangan, tanggal, jumlah, keterangan) VALUES (@id_pengguna, @id_jenis, @tanggal, @jumlah, @ket)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id_pengguna", keuangan.IdPengguna);
                    cmd.Parameters.AddWithValue("@id_jenis", keuangan.IdJenisKeuangan);
                    cmd.Parameters.AddWithValue("@tanggal", keuangan.Tanggal);
                    cmd.Parameters.AddWithValue("@jumlah", keuangan.Jumlah);
                    cmd.Parameters.AddWithValue("@ket", keuangan.Keterangan);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Keuangan> GetAll()
        {
            return GetFiltered(null, null);
        }

        public List<Keuangan> GetFiltered(string kategori, string keyword)
        {
            List<Keuangan> list = new List<Keuangan>();
            using (NpgsqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();
                string query = @"SELECT k.id, k.id_pengguna, k.id_jenis_keuangan, k.tanggal, k.jumlah, k.keterangan, 
                                 j.nama_jenis, j.kategori, p.nama_lengkap 
                                 FROM keuangan k 
                                 JOIN jenis_keuangan j ON k.id_jenis_keuangan = j.id 
                                 JOIN pengguna p ON k.id_pengguna = p.id
                                 WHERE k.is_delete = false";

                bool filterKategori = !string.IsNullOrWhiteSpace(kategori) && kategori != "Semua";
                bool filterKeyword = !string.IsNullOrWhiteSpace(keyword);

                if (filterKategori)
                {
                    query += " AND j.kategori = @kategori";
                }

                if (filterKeyword)
                {
                    query += " AND (LOWER(COALESCE(k.keterangan, '')) LIKE LOWER(@keyword) OR LOWER(j.nama_jenis) LIKE LOWER(@keyword))";
                }

                query += " ORDER BY k.tanggal DESC, k.id DESC";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    if (filterKategori)
                    {
                        cmd.Parameters.AddWithValue("@kategori", kategori);
                    }

                    if (filterKeyword)
                    {
                        cmd.Parameters.AddWithValue("@keyword", $"%{keyword.Trim()}%");
                    }

                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Keuangan
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                IdPengguna = Convert.ToInt32(reader["id_pengguna"]),
                                IdJenisKeuangan = Convert.ToInt32(reader["id_jenis_keuangan"]),
                                Tanggal = reader.GetDateTime(reader.GetOrdinal("tanggal")),
                                Jumlah = Convert.ToDecimal(reader["jumlah"]),
                                Keterangan = reader["keterangan"].ToString(),
                                NamaJenis = reader["nama_jenis"].ToString(),
                                Kategori = reader["kategori"].ToString(),
                                NamaPengguna = reader["nama_lengkap"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        public void Update(Keuangan keuangan)
        {
            using (NpgsqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();
                string query = "UPDATE keuangan SET id_jenis_keuangan = @id_jenis, tanggal = @tanggal, jumlah = @jumlah, keterangan = @ket WHERE id = @id";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id_jenis", keuangan.IdJenisKeuangan);
                    cmd.Parameters.AddWithValue("@tanggal", keuangan.Tanggal);
                    cmd.Parameters.AddWithValue("@jumlah", keuangan.Jumlah);
                    cmd.Parameters.AddWithValue("@ket", keuangan.Keterangan);
                    cmd.Parameters.AddWithValue("@id", keuangan.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (NpgsqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();
                string query = "UPDATE keuangan SET is_delete = true WHERE id = @id";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
