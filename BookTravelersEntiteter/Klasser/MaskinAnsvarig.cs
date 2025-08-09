using System;
using System.Collections.Generic;
using System.Text;

namespace BookTravelersEntiteter
{
    public class MaskinAnsvarig
    {
        public string Förnamn { get; set; }
        public string Efternamn { get; set; }
        public int AnställningsID { get; set; }

        public Maskin Maskinen;

        public MaskinAnsvarig(string förnamn, string efternamn, int anställningsid)
        {
            this.Förnamn = förnamn;
            this.Efternamn = efternamn;
            this.AnställningsID = anställningsid;
        }

        public MaskinAnsvarig()
        {
        }
    }
}
