using System;
using System.Collections.Generic;
using System.Text;

namespace BookTravelersEntiteter
{
    public class Resenärer
    {
        public string Förnamn { get; set; }
        public string Efternamn { get; set; }
        public string Epost { get; set; }
        public string Telnr { get; set; }
        
        public Betalning Prenumeration { get; set; }

        public List<Betalning> Prenumerationer { get; set; } = new List<Betalning>();
        public Böcker Böckers;

        public Resenärer(string förnamn, string efternamn, string epost, string telnr)
        {
            this.Förnamn = förnamn;
            this.Efternamn = efternamn;
            this.Epost = epost;
            this.Telnr = telnr;
            
        }

        public Resenärer()
        {
        }
    }
}
