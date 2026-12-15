
using System.Data.SqlClient;

namespace SistemPerpustakaan
{
    internal class Koneksi
    {
        private static readonly string connectionString =
            @"Data Source=.\SQLEXPRESS;
              Initial Catalog=DB_PerpusDigital;
              Integrated Security=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
