namespace Funzioni
{
    internal class Program : Utility
    {
        static void Main(string[] args)
        {
            int numberInput;

            List<int> arrayNumber0 = [2, 6, 7, 5, 3, 9];
            List<int> arrayNumber1 = [];
            Console.WriteLine($"Stampa dell'array fornito:");
            StampaArray(arrayNumber0);
            Console.WriteLine("Inserisci il numero di cifre da inserire");
            numberInput = Int32.Parse(Console.ReadLine());

            for (int i=1;i <= numberInput; i++)
            {
                Console.WriteLine("inserisci un numero");
                int numberChoose= Int32.Parse(Console.ReadLine()); 
                arrayNumber1.Add(numberChoose);
            }
            Console.WriteLine($"Stampa dell'array di numeri digitati dall'utente:");
            StampaArray(arrayNumber1);

            ElevaAlQuadrato(arrayNumber0);
            ElevaAlQuadrato(arrayNumber1);

            Console.WriteLine($"Stampa dell'array fornito elevato al quadrato:");
            StampaArray(ElevaAlQuadrato(arrayNumber0));
            Console.WriteLine($"Stampa dell'array fornito dall'utente elevato al quadrato:");
            StampaArray(ElevaAlQuadrato(arrayNumber1));



            Console.WriteLine($"Stampa degli array forniti in partenza:");
            StampaArray(arrayNumber0);
            StampaArray(arrayNumber1);

            Console.WriteLine($"Somma di tutti i numeri dell'array fornito:");
            Console.WriteLine(SommaArray(arrayNumber0));
            Console.WriteLine($"Somma di tutti i numeri dell'array fornito dall'utente:");
            Console.WriteLine(SommaArray(arrayNumber1));

            Console.WriteLine($"Somma di tutti i numeri ed elevazione al quadrato dell'array fornito:");
            Console.WriteLine(SommaArray(ElevaAlQuadrato(arrayNumber0)));
            Console.WriteLine($"Somma di tutti i numeri ed elevazione al quadrato dell'array fornito dall'utente:");
            Console.WriteLine(SommaArray(ElevaAlQuadrato(arrayNumber1)));


        }


    }
}
