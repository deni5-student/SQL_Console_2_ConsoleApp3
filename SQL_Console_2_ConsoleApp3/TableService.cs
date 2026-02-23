using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.RegularExpressions;

namespace SQL_Console_2_ConsoleApp3
{
    // Denne klasse håndterer operationer på SELVE TABELLERNE
    // - VisTabeller
    // - OpretTabel
    // - VisTabelIndhold (READ)
    // - SletTabel
    internal static class TableService
    {
        public static void VisTabeller(string db, string user, string pw)
        {
            Console.Clear();
            Console.WriteLine(" - - - Tabeller - - - ");

            using SqlConnection conn = SqlHelper.OpenConnection(db, user, pw);

            const string sql = @"
SELECT TABLE_SCHEMA, TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_SCHEMA, TABLE_NAME;";

            using SqlCommand cmd = new SqlCommand(sql, conn);
            using SqlDataReader r = cmd.ExecuteReader();

            int count = 0;
            while (r.Read())
            {
                count++;
                Console.WriteLine($"{count}. {r.GetString(0)}.{r.GetString(1)}");
            }

            if (count == 0)
                Console.WriteLine("Ingen tabeller fundet.");
        }

        public static void OpretTabel(string db, string user, string pw)
        {
            Console.Clear();
            Console.WriteLine(" - Opret tabel - ");
            Console.Write("Indtast tabelnavn (kun bogstaver/tal/_): ");
            string table = Console.ReadLine() ?? "";

            if (!Regex.IsMatch(table, @"^[a-zA-Z0-9_]+$"))
            {
                Console.WriteLine("Ugyldigt tabelnavn!");
                return;
            }

            Console.WriteLine("\nDu får en standard-tabel med: Id (IDENTITY, PK) og Name (nvarchar(100), NOT NULL)");
            Console.Write("Vil du oprette den? (JA): ");
            if (Console.ReadLine() != "JA")
            {
                Console.WriteLine("Annulleret.");
                return;
            }

            using SqlConnection conn = SqlHelper.OpenConnection(db, user, pw);

            string sql = $@"
CREATE TABLE [{table}] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name] NVARCHAR(100) NOT NULL
);";

            try
            {
                using SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nTabel oprettet!");
                Console.ResetColor();
            }
            catch (SqlException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nCREATE TABLE fejlede: " + ex.Message);
                Console.ResetColor();
            }
        }

        public static void SletTabel(string db, string user, string pw)
        {
            Console.Clear();
            Console.WriteLine(" - Slet tabel - ");
            Console.Write("Indtast tabelnavn: ");
            string table = Console.ReadLine() ?? "";

            if (!Regex.IsMatch(table, @"^[a-zA-Z0-9_]+$"))
            {
                Console.WriteLine("Ugyldigt tabelnavn!");
                return;
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"Er du sikker på du vil slette '{table}'? (skriv JA): ");
            Console.ResetColor();

            if (Console.ReadLine() != "JA")
            {
                Console.WriteLine("Annulleret.");
                return;
            }

            using SqlConnection conn = SqlHelper.OpenConnection(db, user, pw);

            string sql = $"DROP TABLE [{table}];";

            try
            {
                using SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nTabel slettet!");
                Console.ResetColor();
            }
            catch (SqlException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nDROP TABLE fejlede: " + ex.Message);
                Console.ResetColor();
            }
        }

        public static void VisTabelIndhold(string db, string user, string pw)
        {
            Console.Clear();
            Console.WriteLine(" - Vis tabel indhold - ");
            Console.Write("Indtast tabelnavn: ");
            string table = Console.ReadLine() ?? "";

            if (!Regex.IsMatch(table, @"^[a-zA-Z0-9_]+$"))
            {
                Console.WriteLine("Ugyldigt tabelnavn!");
                return;
            }

            using SqlConnection conn = SqlHelper.OpenConnection(db, user, pw);

            // Top 100 så console ikke spammes
            string sql = $"SELECT TOP (100) * FROM [{table}];";

            try
            {
                using SqlCommand cmd = new SqlCommand(sql, conn);
                using SqlDataReader r = cmd.ExecuteReader();

                if (!r.HasRows)
                {
                    Console.WriteLine("\nIngen rækker fundet.");
                    return;
                }

                // Header
                int fieldCount = r.FieldCount;
                for (int i = 0; i < fieldCount; i++)
                {
                    Console.Write(r.GetName(i));
                    if (i < fieldCount - 1) Console.Write(" | ");
                }
                Console.WriteLine();
                Console.WriteLine(new string('-', Math.Min(120, 6 * fieldCount + 20)));

                // Rows
                int rowCount = 0;
                while (r.Read())
                {
                    rowCount++;
                    for (int i = 0; i < fieldCount; i++)
                    {
                        object val = r.IsDBNull(i) ? "NULL" : r.GetValue(i);
                        string s = val.ToString() ?? "";
                        if (s.Length > 40) s = s.Substring(0, 40) + "…";
                        Console.Write(s);
                        if (i < fieldCount - 1) Console.Write(" | ");
                    }
                    Console.WriteLine();
                }

                Console.WriteLine($"\nViste {rowCount} række(r) (max 100). ");
            }
            catch (SqlException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nSELECT fejlede: " + ex.Message);
                Console.ResetColor();
            }
        }
    }
}
