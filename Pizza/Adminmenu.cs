using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pizza
{
    public static class Adminmenu
    {
        public static void Menu()
        {
            bool fut = true;

            while (fut)
            {
                Console.WriteLine();
                Console.WriteLine("1. Készlet");
                Console.WriteLine("2. Feltöltés");
                Console.WriteLine("3. Új alapanyag");
                Console.WriteLine("0. Kilépés");

                string v = Console.ReadLine();

                switch (v)
                {
                    case "1":
                        KeszletKezeles.KeszletMegtekintes();
                        break;

                    case "2":
                        KeszletKezeles.KeszletFeltoltes();
                        break;

                    case "3":
                        KeszletKezeles.UjAlapanyag();
                        break;

                    case "0":
                        fut = false;
                        break;
                }
            }
        }
    }
}
