using Microsoft.Data.SqlClient;
namespace Biblioteca.Data
{
    public class ConexionDB
    {
        private readonly string connectionString = 
            "Server=.\\SQLEXPRESS;" + "Database=A2026_BDD2_BIBLIOTECA_DB;" + "Trusted_Connection=True;" + "TrustServerCertificate=True;";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    await connection.OpenAsync();
                    return true;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error SQL: " + ex.Message);
                return false;
            }
        }

    }
}