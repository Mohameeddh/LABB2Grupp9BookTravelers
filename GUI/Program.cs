using System;
using System.Collections.Generic;
using System.Linq;
using BookTravelersEntiteter;
using ServiceLager;

namespace GUI
{
    class Program
    {
        //public static InMemoryDatabase Db = new InMemoryDatabase();

        //public static bool Tillgänglig { get; private set; }

        static void Main(string[] args)
        {
           // Db.Seed();
            //Menu();
        }



       /* public static void Menu()
        {

          /*    bool avsluta = false;

              while (!avsluta)
              {
                  int menyval = 0;
                  Console.WriteLine("\nVälkommen till denna bokmaskin!");
                  Console.WriteLine("------------------------------------------");
                  Console.WriteLine("Tryck 1 för att låna en bok som finns i maskien: ");
                  Console.WriteLine("Tryck 2 för att lämna tillbaka en bok i maskien: ");
                  Console.WriteLine("Tryck 3 för att visa resenärer: ");
                  Console.WriteLine("Tryck 20 för att avsluta: ");
                  Console.Write("Ditt val: ");

                  while (!int.TryParse(Console.ReadLine(), out menyval))
                  {
                      Console.WriteLine("ogiltig val");
                  }

                  switch (menyval)
                  {
                      case 1: LånaBok();
                          break;

                      case 2: VisaAllaBöcker();
                          break;

                      case 3: Resenärerna();
                          break;

                      case 20: avsluta = true;
                          break;

                      default: Console.WriteLine("ogiltigt val");
                          break;
                  }
              }
        }
         


          private static void VisaAllaBöcker()//FÄRDIG METOD
          {
            Console.WriteLine("\nFöljande böcker är registrerade på denna maskin:");
            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
           

             foreach (Böcker böckers in Db.Böckers)
             {
                string tillgänglighetText = böckers.Tillgänglig ? "Tillgänglig" : "Ej tillgänglig";
                Console.WriteLine($"Titel: {böckers.Titel}, Tillgänglighet: {tillgänglighetText}, Författare: {böckers.Författare}");
                

            }
        }
 

        public static void Resenärerna()//FÄRDIG METOD
        {
                Console.WriteLine("\nDetta är resenärerna på denna tåg station: \n");
            foreach (var Resenär in Db.Resenär)
            {
                Console.WriteLine($"{Resenär.Förnamn} {Resenär.Efternamn}");
            }
        }

        public static void LånaBok()
        {
            Console.Write("\nVar vänlig mata in titeln på boken du vill låna: ");
            string boktitel = Console.ReadLine();
            Böcker boken = Db.Böckers.FirstOrDefault(bok => bok.Titel.Equals(boktitel, StringComparison.OrdinalIgnoreCase));


            if (boken != null)
            { 
                if(boken.Tillgänglig==true)
                {
                    Console.WriteLine($"Du har nu lånat {boktitel}");
                    boken.Tillgänglig =false;
                    ÄndraTillgänglighet();
                   
                }
                    
                else
                {
                    Console.WriteLine($"{boktitel}, är ej tillgänglig eller så finns den inte bland alternativen");
                }
            }

            else
            {
                Console.WriteLine("HÄR E DU");
            }
            VisaAllaBöcker();
           
        }

        public static void ÄndraTillgänglighet()
        {



        }*/


    }
}

