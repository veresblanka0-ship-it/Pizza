using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pizza
{
    public static class Bejelentkezes
    {
        public static bool BejelentkezesInditas()
        {
            bool sikeres = false;
            int kiserlet = 0;

            while (kiserlet < 3 && !sikeres)
            {
                Console.Write("Felhasználónév: ");
                string nev = Console.ReadLine();

                Console.Write("Jelszó: ");
                string jelszo = Console.ReadLine();

                for (int i = 0; i < Adatok.felhasznaloNevek.Length; i++)
                {
                    if (Adatok.felhasznaloNevek[i] == nev &&
                        Adatok.jelszavak[i] == jelszo)
                    {
                        sikeres = true;
                        Adatok.bejelentkezveAdmin = Adatok.adminE[i];

                        Console.WriteLine("Sikeres bejelentkezés!");
                        break;
                    }
                }

                if (!sikeres)
                {
                    kiserlet++;
                    Console.WriteLine("Hibás adatok!");
                }
            }

            return sikeres;
        }
    }
}
