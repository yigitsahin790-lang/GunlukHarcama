using Microsoft.Data.SqlClient;

namespace HarcamaTakip.Classes;

public class DatabaseConnection
{
    private static string? _connectionString;

    public static string ConnectionString
    {
        get
        {
            if (string.IsNullOrEmpty(_connectionString))
            {
                _connectionString = "Server=(localdb)\MSSQLLocalDB;Database=HarcamaTakipDB;Trusted_Connection=True;TrustServerCertificate=True;";
            }
            return _connectionString;
        }
        set => _connectionString = value;
    }

    public static SqlConnection GetConnection()
    {
        return new SqlConnection(ConnectionString);
    }

    public static void TestConnection()
    {
        using var conn = GetConnection();
        conn.Open();
    }
}
