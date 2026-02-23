using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.RegularExpressions;

namespace SQL_Console_2_ConsoleApp3
{
    // Denne klasse håndterer CRUD operationer på RÆKKER i tabeller
    // CREATE = GenericInsert
    // UPDATE = GenericUpdate
    // DELETE = GenericDelete
    internal static class CrudService
    {
        // Indsætter en ny række i en tabel
        public static void GenericInsert(string db, string user, string pw)
        {
            Console.Clear();
            Console.WriteLine(" - Generisk INSERT - ");
            Console.Write("Indtast tabelnavn: ");
            string table = Console.ReadLine() ?? "";

            if (!Regex.IsMatch(table, @"^[a-zA-Z0-9_]+$"))
            {
                Console.WriteLine("Ugyldigt tabelnavn!");
                return;
            }

            using SqlConnection conn = SqlHelper.OpenConnection(db, user, pw);

            // Hent metadata om kolonnerne i tabellen
            string metaSql = @"
SELECT 
    c.COLUMN_NAME,
    c.DATA_TYPE,
    c.IS_NULLABLE,
    COLUMNPROPERTY(object_id(c.TABLE_SCHEMA + '.' + c.TABLE_NAME), c.COLUMN_NAME, 'IsIdentity') AS IsIdentity
FROM INFORMATION_SCHEMA.COLUMNS c
WHERE c.TABLE_NAME = @TableName
ORDER BY c.ORDINAL_POSITION;";

            using SqlCommand metaCmd = new SqlCommand(metaSql, conn);
            metaCmd.Parameters.AddWithValue("@TableName", table);

            var columns = new List<(string Name, string Type, bool IsNullable, bool IsIdentity)>();

            using (SqlDataReader r = metaCmd.ExecuteReader())
            {
                while (r.Read())
                {
                    columns.Add((
                        r.GetString(0),
                        r.GetString(1),
                        string.Equals(r.GetString(2), "YES", StringComparison.OrdinalIgnoreCase),
                        r.GetInt32(3) == 1
                    ));
                }
            }

            if (columns.Count == 0)
            {
                Console.WriteLine("Tabellen findes ikke (eller ingen kolonner fundet). ");
                return;
            }

            // Spring identity-kolonner over (fx Id - den sætter SQL selv)
            var insertCols = columns.Where(c => !c.IsIdentity).ToList();

            if (insertCols.Count == 0)
            {
                Console.WriteLine("Ingen indsætbare kolonner (kun identity). ");
                return;
            }

            Console.WriteLine("\nIndtast værdier (tom = NULL hvor tilladt)\n");

            var colNamesSql = new List<string>();
            var paramNamesSql = new List<string>();
            using SqlCommand insertCmd = new SqlCommand();
            insertCmd.Connection = conn;

            foreach (var col in insertCols)
            {
                if (!Regex.IsMatch(col.Name, @"^[a-zA-Z0-9_]+$"))
                    continue;

                object? value = ConsoleHelper.ReadValueFromConsole(col.Name, col.Type, col.IsNullable);

                // Hvis feltet ikke må være NULL, bliv ved med at spørge
                while (value is null && !col.IsNullable)
                {
                    Console.WriteLine("Denne kolonne må ikke være NULL. Prøv igen.");
                    value = ConsoleHelper.ReadValueFromConsole(col.Name, col.Type, col.IsNullable);
                }

                string paramNavn = "@p_" + col.Name;
                colNamesSql.Add($"[{col.Name}]");
                paramNamesSql.Add(paramNavn);
                insertCmd.Parameters.AddWithValue(paramNavn, value ?? DBNull.Value);
            }

            insertCmd.CommandText = $"INSERT INTO [{table}] ({string.Join(", ", colNamesSql)}) VALUES ({string.Join(", ", paramNamesSql)});";

            try
            {
                int rows = insertCmd.ExecuteNonQuery();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(rows == 1 ? "\nRække indsat!" : "\nIngen række indsat.");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nINSERT fejlede: " + ex.Message);
                Console.ResetColor();
            }
        }

