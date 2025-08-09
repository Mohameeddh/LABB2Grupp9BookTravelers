using System;
using System.Collections.Generic;
using System.Text;

namespace BookTravelersEntiteter
{
    public class Böcker
    {
        public string Titel { get; set; }
        public string Författare { get; set; }
        public string Genre { get; set; }
        public bool Tillgänglig { get; set; }

        public Maskin Maskinen { get; set; }
        public Resenärer Resenär;
        public Betalning prenumeration;
      

        public Böcker(string titel, string författare, string genre, bool tillgänglig)
        {
            this.Titel = titel;
            this.Författare = författare;
            this.Genre = genre;
            this.Tillgänglig = tillgänglig;

        }

        public Böcker()
        {

        }



        public void LånaBok()
        {

           
            if (Tillgänglig)
            {
                Console.WriteLine($"Titel: {Titel} skriven av {Författare}: är tillgänglig\n");
                
            }

            else
            {
                Console.WriteLine($"Titel: {Titel} skriven av {Författare}: är ej tillgänglig\n");
                Tillgänglig = false;
            }
        }
    }
}
