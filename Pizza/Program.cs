namespace Pizza
{
    public class Program
    {
        static void Main()
        {
            bool programFut = true;

            while (programFut)
            {
                Console.Clear();

                Console.WriteLine("=== PIZZA RENDELŐ ===");
                Console.WriteLine();

                bool sikeres =
                    Bejelentkezes.BejelentkezesInditas();

                if (!sikeres)
                {
                    Console.WriteLine("Sikertelen belépés!");
                    continue;
                }

                if (Adatok.bejelentkezveAdmin)
                {
                    Adminmenu.Menu();
                }
                else
                {
                    Felhasznalomenu.Menu();
                }

                Console.WriteLine();
                Console.WriteLine("Kijelentkezés...");
                Console.WriteLine("ENTER a folytatáshoz");
                Console.ReadLine();
            }
        }
    }
}

    // A feladatot készítette: Veres Blanka, Veréb Máté.