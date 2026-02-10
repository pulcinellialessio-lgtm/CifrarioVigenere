using System.Diagnostics;

namespace CifrarioVigenere
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string Alfab = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            char[] ALFABETO = Alfab.ToCharArray();

            string frase = "Ieri Al Mare";
            string chiave = "baia";


            char[] array = new char[frase.Length];
            char[] Chiave = chiave.ToCharArray();

            int j = 0;
            for(int i = 0; i < array.Length; i++)
            {
                array[i] = chiave[j];

                j++;

                if(j == Chiave.Length)
                {
                    j = 0;
                }
            }

            for(int i = 0; i < array.Length; i++)
            {
                Console.Write(array[i]);
            }
        }
    }
}
