using Microsoft.Data.SqlClient;

namespace SQL_Console_2_ConsoleApp3
{
    // Denne klasse håndterer oprettelse af database forbindelsen
    // Så vi kun skriver connection string ét sted
    internal static class SqlHelper
    {
        public static SqlConnection OpenConnection(string databaseNavn, string sqlbruger, string sqlpassword)
        {
            string cs = $"Server=.\\SQLEXPRESS;Database={databaseNavn};User Id={sqlbruger};Password={sqlpassword};TrustServerCertificate=True;";
            var conn = new SqlConnection(cs);
            conn.Open();
            return conn;
        }
    }
}