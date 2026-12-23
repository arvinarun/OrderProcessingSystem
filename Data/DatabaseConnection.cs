using System.Configuration;
using System.Data.SqlClient;

namespace OrderProcessingSystem.Data
{
    public class DatabaseConnection
    {
        private static readonly string connectionString =
            ConfigurationManager.ConnectionStrings["DBConnection"].ConnectionString;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}