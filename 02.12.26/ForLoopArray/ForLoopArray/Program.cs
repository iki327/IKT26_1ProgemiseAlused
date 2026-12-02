namespace ForLoopArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            //vaja teha string array H,e, l, l, o
            //kasuta for loopi iga tähe välja printimisel

            string[] tähed = { "H", "e", "l", "l", "o" };

            for (int i = 0; i < tähed.Length; i++)
            {
                Console.WriteLine(tähed[i]);
            }

            Console.WriteLine("-------------------------------");
            //kasutage foreachi, et saada sama tulemus
            foreach (string täht in tähed)
            {
                Console.WriteLine(täht);
            }
        }
    }
}
