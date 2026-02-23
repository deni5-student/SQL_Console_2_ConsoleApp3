namespace SQL_Console_2_ConsoleApp3
{
    // Denne klasse indeholder små hjælpemetoder til Console input/output
    internal static class ConsoleHelper
    {
        // Venter på at brugeren trykker en tast
        public static void Pause()
        {
            Console.WriteLine("\nTryk på en tast...");
            Console.ReadKey();
        }

        // Læser en værdi fra konsollen og konverterer den til den rigtige datatype
        // colName   = kolonnenavnet (vises til brugeren)
        // sqlType   = SQL datatypen fx "int", "nvarchar", "datetime"
        // nullable  = om feltet må være tomt (NULL)
        public static object? ReadValueFromConsole(string colName, string sqlType, bool nullable)
        {
            Console.Write($"{colName} ({sqlType}){(nullable ? " [NULL ok]" : "")}: ");
            string input = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(input))
                return null;

            switch (sqlType.ToLower())
            {
                case "int":
                    if (int.TryParse(input, out int i)) return i;
                    Console.WriteLine("Ugyldigt int.");
                    return null;

                case "bigint":
                    if (long.TryParse(input, out long l)) return l;
                    Console.WriteLine("Ugyldigt bigint.");
                    return null;

                case "bit":
                    if (input == "0") return false;
                    if (input == "1") return true;
                    if (bool.TryParse(input, out bool b)) return b;
                    Console.WriteLine("Ugyldigt bit (brug 0/1/true/false).");
                    return null;

                case "decimal":
                case "numeric":
                case "money":
                case "smallmoney":
                    if (decimal.TryParse(input, out decimal d)) return d;
                    Console.WriteLine("Ugyldigt decimal.");
                    return null;

                case "datetime":
                case "datetime2":
                case "date":
                    if (DateTime.TryParse(input, out DateTime dt)) return dt;
                    Console.WriteLine("Ugyldig dato/tid (fx 2026-02-21).");
                    return null;

                default:
                    // nvarchar, varchar osv. returneres bare som tekst
                    return input;
            }
        }
    }
}