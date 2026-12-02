namespace AnimalLenght
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            string[] loomad = { "Koer", "kass", "jänes", "sipelgasiil", "lendorav" };

            string pikimLoom = "";
            int maxPikkus = 0;

            for (int i = 0; i < loomad.Length; i++)
            {
                string praeguneLoom = loomad[i];

                int pikkus = LeiaNimePikkus(praeguneLoom);
                Console.WriteLine($"{praeguneLoom} - pikkus: {pikkus} tähte");

                if (pikkus > maxPikkus)
                {
                    maxPikkus = pikkus;
                    pikimLoom = praeguneLoom;
                }
            }

            Console.WriteLine($"\nPikim loomanimi on: {pikimLoom} ({maxPikkus} tähte)");
        }

        static int LeiaNimePikkus(string nimi)
        {
            return nimi.Length;
        }
    }
}
