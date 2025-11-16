using Microsoft.Data.SqlClient;

namespace RoadSafetyApp
{
    public static class Database
    {
        public static string ConnectionString =
    "Server=ABYL\\MSSQLSERVER01;Database=RoadSafetyInspection;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
