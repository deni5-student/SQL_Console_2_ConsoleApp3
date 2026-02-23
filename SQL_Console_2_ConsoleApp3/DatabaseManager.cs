using Microsoft.Data.SqlClient;
using System.Data;

namespace SQL_Console_2_ConsoleApp3
{
    // Denne klasse viser DB-menuen og kalder de rigtige metoder
    // i TableService og CrudService afhængig af hvad brugeren vælger
    internal static class DatabaseManager
    {
        public static void DbMenu(string db, string user, string pw)
        {
            bool korer = true;

            while (korer)
            {
                Console.Clear();
                Console.WriteLine(" - - - - DB MENU - - - - ");
                Console.WriteLine($"Database: {db}");
                Console.WriteLine();
                Console.WriteLine("[1] Vis alle tabeller");
                Console.WriteLine("[2] Opret ny tabel");
                Console.WriteLine("[3] Indsæt række i tabel  (CREATE)");
                Console.WriteLine("[4] Vis tabel indhold     (READ)");
                Console.WriteLine("[5] Rediger række i tabel (UPDATE)");
                Console.WriteLine("[6] Slet række i tabel    (DELETE)");
                Console.WriteLine("[7] Slet tabel");
                Console.WriteLine("[8] Tilbage til hovedmenu");

                string valg = Console.ReadLine() ?? "";

                switch (valg)
                {
                    case "1":
                        TableService.VisTabeller(db, user, pw);
                        ConsoleHelper.Pause();
                        break;

                    case "2":
                        TableService.OpretTabel(db, user, pw);
                        ConsoleHelper.Pause();
                        break;

                    case "3":
                        CrudService.GenericInsert(db, user, pw);
                        ConsoleHelper.Pause();
                        break;

                    case "4":
                        TableService.VisTabelIndhold(db, user, pw);
                        ConsoleHelper.Pause();
                        break;

                    case "5":
                        CrudService.GenericUpdate(db, user, pw);
                        ConsoleHelper.Pause();
                        break;

                    case "6":
                        CrudService.GenericDelete(db, user, pw);
                        ConsoleHelper.Pause();
                        break;

                    case "7":
                        TableService.SletTabel(db, user, pw);
                        ConsoleHelper.Pause();
                        break;

                    case "8":
                        korer = false;
                        break;
                }
            }
        }
    }
}