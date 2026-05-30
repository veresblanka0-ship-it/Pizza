using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pizza
{
    public static class Adatok
    {
        public static string[] pizzaNevek =
   {
        "Margherita",
        "Sonkás",
        "Gombás",
        "Szalámi",
        "Vegyes"
    };

        public static double[] pizzaArak =
        {
        2500,
        2900,
        2800,
        3000,
        3200
    };

        public static string[] alapanyagNevek =
        {
        "Liszt",
        "Paradicsomszousz",
        "Sajt",
        "Sonka",
        "Gomba",
        "Szalámi",
        "Paprika"
    };

        public static int[] keszlet =
        {
        50, 40, 30, 20, 25, 15, 35
    };

        public static string[] felhasznaloNevek =
        {
        "admin",
        "user"
    };

        public static string[] jelszavak =
        {
        "admin123",
        "1234"
    };

        public static bool[] adminE =
        {
        true,
        false
    };

        public static List<string> rendeltPizzaNevek = new List<string>();
        public static List<int> rendeltDarabok = new List<int>();
        public static List<double> rendeltArak = new List<double>();

        public static bool bejelentkezveAdmin = false;
    }
}

