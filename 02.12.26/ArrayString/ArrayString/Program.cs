namespace ArrayString
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Tuple!");

            //näide 1
            var cities = Tuple.Create("Tallinn", "Pariis", "Rooma", "London", "Helsingi");
            //masiiv e array on muutuja kus on mitu väärtust sees

            //Tuple all on viis erinevat väärtust ja sellepärast saaab antud
            //juhul 5 item-t sisestada
            Console.WriteLine("Euroopa linn: " + cities.Item4);
            Console.WriteLine("-----------------------------");

            //näide 2
            string[] city = { "Tallinn", "Pariis", "Rooma", "London", "Helsingi" };
            //panna muutuja city for loopi sisse ja peab kuvama kõiki väärtusi massiivis

            for (int i = 0; i < city.Length; i++)
            {
                Console.WriteLine("Euroopa linnad:" + city[i]);
            }
            //for loopi abil kuvatakse kõik city muutuja all oleevad
            //väärtused konsooli. Kui lisan [], siis see tähendab, et 
            //muutuja on massiiv e array
            Console.WriteLine("-----------------------------");

            //näide 3
            Console.WriteLine("Euroopa linn: " + city[4]);
            Console.WriteLine("-----------------------------");

            //näide 4
            // kasutada randomi ja kuvada konsoolis linna nimi
            Random random = new Random();
            int randomNumber = random.Next(0, 4);
            Console.WriteLine("Euroopa linn: " + city[randomNumber]);

        }
    }
}
