using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pizza.Unit.Tests
{
    public class PizzaTesztek
    {
        [Fact]
        public void PizzaNevek_OtElemu()
        {
            Assert.Equal(5, Adatok.pizzaNevek.Length);
        }

        [Fact]
        public void PizzaArak_OtElemu()
        {
            Assert.Equal(5, Adatok.pizzaArak.Length);
        }

        [Fact]
        public void ElsoPizza_Margherita()
        {
            Assert.Equal("Margherita", Adatok.pizzaNevek[0]);
        }

        [Fact]
        public void SonkasPizzaAra_2900Ft()
        {
            Assert.Equal(2900, Adatok.pizzaArak[1]);
        }

        [Fact]
        public void AdminFelhasznalo_AdminJoggalRendelkezik()
        {
            Assert.True(Adatok.adminE[0]);
        }

        [Fact]
        public void UserFelhasznalo_NemAdmin()
        {
            Assert.False(Adatok.adminE[1]);
        }

        [Fact]
        public void RendelesLeadas_UritiAKosarat()
        {
            Adatok.rendeltPizzaNevek.Add("Margherita");
            Adatok.rendeltDarabok.Add(2);
            Adatok.rendeltArak.Add(5000);

            PizzaKezeles.RendelesLeadas();

            Assert.Empty(Adatok.rendeltPizzaNevek);
            Assert.Empty(Adatok.rendeltDarabok);
            Assert.Empty(Adatok.rendeltArak);
        }

        [Fact]
        public void AlapanyagokEsKeszletTomb_AzonosHosszu()
        {
            Assert.Equal(
                Adatok.alapanyagNevek.Length,
                Adatok.keszlet.Length);
        }
    }
}
