using System.Linq;
using BookTravelersEntiteter;
using System;
using System.Collections.Generic;




namespace ServiceLagerKontroller
{
    public class ServiceLayerKontroller
    {
        private InMemoryDatabase InMemoryDatabase = new InMemoryDatabase();

        public List<Böcker> VisaAllaBöcker()
        {
            return InMemoryDatabase.Böckers;
        }

        public List<Böcker> VisaUtlånadeBöcker(bool Tillgänglig)
        {
            return InMemoryDatabase.Böckers.Where(b => b.Tillgänglig == Tillgänglig).ToList();
            
        }

        public void FyllPåMaskin(Böcker böcker)
        {
            InMemoryDatabase.Böckers.Add(böcker);
        }

        public Betalning VisaPrenumeration(string number)
        {
            return InMemoryDatabase.Betalningar.FirstOrDefault(b => b.BetalningsId.ToString()==number);
        }



        public Maskin HämtaMaskin(int PositionsID)
        {
            //return InMemoryDatabase.Maskiner.FirstOrDefault;
            return InMemoryDatabase.Maskiner.FirstOrDefault(m => m.PositionsID == PositionsID);
            /*if (int.TryParse(num, out int possitionsId))
            {
                return InMemoryDatabase.Maskiner.FirstOrDefault(a => a.PositionsID == possitionsId);
            }
            else
            {
                return null;
            }*/
            //return InMemoryDatabase.Böckers.Where(b => b.Maskinen.PositionsID == Maskins.PositionsID).ToList();
            // return InMemoryDatabase.Betalningar.FirstOrDefault(b => b.BetalningsId.ToString() == number);
        }

        public List<Maskin> HämtaMaskiner()
        {
            return InMemoryDatabase.Maskiner;
        }

        public void Seed()
        {
            InMemoryDatabase.Seed();
        }
    }
}
