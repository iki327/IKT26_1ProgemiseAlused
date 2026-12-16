namespace MethodCall
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Meetodi kutsumine");
            Console.WriteLine("Vali numbriga meetod");
            Console.WriteLine("1. For loop");
            Console.WriteLine("2. While loop");

            string valik = Console.ReadLine();

            //Kasutaja saab valida if ja else kahe meetodi vahel
            if (valik == "1")
            {
                Forloop();
            }
            else if (valik == "2")
            {
                whileloop();
            }
            else
            {
                Console.WriteLine("Tundmatu valik");
            }
        }

        //Vaja teha meetod nimega forloop
        //meetodi sees tehakse for loopiga kolm korda Tere tulemast
        static void Forloop()
        {
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("Tere tulemast for loop");
            }
        }

        //meetod nimega whileloop ja kolm korda ütleb,
        //et tere tulemast whileloop
        static void whileloop()
        {
            int loendur = 0;
            while (loendur < 3)
            {
                Console.WriteLine("tere tulemast whileloop");
                loendur++;
            }
        }
    }
}