        // Opdaterer én kolonne på én bestemt række
        public static void GenericUpdate(string db, string user, string pw)
        {
            Console.Clear();
            Console.WriteLine(" - Generisk UPDATE - ");
            Console.Write("Indtast tabelnavn: ");
            string table = Console.ReadLine() ?? "";

            if (!Regex.IsMatch(table, @"^[a-zA-Z0-9_]+$"))
            {
                Console.WriteLine("Ugyldigt tabelnavn!");
                return;
            }

            using SqlConnection conn = SqlHelper.OpenConnection(db, user, pw);

            // Find primary key kolonnen
            string pkSql = @"
SELECT COLUMN_NAME
FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE
WHERE OBJECTPROPERTY(OBJECT_ID(CONSTRAINT_SCHEMA + '.' + CONSTRAINT_NAME), 'IsPrimaryKey') = 1
AND TABLE_NAME = @table";

            using SqlCommand pkCmd = new SqlCommand(pkSql, conn);
            pkCmd.Parameters.AddWithValue("@table", table);
            object? pkResult = pkCmd.ExecuteScalar();

            if (pkResult == null)
            {
                Console.WriteLine("Primary key ikke fundet!");
                return;
            }

            string pk = pkResult.ToString()!;

            Console.Write($"Indtast {pk} på rækken: ");
            object? idValue = ConsoleHelper.ReadValueFromConsole(pk, "int", false);
            if (idValue == null)
            {
                Console.WriteLine("Ugyldigt id.");
                return;
            }

            // Hent alle kolonner så brugeren kan vælge hvilken der skal opdateres
            string colSql = @"
SELECT COLUMN_NAME, DATA_TYPE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = @table";

            using SqlCommand colCmd = new SqlCommand(colSql, conn);
            colCmd.Parameters.AddWithValue("@table", table);

            var columns = new List<(string Name, string Type)>();
            using (var reader = colCmd.ExecuteReader())
                while (reader.Read())
                    columns.Add((reader.GetString(0), reader.GetString(1)));

            if (columns.Count == 0)
            {
                Console.WriteLine("Ingen kolonner fundet.");
                return;
            }

            Console.WriteLine("\nKolonner:");
            for (int i = 0; i < columns.Count; i++)
                Console.WriteLine($"{i + 1}. {columns[i].Name} ({columns[i].Type})");

            Console.Write("Vælg kolonne nr: ");
            if (!int.TryParse(Console.ReadLine(), out int index) || index < 1 || index > columns.Count)
            {
                Console.WriteLine("Ugyldigt valg.");
                return;
            }

            var chosen = columns[index - 1];
            object? newValue = ConsoleHelper.ReadValueFromConsole(chosen.Name, chosen.Type, true);

            if (newValue == null)
            {
                Console.WriteLine("Ugyldig værdi.");
                return;
            }

            string updateSql = $"UPDATE [{table}] SET [{chosen.Name}] = @value WHERE [{pk}] = @id";
            using SqlCommand updateCmd = new SqlCommand(updateSql, conn);
            updateCmd.Parameters.AddWithValue("@value", newValue);
            updateCmd.Parameters.AddWithValue("@id", idValue);

            int rows = updateCmd.ExecuteNonQuery();

            if (rows == 0)
                Console.WriteLine("Ingen række opdateret.");
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Række opdateret!");
                Console.ResetColor();
            }
        }

        // Sletter én bestemt række ud fra primary key
        public static void GenericDelete(string db, string user, string pw)
        {
            Console.Clear();
            Console.WriteLine(" - Generisk DELETE - ");
            Console.Write("Indtast tabelnavn: ");
            string table = Console.ReadLine() ?? "";

            if (!Regex.IsMatch(table, @"^[a-zA-Z0-9_]+$"))
            {
                Console.WriteLine("Ugyldigt tabelnavn!");
                return;
            }

            using SqlConnection conn = SqlHelper.OpenConnection(db, user, pw);

            // Find primary key kolonnen
            string pkSql = @"
SELECT COLUMN_NAME
FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE
WHERE OBJECTPROPERTY(OBJECT_ID(CONSTRAINT_SCHEMA + '.' + CONSTRAINT_NAME), 'IsPrimaryKey') = 1
AND TABLE_NAME = @table";

            using SqlCommand pkCmd = new SqlCommand(pkSql, conn);
            pkCmd.Parameters.AddWithValue("@table", table);
            object? pkResult = pkCmd.ExecuteScalar();

            if (pkResult == null)
            {
                Console.WriteLine("Kunne ikke finde primary key!");
                return;
            }

            string pk = pkResult.ToString()!;

            Console.Write($"Indtast {pk} der skal slettes: ");
            string value = Console.ReadLine() ?? "";

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Er du sikker? (skriv JA): ");
            Console.ResetColor();

            if (Console.ReadLine() != "JA")
            {
                Console.WriteLine("Annulleret.");
                return;
            }

            string deleteSql = $"DELETE FROM [{table}] WHERE [{pk}] = @value";
            using SqlCommand delCmd = new SqlCommand(deleteSql, conn);
            delCmd.Parameters.AddWithValue("@value", value);

            int rows = delCmd.ExecuteNonQuery();

            if (rows == 0)
                Console.WriteLine("Ingen række slettet.");
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Række slettet!");
                Console.ResetColor();
            }
        }
    }
}
