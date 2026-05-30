using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pizza
{
    public static class Felhasznalomenu
    {
        public static void Menu()
        {
            bool fut = true;

            while (fut)
            {
                Console.WriteLine();
                Console.WriteLine("1. Pizza lista");
                Console.WriteLine("2. Pizza rendelés");
                Console.WriteLine("3. Rendelésem");
                Console.WriteLine("4. Rendelés leadása");
                Console.WriteLine("0. Kilépés");

                string v = Console.ReadLine();

                switch (v)
                {
                    case "1":
                        PizzaKezeles.PizzaLista();
                        break;

                    case "2":
                        PizzaKezeles.PizzaRendeles();
                        break;

                    case "3":
                        PizzaKezeles.RendelesLista();
                        break;

                    case "4":
                        PizzaKezeles.RendelesLeadas();
                        break;

                    case "0":
                        fut = false;
                        break;
                }
            }
        }
    }
}
