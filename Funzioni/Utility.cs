using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Funzioni
{
    internal class Utility
    {
        public static void StampaArray(List<int> array)
        {
            string arrayBlank = "";
            foreach (int i in array)
            {

                arrayBlank += i + " ";
              
            }
            Console.WriteLine( arrayBlank );
        }

        public static int Quadrato(int numero)
        {
            return numero * numero;
        }

        public static List<int> ElevaAlQuadrato(List<int> array) 
        {
            List<int> newArray = [];
            foreach (int i in array) {

              int Quadrato = i * i;
                newArray.Add(Quadrato);
            }

            return newArray;
        }
        public static int SommaArray(List<int> array)
        {
            int SommaTotale = 0;
            foreach (int i in array)
            {

                SommaTotale += i;
            }

            return SommaTotale;
        }
    }
}
