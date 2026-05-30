using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pizza
{
    public static class PizzaKezeles
    {
        public static void PizzaLista()
        {
            for (int i = 0; i < Adatok.pizzaNevek.Length; i++)
            {
                Console.WriteLine(
                    (i + 1) + ". " +
                    Adatok.pizzaNevek[i] +
                    " - " +
                    Adatok.pizzaArak[i] +
                    " Ft");
            }
        }

        public static void PizzaRendeles()
        {
            PizzaLista();

            Console.Write("Pizza száma: ");
            int szam = int.Parse(Console.ReadLine());

            Console.Write("Darab: ");
            int darab = int.Parse(Console.ReadLine());

            int index = szam - 1;

            Adatok.rendeltPizzaNevek.Add(
                Adatok.pizzaNevek[index]);

            Adatok.rendeltDarabok.Add(darab);

            Adatok.rendeltArak.Add(
                Adatok.pizzaArak[index] * darab);

            Console.WriteLine("Hozzáadva!");
        }

        public static void RendelesLista()
        {
            double osszeg = 0;

            for (int i = 0; i < Adatok.rendeltPizzaNevek.Count; i++)
            {
                Console.WriteLine(
                    Adatok.rendeltPizzaNevek[i] +
                    " x" +
                    Adatok.rendeltDarabok[i]);

                osszeg += Adatok.rendeltArak[i];
            }

            Console.WriteLine("Összeg: " + osszeg + " Ft");
        }

        public static void RendelesLeadas()
        {
            Console.WriteLine("Rendelés leadva!");

            Adatok.rendeltPizzaNevek.Clear();
            Adatok.rendeltDarabok.Clear();
            Adatok.rendeltArak.Clear();
        }
    }
}
