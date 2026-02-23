using Microsoft.Data.SqlClient;

namespace SQL_Console_2_ConsoleApp3
{
    internal class Program
    {
        // Disse tre felter er tilgængelige i hele Program klassen
        static string databaseNavn = "GameDB";
        static string sqlbruger = "sql_user";
        static string sqlpassword = "1234";

        static void Main(string[] args)
        {
            bool korer = true;

            while (korer)
            {
                Console.Clear();
                Console.WriteLine("+-----------------+");
                Console.WriteLine("|     Welcome     |");
                Console.WriteLine("+-----------------+");
                Console.WriteLine($"Database: {databaseNavn} | Bruger: {sqlbruger}");
                Console.WriteLine();
                Console.WriteLine("[1] Test forbindelse");
                Console.WriteLine("[2] Indstillinger");
                Console.WriteLine("[3] DB-menu");
                Console.WriteLine("[4] Afslut");

                string valg = Console.ReadLine() ?? "";

                switch (valg)
                {
                    case "1":
                        TestForbindelse();
                        Console.WriteLine("\nTryk på en tast...");
                        Console.ReadKey();
                        break;

                    case "2":
                        VisIndstillinger();
                        break;

                    case "3":
                        DatabaseManager.DbMenu(databaseNavn, sqlbruger, sqlpassword);
                        break;

                    case "4":
                        korer = false;
                        break;
                }
            }
        }

        // Forsøger at oprette forbindelse til databasen og viser om det lykkedes
        static void TestForbindelse()
        {
            string cs = $"Server=.\\SQLEXPRESS;Database={databaseNavn};User Id={sqlbruger};Password={sqlpassword};TrustServerCertificate=True;";

            Console.WriteLine($"\nForsøger at oprette forbindelse til: {databaseNavn}...");

            try
            {
                using SqlConnection connection = new SqlConnection(cs);
                connection.Open();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Forbindelse oprettet!");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Forbindelse fejlede: " + ex.Message);
                Console.ResetColor();
            }
        }

        // Lader brugeren skifte database, brugernavn og adgangskode
        static void VisIndstillinger()
        {
            Console.Clear();
            Console.WriteLine(" - - - - Indstillinger - - - - ");
            Console.WriteLine("[1] Skift database");
            Console.WriteLine("[2] Skift brugernavn og adgangskode");
            Console.WriteLine("[3] Tilbage til menu");

            string valg = Console.ReadLine() ?? "";

            switch (valg)
            {
                case "1":
                    Console.Write("Indtast databasenavn (fx GameDB): ");
                    databaseNavn = Console.ReadLine() ?? databaseNavn;
                    Console.WriteLine($"Database ændret til: {databaseNavn}");
                    Thread.Sleep(2000);
                    break;

                case "2":
                    Console.Write("Indtast SQL-brugernavn: ");
                    sqlbruger = Console.ReadLine() ?? sqlbruger;
                    Console.Write("Indtast SQL-adgangskode: ");
                    sqlpassword = Console.ReadLine() ?? sqlpassword;
                    Console.WriteLine($"Gemt! Bruger: {sqlbruger}");
                    Thread.Sleep(2000);
                    break;
            }
        }
    }
}