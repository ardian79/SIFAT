using Npgsql;
using SIFAT.Database;
using SIFAT.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SIFAT.Repositories
{
    public class PenggunaRepository
    {
        public Pengguna Login(string username, string password)
        {
            Pengguna user = null;
            using (NpgsqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();
                string query = "SELECT id, username, nama_lengkap, role FROM pengguna WHERE LOWER(username) = LOWER(@username) AND password = @password AND is_delete = false";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string roleDb = reader["role"].ToString();

                            if (roleDb == "Pemilik Lahan")
                            {
                                user = new PemilikLahan();
                            }
                            else if (roleDb == "Buruh Tani")
                            {
                                user = new BuruhTani();
                            }
                            else
                            {
                                throw new InvalidOperationException($"Role pengguna tidak dikenali: '{roleDb}'");
                            }

                            user.Id = Convert.ToInt32(reader["id"]);
                            user.Username = reader["username"].ToString();
                            user.NamaLengkap = reader["nama_lengkap"].ToString();
                        }
                    }
                }
            }
            return user;
        }

        public void InsertBuruh(BuruhTani buruh)
        {
            using (NpgsqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO pengguna (username, password, nama_lengkap, role) VALUES (@username, @password, @nama, @role)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", buruh.Username);
                    cmd.Parameters.AddWithValue("@password", buruh.Password);
                    cmd.Parameters.AddWithValue("@nama", buruh.NamaLengkap);
                    cmd.Parameters.AddWithValue("@role", buruh.Role);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<BuruhTani> GetAllBuruh()
        {
            List<BuruhTani> list = new List<BuruhTani>();
            using (NpgsqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();
                string query = "SELECT id, username, nama_lengkap FROM pengguna WHERE role = 'Buruh Tani' AND is_delete = false ORDER BY id DESC";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new BuruhTani
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Username = reader["username"].ToString(),
                                NamaLengkap = reader["nama_lengkap"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        public bool IsUsernameExist(string username, int excludeId = 0)
        {
            using (NpgsqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();
                string query = "SELECT COUNT(1) FROM pengguna WHERE LOWER(username) = LOWER(@username) AND id <> @excludeId";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@excludeId", excludeId);
                    long count = Convert.ToInt64(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        public void UpdateBuruh(BuruhTani buruh)
        {
            using (NpgsqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();
                bool ubahPassword = !string.IsNullOrWhiteSpace(buruh.Password);
                string query = ubahPassword
                    ? "UPDATE pengguna SET username = @username, password = @password, nama_lengkap = @nama WHERE id = @id AND role = 'Buruh Tani'"
                    : "UPDATE pengguna SET username = @username, nama_lengkap = @nama WHERE id = @id AND role = 'Buruh Tani'";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", buruh.Username);
                    if (ubahPassword)
                    {
                        cmd.Parameters.AddWithValue("@password", buruh.Password);
                    }
                    cmd.Parameters.AddWithValue("@nama", buruh.NamaLengkap);
                    cmd.Parameters.AddWithValue("@id", buruh.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteBuruh(int id)
        {
            using (NpgsqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();
                string query = "UPDATE pengguna SET is_delete = true WHERE id = @id AND role = 'Buruh Tani'";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
