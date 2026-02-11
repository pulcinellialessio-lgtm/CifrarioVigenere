using System.Diagnostics;

namespace CifrarioVigenere
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string Alfab = "abcdefghijklmnopqrstuvwxyz";
            char[] ALFABETO = Alfab.ToCharArray();

            Console.WriteLine("Dimmi una farse");
            string frase = Convert.ToString(Console.ReadLine());

            string[] Array = frase.Split(' ');
            string frase2 = string.Join("", Array);
            frase2 = frase2.ToLower();

            Console.WriteLine("Dimmi una chiave");
            string chiave = Convert.ToString(Console.ReadLine());

            Console.WriteLine();
            Console.WriteLine(frase2);

            char[] arrayFrase = frase.ToCharArray();

            char[] array = new char[frase2.Length];
            char[] arrayChiave = chiave.ToCharArray();

            int j = 0;

            for(int i = 0; i < array.Length; i++)
            {
                array[i] = chiave[j];

                j++;

                if(j == chiave.Length)
                {
                    j = 0;
                }
            }

            for(int i = 0; i < array.Length; i++)
            {
                Console.Write(array[i]);
            }

            int posizione = 0;
            int posizione2 = 0;
            int somma = 0;
            string fraseFinale = "";

            for (int k = 0; k < arrayFrase.Length; k++)
            {
                posizione = Alfab.IndexOf(arrayFrase[k]);
                posizione2 = Alfab.IndexOf(array[k]);

                somma = (posizione + 1) + posizione2;

                if(somma > 25)
                {
                    somma = somma - 25;
                }

                fraseFinale = fraseFinale + ALFABETO[somma];
            }

            Console.Write(fraseFinale);


        }
    }
}