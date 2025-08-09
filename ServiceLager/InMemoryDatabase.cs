using BookTravelersEntiteter;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceLagerKontroller
{
    public class InMemoryDatabase
    {
        public List<Betalning> Betalningar = new List<Betalning>();
        public List<Böcker> Böckers = new List<Böcker>();
        public List<Maskin> Maskiner = new List<Maskin>();
        public List<MaskinAnsvarig> MaskinAnsvariga = new List<MaskinAnsvarig>();
        public List<Resenärer> Resenär = new List<Resenärer>();



        public void Seed()
        {

            #region Maskinansvarig1

            MaskinAnsvarig MaskinAnsvarig1 = new MaskinAnsvarig();

            MaskinAnsvarig1.Förnamn = "John";
            MaskinAnsvarig1.Efternamn = "Loftus";
            MaskinAnsvarig1.AnställningsID = 1111;

            MaskinAnsvariga.Add(MaskinAnsvarig1);

            #endregion

            #region MaskinAnsvarig2

            MaskinAnsvarig MaskinAnsvarig2 = new MaskinAnsvarig();

            MaskinAnsvarig2.Förnamn = "Gabriel";
            MaskinAnsvarig2.Efternamn = "Salas";
            MaskinAnsvarig2.AnställningsID = 222;

            MaskinAnsvariga.Add(MaskinAnsvarig2);

            #endregion

            #region MaskinAnsvarig3

            MaskinAnsvarig MaskinAnsvarig3 = new MaskinAnsvarig();

            MaskinAnsvarig3.Förnamn = "Steffanie";
            MaskinAnsvarig3.Efternamn = "Strokit";
            MaskinAnsvarig3.AnställningsID = 3333;

            MaskinAnsvariga.Add(MaskinAnsvarig3);

            #endregion

            #region Maskin
            Maskin maskin1 = new Maskin();

            maskin1.PositionsID = 9;
            maskin1.AntalPlatser = 10;
            maskin1.Lösenord = 123456;

            Maskiner.Add(maskin1);


            #endregion

            #region Maski2
            Maskin maskin2 = new Maskin();

            maskin2.PositionsID = 5;
            maskin2.AntalPlatser = 10;
            maskin2.Lösenord = 123;
            
            Maskiner.Add(maskin2);

            #endregion

            #region Maskin
            Maskin maskin3 = new Maskin();

            maskin3.PositionsID = 3;
            maskin3.AntalPlatser = 10;
            maskin3.Lösenord = 1256;

            Maskiner.Add(maskin3);

            #endregion



            #region Resenär1

            Resenärer Resenär1 = new Resenärer();
            
            Resenär1.Förnamn = "Mohamad";
            Resenär1.Efternamn = "Hammudeh";
            Resenär1.Epost = "Mohamed@Hotmail.com";
            Resenär1.Telnr = "0737463299";

          

            Resenär.Add(Resenär1);
            #endregion

            #region Resenär2

            Resenärer Resenär2 = new Resenärer();
            Resenär2.Förnamn = "Khalid";
            Resenär2.Efternamn = "Hassan";
            Resenär2.Epost = "Khalid@Hotmail.com";
            Resenär2.Telnr = "0734547678";

            Resenär.Add(Resenär2);

            #endregion

            #region Resenär3

            Resenärer Resenär3 = new Resenärer();

            Resenär3.Förnamn = "Melisa";
            Resenär3.Efternamn = "Zengil";
            Resenär3.Epost = "Melisa@hotmail.com";
            Resenär3.Telnr = "0734553987";

            Resenär.Add(Resenär3);
            #endregion

            #region Resenär4

            Resenärer Resenär4 = new Resenärer();
            

            Resenär4.Förnamn = "Louisa";
            Resenär4.Efternamn = "Barsom";
            Resenär4.Epost = "Louisa@hotmail.com";
            Resenär4.Telnr = " 0732837735";
            Resenär.Add(Resenär4);

            #endregion

            #region Prenumeration1
            Betalning prenumeration1 = new Betalning();

            prenumeration1.StartDatum = DateTime.Now;
            prenumeration1.SlutDatum = DateTime.Now.AddDays(30);
            prenumeration1.Pris = 99;
            prenumeration1.BetalningsId = 1;

            Betalningar.Add(prenumeration1);
            #endregion

            #region Prenumeration2
            Betalning prenumeration2 = new Betalning();

            prenumeration2.StartDatum = DateTime.Now;
            prenumeration2.SlutDatum = DateTime.Now.AddDays(30);
            prenumeration2.Pris = 99;
            prenumeration2.BetalningsId = 2;

            Betalningar.Add(prenumeration2);

            #endregion

            #region Prenumeration3
            Betalning prenumeration3 = new Betalning();

            prenumeration3.StartDatum = DateTime.Now;
            prenumeration3.SlutDatum = DateTime.Now.AddDays(30);
            prenumeration3.Pris = 99;
            prenumeration3.BetalningsId = 3;

            Betalningar.Add(prenumeration3);

            #endregion

            #region Prenumeration4
            Betalning prenumeration4 = new Betalning();

            prenumeration4.StartDatum = DateTime.Now;
            prenumeration4.SlutDatum = DateTime.Now.AddDays(30);
            prenumeration4.Pris = 99;
            prenumeration4.BetalningsId = 4;

            Betalningar.Add(prenumeration4);

            #endregion 

            #region Bok1

            Böcker Bok1 = new Böcker();

            Bok1.Titel = "Och så var de bara en: ";
            Bok1.Författare = "Agatha Christie";
            Bok1.Genre = "Drama";
            Bok1.Tillgänglig = true;

            Böckers.Add(Bok1);
            #endregion

            #region Bok2

            Böcker Bok2 = new Böcker();

            Bok2.Titel = "Mina drömmars stad: ";
            Bok2.Författare = "Per Anders Fogelström";
            Bok2.Genre = "Romantik";
            Bok2.Tillgänglig = false;

            Böckers.Add(Bok2);

            #endregion

            #region Bok3

            Böcker Bok3 = new Böcker();

            Bok3.Titel = "Slutet var bara början: ";
            Bok3.Författare = "Anders Nilsson";
            Bok3.Genre = "Deckare";
            Bok3.Tillgänglig = true;

            Böckers.Add(Bok3);


            #endregion

            #region Bok4

            Böcker Bok4 = new Böcker();

            Bok4.Titel = "Röd vinter: ";
            Bok4.Författare = "Tom Clancy";
            Bok4.Genre = "Spännande";
            Bok4.Tillgänglig = true;

            Böckers.Add(Bok4);

            #endregion

            #region Bok5

            Böcker Bok5 = new Böcker();

            Bok5.Titel = "Domarens lista: ";
            Bok5.Författare = "John Grisham";
            Bok5.Genre = "Deckare";
            Bok5.Tillgänglig = false;

            Böckers.Add(Bok5);

            #endregion

            #region Bok6
            Böcker Bok6 = new Böcker();

            Bok6.Titel = "Systrarna";
            Bok6.Författare = "Jonas Hassen";
            Bok6.Genre = "Äventyr";
            Bok6.Tillgänglig = true;
            Böckers.Add(Bok6);
            #endregion

            #region Bok7

            Böcker Bok7 = new Böcker();

            Bok7.Titel = "Gruppen";
            Bok7.Författare = "Sigge Eklund";
            Bok7.Genre = "Drama";
            Bok7.Tillgänglig = true;

            Böckers.Add(Bok7);

            #endregion

            #region Bok8

            Böcker Bok8 = new Böcker();

            Bok8.Titel = "Lofoten";
            Bok8.Författare = "Lars Lerin";
            Bok8.Genre = "Spännande";
            Bok8.Tillgänglig = false;

            Böckers.Add(Bok8);

            #endregion

            #region Bok9

            Böcker Bok9 = new Böcker();
            Bok9.Titel = "Vintermåne";
            Bok9.Författare = "Anna Jansson";
            Bok9.Genre = "Deckare";
            Bok9.Tillgänglig = true;
            Böckers.Add(Bok9);

            #endregion

            #region Bok10

            Böcker Bok10 = new Böcker();
            Bok10.Titel = "Dödslistan";
            Bok10.Författare = "Anna Jansson";
            Bok10.Genre = "Deckare";
            Bok10.Tillgänglig = true;
            Böckers.Add(Bok10);

            #endregion

            #region Bok11

            Böcker Bok11 = new Böcker();
            Bok11.Titel = "Grupp 61";
            Bok11.Författare = "Anders Jalli";
            Bok11.Genre = "Spionroman";
            Bok11.Tillgänglig = true;
            Böckers.Add(Bok11);

            #endregion

            #region Bok12

            Böcker Bok12 = new Böcker();
            Bok12.Titel = "Grupp 61";
            Bok12.Författare = "Anders Jalli";
            Bok12.Genre = "Spionroman";
            Bok12.Tillgänglig = true;
            Böckers.Add(Bok12);

            #endregion

            #region Bok13

            Böcker Bok13 = new Böcker();
            Bok13.Titel = "Dödslistan";
            Bok13.Författare = "Anna Jansson";
            Bok13.Genre = "Deckare";
            Bok13.Tillgänglig = true;
            Böckers.Add(Bok13);

            #endregion

            #region Bok14

            Böcker Bok14 = new Böcker();
            Bok14.Titel = "Grupp 61";
            Bok14.Författare = "Anders Jalli";
            Bok14.Genre = "Spionroman";
            Bok14.Tillgänglig = false;
            Böckers.Add(Bok14);

            #endregion

            #region Bok15

            Böcker Bok15 = new Böcker();
            Bok15.Titel = "Grupp 61";
            Bok15.Författare = "Anders Jalli";
            Bok15.Genre = "Spionroman";
            Bok15.Tillgänglig = true;
            Böckers.Add(Bok15);

            #endregion

            #region Bok16
            Böcker Bok16 = new Böcker();
            Bok16.Titel = "Gruppen";
            Bok16.Författare = "Sigge Eklund";
            Bok16.Genre = "Drama";
            Bok16.Tillgänglig = true;

            Böckers.Add(Bok16);
            #endregion

            #region Bok7

            Böcker Bok17 = new Böcker();

            Bok17.Titel = "Gruppen";
            Bok17.Författare = "Sigge Eklund";
            Bok17.Genre = "Drama";
            Bok17.Tillgänglig = true;

            Böckers.Add(Bok17);

            #endregion

            #region Bok18

            Böcker Bok18 = new Böcker();

            Bok18.Titel = "Lofoten";
            Bok18.Författare = "Lars Lerin";
            Bok18.Genre = "Spännande";
            Bok18.Tillgänglig = false;

            Böckers.Add(Bok18);

            #endregion

            #region Bok19

            Böcker Bok19 = new Böcker();
            Bok19.Titel = "Vintermåne";
            Bok19.Författare = "Anna Jansson";
            Bok19.Genre = "Deckare";
            Bok19.Tillgänglig = true;
            Böckers.Add(Bok19);

            #endregion

            #region
            Böcker Bok20 = new Böcker();

            Bok20.Titel = "Mina drömmars stad: ";
            Bok20.Författare = "Per Anders Fogelström";
            Bok20.Genre = "Romantik";
            Bok20.Tillgänglig = false;

            Böckers.Add(Bok20);

            #endregion

            #region
            Böcker Bok21 = new Böcker();

            Bok21.Titel = "Mina drömmars stad: ";
            Bok21.Författare = "Per Anders Fogelström";
            Bok21.Genre = "Romantik";
            Bok21.Tillgänglig = true;

            Böckers.Add(Bok21);

            #endregion

            #region Bok22

            Böcker Bok22 = new Böcker();

            Bok22.Titel = "Röd vinter: ";
            Bok22.Författare = "Tom Clancy";
            Bok22.Genre = "Spännande";
            Bok22.Tillgänglig = true;

            Böckers.Add(Bok22);

            #endregion

            #region Bok23

            Böcker Bok23 = new Böcker();

            Bok23.Titel = "Domarens lista: ";
            Bok23.Författare = "John Grisham";
            Bok23.Genre = "Deckare";
            Bok23.Tillgänglig = true;

            Böckers.Add(Bok23);

            #endregion

            #region Bok24
            Böcker Bok24 = new Böcker();

            Bok24.Titel = "Systrarna";
            Bok24.Författare = "Jonas Hassen";
            Bok24.Genre = "Äventyr";
            Bok24.Tillgänglig = true;
            Böckers.Add(Bok24);
            #endregion

            #region
            Böcker Bok25 = new Böcker();

            Bok25.Titel = "Mina drömmars stad: ";
            Bok25.Författare = "Per Anders Fogelström";
            Bok25.Genre = "Romantik";
            Bok25.Tillgänglig = false;

            Böckers.Add(Bok25);

            #endregion

            #region
            Böcker Bok26 = new Böcker();

            Bok26.Titel = "Mina drömmars stad: ";
            Bok26.Författare = "Per Anders Fogelström";
            Bok26.Genre = "Romantik";
            Bok26.Tillgänglig = true;

            Böckers.Add(Bok26);

            #endregion

            #region Bok27

            Böcker Bok27 = new Böcker();

            Bok27.Titel = "Röd vinter: ";
            Bok27.Författare = "Tom Clancy";
            Bok27.Genre = "Spännande";
            Bok27.Tillgänglig = true;

            Böckers.Add(Bok27);

            #endregion

            #region Bok28

            Böcker Bok28 = new Böcker();

            Bok28.Titel = "Domarens lista: ";
            Bok28.Författare = "John Grisham";
            Bok28.Genre = "Deckare";
            Bok28.Tillgänglig = true;

            Böckers.Add(Bok28);

            #endregion




            #region Sammankoppla Objekt

            Bok1.Maskinen = maskin1;
            maskin1.Böckerna = Bok1;
            Bok2.Maskinen = maskin1;
            maskin1.Böckerna = Bok2;
            Bok3.Maskinen = maskin1;
            maskin1.Böckerna = Bok3;
            Bok4.Maskinen = maskin1;
            maskin1.Böckerna = Bok4;
            Bok5.Maskinen = maskin2;
            maskin2.Böckerna = Bok5;
            Bok6.Maskinen = maskin2;
            maskin2.Böckerna = Bok6;
            Bok7.Maskinen = maskin2;
            maskin2.Böckerna = Bok7;
            Bok8.Maskinen = maskin2;
            maskin2.Böckerna = Bok8;
            Bok9.Maskinen = maskin3;
            maskin3.Böckerna = Bok9;
            Bok10.Maskinen = maskin3;
            maskin3.Böckerna = Bok10;
            Bok11.Maskinen = maskin2;
            maskin2.Böckerna = Bok11;
            Bok12.Maskinen = maskin3;
            maskin3.Böckerna = Bok12;
            Bok13.Maskinen = maskin2;
            maskin2.Böckerna = Bok13;
            Bok14.Maskinen = maskin3;
            maskin3.Böckerna = Bok14;
            Bok15.Maskinen = maskin1;
            maskin1.Böckerna = Bok15;
            Bok16.Maskinen = maskin2;
            maskin2.Böckerna = Bok16;
            Bok17.Maskinen = maskin3;
            maskin3.Böckerna = Bok17;
            Bok18.Maskinen = maskin3;
            maskin3.Böckerna = Bok18;
            Bok19.Maskinen = maskin3;
            maskin3.Böckerna = Bok19;
            Bok20.Maskinen = maskin3;
            maskin3.Böckerna = Bok20;
            Bok21.Maskinen = maskin3;
            maskin3.Böckerna = Bok21;
            Bok22.Maskinen = maskin2;
            maskin2.Böckerna = Bok22;
            Bok23.Maskinen = maskin2;
            maskin2.Böckerna = Bok23;
            Bok24.Maskinen = maskin2;
            maskin2.Böckerna = Bok24;
            Bok25.Maskinen = maskin1;
            maskin1.Böckerna = Bok25;
            Bok26.Maskinen = maskin1;
            maskin1.Böckerna = Bok26;
            Bok27.Maskinen = maskin1;
            maskin1.Böckerna = Bok27;
            Bok28.Maskinen = maskin1;
            maskin1.Böckerna = Bok28;
            MaskinAnsvarig1.Maskinen = maskin1;
            maskin1.MaskinAnsvariga = MaskinAnsvarig1;
            MaskinAnsvarig2.Maskinen = maskin2;
            maskin2.MaskinAnsvariga = MaskinAnsvarig2;
            MaskinAnsvarig3.Maskinen = maskin3;
            maskin3.MaskinAnsvariga = MaskinAnsvarig3;
            Resenär1.Prenumeration = prenumeration2;
            prenumeration2.Resenär = Resenär1;
            Resenär2.Prenumeration = prenumeration3;
            prenumeration3.Resenär = Resenär2;
            Resenär3.Prenumeration = prenumeration4;
            prenumeration4.Resenär = Resenär3;
            Resenär4.Prenumeration = prenumeration1;
            prenumeration1.Resenär = Resenär4;
            Resenär1.Böckers = Bok2;
            Bok2.Resenär = Resenär1;
            Resenär1.Böckers = Bok14;
            Bok14.Resenär = Resenär1;
            Resenär2.Böckers = Bok18;
            Bok18.Resenär = Resenär2;
            Resenär3.Böckers = Bok5;
            Bok5.Resenär = Resenär3;
            Resenär3.Böckers = Bok20;
            Bok20.Resenär = Resenär3;
            Resenär4.Böckers = Bok8;
            Bok8.Resenär = Resenär4;
            Resenär4.Böckers = Bok25;
            Bok25.Resenär = Resenär4;


            #endregion

        }
    }
}
