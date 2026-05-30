using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pizza
{
    public static class KeszletKezeles
    {
        public static void KeszletMegtekintes()
        {
            for (int i = 0; i < Adatok.alapanyagNevek.Length; i++)
            {
                Console.WriteLine(
                    Adatok.alapanyagNevek[i] +
                    ": " +
                    Adatok.keszlet[i]);
            }
        }

        public static void KeszletFeltoltes()
        {
            KeszletMegtekintes();

            Console.Write("Sorszám: ");
            int szam = int.Parse(Console.ReadLine());

            Console.Write("Új készlet: ");
            int uj = int.Parse(Console.ReadLine());

            Adatok.keszlet[szam - 1] = uj;
        }

        public static void UjAlapanyag()
        {
            Console.Write("Név: ");
            string nev = Console.ReadLine();

            Console.Write("Mennyiség: ");
            int db = int.Parse(Console.ReadLine());

            string[] ujNevek =
                new string[Adatok.alapanyagNevek.Length + 1];

            int[] ujKeszlet =
                new int[Adatok.keszlet.Length + 1];

            for (int i = 0; i < Adatok.alapanyagNevek.Length; i++)
            {
                ujNevek[i] = Adatok.alapanyagNevek[i];
                ujKeszlet[i] = Adatok.keszlet[i];
            }

            ujNevek[ujNevek.Length - 1] = nev;
            ujKeszlet[ujKeszlet.Length - 1] = db;

            Adatok.alapanyagNevek = ujNevek;
            Adatok.keszlet = ujKeszlet;
        }
    }
}
