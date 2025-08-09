using System;
using System.Collections.Generic;
using System.Text;

namespace BookTravelersEntiteter
{
    public class Betalning
    {
        public DateTime StartDatum { get; set; }
        public DateTime SlutDatum { get; set; }
        public float Pris { get; set; }
        public int BetalningsId { get; set; }
        public Resenärer Resenär { get; set; }

        public Betalning(DateTime startdatum, DateTime slutdatum, float pris, int betalningsid)
        {
            this.StartDatum = startdatum;
            this.SlutDatum = slutdatum;
            this.Pris = pris;
            this.BetalningsId = betalningsid;

        }

        public Betalning()
        {
        }
    }
}
