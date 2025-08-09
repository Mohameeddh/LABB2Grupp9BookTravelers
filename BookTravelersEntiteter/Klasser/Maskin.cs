using System;
using System.Collections.Generic;
using System.Text;

namespace BookTravelersEntiteter
{
    public class Maskin
    {
        public int PositionsID { get; set; }
        public int AntalPlatser { get; set; }
        public int Lösenord { get; set; }


        public Böcker Böckerna { get; set; }
        public MaskinAnsvarig MaskinAnsvariga;

        public Maskin(int positionsid, int antalplatser, int lösenord)
        {
            this.PositionsID = positionsid;
            this.AntalPlatser = antalplatser;
            this.Lösenord = lösenord;

        }

        public Maskin()
        {

        }

        public bool LösenordsKontroll(int försök)
        {
            return Lösenord == försök;
        }
    }
}
