using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CechDobrodruhu.Tests
{
    public enum TypZbrane { Mec, Luk, Hul, Dyky }
    public enum TypBrneni { Latove, Kozene, Latkove }
    public enum TypZbozi { Lektvary, Zbrane, Brneni, Jidlo }

    [TestClass]
    public class ClenCechuTests
    {
        [TestMethod]
        public void ClenCechu_Konstruktor_SpravneVychoziHodnoty()
        {
            ClenCechu clen = new ClenCechu("Aragorn");

            Assert.AreEqual("Aragorn", clen.Jmeno);
            Assert.AreEqual(100, clen.Zdravi);
            Assert.AreEqual(50, clen.Energie);
            Assert.AreEqual(1, clen.Uroven);
            Assert.IsTrue(clen.JeAktivni);
        }

        [TestMethod]
        public void Jmeno_SetPrazdneNeboMezery_NeuloziSe()
        {
            ClenCechu clen = new ClenCechu("Aragorn");
            clen.Jmeno = "   ";

            Assert.AreEqual("Aragorn", clen.Jmeno); 
        }

        [TestMethod]
        public void Jmeno_SetPrilisDlouhe_NeuloziSe()
        {
            ClenCechu clen = new ClenCechu("Aragorn");
            clen.Jmeno = "JmenoKtereJeMocDlouhe";

            Assert.AreEqual("Aragorn", clen.Jmeno);
        }

        [TestMethod]
        public void Trenuj_KladnaHodnota_ZvysiEnergii()
        {
            ClenCechu clen = new ClenCechu("Aragorn");
            clen.PouzijSchopnostMimoZadani(-30);
            clen.Trenuj(20);

            Assert.AreEqual(40, clen.Energie);
        }

        [TestMethod]
        public void Trenuj_PrekroceniMaxima_ZastaviSeNa100()
        {
            ClenCechu clen = new ClenCechu("Aragorn");
            clen.Trenuj(100);

            Assert.AreEqual(100, clen.Energie);
        }

        [TestMethod]
        public void Trenuj_ZapornaHodnota_NicSeNestane()
        {
            ClenCechu clen = new ClenCechu("Aragorn");
            int puvodniEnergie = clen.Energie;
            clen.Trenuj(-10);

            Assert.AreEqual(puvodniEnergie, clen.Energie);
        }

        [TestMethod]
        public void UtrzZraneni_KladnaHodnota_SniziZdravi()
        {
            ClenCechu clen = new ClenCechu("Aragorn");
            clen.UtrzZraneni(30);

            Assert.AreEqual(70, clen.Zdravi);
            Assert.IsTrue(clen.JeAktivni);
        }

        [TestMethod]
        public void UtrzZraneni_VetsiNezZdravi_KlesneNaNuluAJeNeaktivni()
        {
            ClenCechu clen = new ClenCechu("Aragorn");
            clen.UtrzZraneni(150);

            Assert.AreEqual(0, clen.Zdravi);
            Assert.IsFalse(clen.JeAktivni);
        }

        [TestMethod]
        public void UtrzZraneni_ZapornaHodnota_NicSeNestane()
        {
            ClenCechu clen = new ClenCechu("Aragorn");
            clen.UtrzZraneni(-20);

            Assert.AreEqual(100, clen.Zdravi);
        }

        [TestMethod]
        public void Odpocivej_DoplniZdraviAEnergii()
        {
            ClenCechu clen = new ClenCechu("Aragorn");
            clen.UtrzZraneni(50);
            
            clen.Odpocivej();

            Assert.AreEqual(60, clen.Zdravi);
            Assert.AreEqual(55, clen.Energie);
        }
    }

    [TestClass]
    public class DobrodruhTests
    {
        [TestMethod]
        public void Dobrodruh_Konstruktor_SpravneNastaveni()
        {
            Dobrodruh d = new Dobrodruh("Legolas", "Hraničář", TypZbrane.Luk, TypBrneni.Kozene);

            Assert.AreEqual("Legolas", d.Jmeno);
            Assert.AreEqual("Hraničář", d.Povolani);
            Assert.AreEqual(0, d.Zkusenosti);
        }

        [TestMethod]
        public void Povolani_Neplatne_NeuloziSe()
        {
            Dobrodruh d = new Dobrodruh("Legolas", "Hraničář", TypZbrane.Luk, TypBrneni.Kozene);
            d.Povolani = "Kuchař";

            Assert.AreEqual("Hraničář", d.Povolani);
        }

        [TestMethod]
        public void PridejZkusenosti_KladnaHodnota_PricteZkusenosti()
        {
            Dobrodruh d = new Dobrodruh("Gimli", "Válečník", TypZbrane.Mec, TypBrneni.Latove);
            d.PridejZkusenosti(50);

            Assert.AreEqual(50, d.Zkusenosti);
            Assert.AreEqual(1, d.Uroven);
        }

        [TestMethod]
        public void PridejZkusenosti_PrekroceniHranice_ZvysiUroven()
        {
            Dobrodruh d = new Dobrodruh("Gimli", "Válečník", TypZbrane.Mec, TypBrneni.Latove);
            d.PridejZkusenosti(100);

            Assert.AreEqual(100, d.Zkusenosti);
            Assert.AreEqual(2, d.Uroven);
        }

        [TestMethod]
        public void PridejZkusenosti_ZapornaHodnota_NicSeNestane()
        {
            Dobrodruh d = new Dobrodruh("Gimli", "Válečník", TypZbrane.Mec, TypBrneni.Latove);
            d.PridejZkusenosti(-50);

            Assert.AreEqual(0, d.Zkusenosti);
        }

        [TestMethod]
        public void PouzijSchopnost_DostatekEnergie_VratiTrueASniziEnergii()
        {
            Dobrodruh d = new Dobrodruh("Gandalf", "Mág", TypZbrane.Hul, TypBrneni.Latkove);
            bool vysledek = d.PouzijSchopnost();

            Assert.IsTrue(vysledek);
            Assert.AreEqual(40, d.Energie);
        }

        [TestMethod]
        public void PouzijSchopnost_NedostatekEnergie_VratiFalseANicNespuli()
        {
            Dobrodruh d = new Dobrodruh("Gandalf", "Mág", TypZbrane.Hul, TypBrneni.Latkove);
            d.PouzijSchopnost(); d.PouzijSchopnost(); d.PouzijSchopnost(); d.PouzijSchopnost(); d.PouzijSchopnost();

            bool vysledek = d.PouzijSchopnost();

            Assert.IsFalse(vysledek);
            Assert.AreEqual(0, d.Energie);
        }
    }

    [TestClass]
    public class ObchodnikTests
    {
        [TestMethod]
        public void Obchodnik_Konstruktor3Parametry_SpravneNastaveni()
        {
            Obchodnik o = new Obchodnik("Kadet", TypZbozi.Lektvary, true);

            Assert.AreEqual("Kadet", o.Jmeno);
            Assert.AreEqual(TypZbozi.Lektvary, o.TypObchodu);
            Assert.IsTrue(o.MaSlevu);
            Assert.AreEqual(10, o.PocetPredmetu);
        }

        [TestMethod]
        public void Obchodnik_Konstruktor2Parametry_MaSlevuJeFalse()
        {
            Obchodnik o = new Obchodnik("Kadet", TypZbozi.Zbrane);

            Assert.IsFalse(o.MaSlevu);
        }

        [TestMethod]
        public void Prodej_SpravnyPocet_SniziPocetPredmetu()
        {
            Obchodnik o = new Obchodnik("Kadet", TypZbozi.Jidlo);
            o.Prodej(3);

            Assert.AreEqual(7, o.PocetPredmetu);
        }

        [TestMethod]
        public void Prodej_VetsiNezDostupny_NastaviNulu()
        {
            Obchodnik o = new Obchodnik("Kadet", TypZbozi.Jidlo);
            o.Prodej(15);

            Assert.AreEqual(0, o.PocetPredmetu);
        }

        [TestMethod]
        public void Prodej_ZapornaHodnota_NicSeNestane()
        {
            Obchodnik o = new Obchodnik("Kadet", TypZbozi.Jidlo);
            o.Prodej(-5);

            Assert.AreEqual(10, o.PocetPredmetu);
        }

        [TestMethod]
        public void DoplnZbozi_KladnaHodnota_ZvysiPocetPredmetu()
        {
            Obchodnik o = new Obchodnik("Kadet", TypZbozi.Brneni);
            o.DoplnZbozi(15);

            Assert.AreEqual(25, o.PocetPredmetu);
        }

        [TestMethod]
        public void DoplnZbozi_ZapornaHodnota_NicSeNestane()
        {
            Obchodnik o = new Obchodnik("Kadet", TypZbozi.Brneni);
            o.DoplnZbozi(-10);

            Assert.AreEqual(10, o.PocetPredmetu);
        }

        [TestMethod]
        public void Odpocivej_PrepsanaMetoda_ZvysiJenZdravi()
        {
            Obchodnik o = new Obchodnik("Kadet", TypZbozi.Brneni);
            o.UtrzZraneni(20);
            int puvodniEnergie = o.Energie;

            o.Odpocivej();

            Assert.AreEqual(85, o.Zdravi);
            Assert.AreEqual(puvodniEnergie, o.Energie);
        }
    }
}
