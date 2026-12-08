using Microsoft.Data.SqlClient;

namespace LostAndFoundDesktop.Repo;

public class DatabaseConnection
{
    private string connectionString =
        @"Server=DESKTOP-NEJCMI8\SQLEXPRESS;Database=LostAndFoundDB;Trusted_Connection=True;TrustServerCertificate=True;";

    public SqlConnection GetConnection()
    {
        SqlConnection connection = new SqlConnection(connectionString);
        return connection;
    }

    public void TestConnection()
    {
        SqlConnection connection = GetConnection();
        connection.Open();
        connection.Close();
    }
}
