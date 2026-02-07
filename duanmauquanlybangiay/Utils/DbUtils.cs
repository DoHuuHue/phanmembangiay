using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace duanmauquanlybangiay.Utils
{
    internal class DbUtils
    {
        private static readonly string _connectionString = "Server=DESKTOP-AHVKPFM\\SQLEXPRESS;" +
            "Database=du_an_mau_ph60914;" +
            "Integrated Security=True;" +
            "Encrypt=True;" +
            "TrustServerCertificate=True;";

        private static SqlConnection? _connection = null;

        public static string? OpenConnection()
        {
            try
            {
                if (_connection == null)
                {
                    _connection = new SqlConnection(_connectionString);
                }

                if (_connection.State != ConnectionState.Open)
                {
                    _connection.Open();
                }

                return null;
            }
            catch (SqlException ex)
            {
                return ex.Message;
            }
        }

        //public static SqlDataReader ExecuteQueryReader(string sql, List<object> parameters)
        //{
        //    SqlCommand command = new(sql, _connection);
        //    if (parameters != null)
        //    {
        //        for (int i = 0; i < parameters.Count; i++)
        //        {
        //            command.Parameters.AddWithValue($"@p{i}", parameters[i] ?? DBNull.Value);
        //        }
        //    }
        //    SqlDataReader reader = command.ExecuteReader();
        //    return reader;
        //}

        public static DataTable ExecuteQueryTable(string sql, List<object> parameters)
        {
            DataTable dt = new DataTable();
            try
            {
                OpenConnection(); // PHẢI GỌI Ở ĐÂY
                using (SqlCommand command = new SqlCommand(sql, _connection))
                {
                    if (parameters != null)
                    {
                        for (int i = 0; i < parameters.Count; i++)
                        {
                            command.Parameters.AddWithValue($"@{i}", parameters[i] ?? DBNull.Value);
                        }
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi ExecuteQueryTable: " + ex.Message);
            }
            finally
            {
                CloseConnection();
            }
            return dt;
        }
            

        public static void ExecuteNonQuery(string sql, List<object> parameters)
        {
            try
            {
                // 1. Phải gọi OpenConnection để khởi tạo _connection từ _connectionString
                OpenConnection();

                // 2. Truyền _connection vào SqlCommand
                using (SqlCommand command = new SqlCommand(sql, _connection))
                {
                    if (parameters != null)
                    {
                        int i = -1;
                        parameters.ForEach((prm) =>
                        {
                            i++;
                            command.Parameters.AddWithValue($"@{i}", prm ?? DBNull.Value);
                        });
                    }
                    // 3. Thực thi lệnh
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi ExecuteNonQuery: " + ex.Message);
            }
            finally
            {
                CloseConnection();
            }
        }

        public static string? CloseConnection()
        {
            try
            {
                if (_connection != null && _connection.State != ConnectionState.Closed)
                {
                    _connection.Close();
                }
                return null;
            }
            catch (SqlException ex)
            {
                return ex.Message;
            }
        }
        public static object? ExecuteScalar(string sql, List<object>? parameters = null)
        {
            try
            {
                OpenConnection();
                // Dùng _connection (có dấu gạch dưới) để đúng với khai báo của bạn
                using (SqlCommand command = new SqlCommand(sql, _connection))
                {
                    if (parameters != null)
                    {
                        int i = -1;
                        parameters.ForEach(prm =>
                        {
                            i++;
                            command.Parameters.AddWithValue($"@{i}", prm ?? DBNull.Value);
                        });
                    }
                    return command.ExecuteScalar();
                }
            }
            catch (Exception)
            {
                return null;
            }
            finally
            {
                CloseConnection();
            }
        }


    }
}
