using System.Xml.Linq;

namespace MethodCallWithParameters
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            //meil on vaja, et meetod Intro kutsutakse välja
            //ja kuvab andmeid name on Mari ja age on 18
            Intro("Mari", 18);

            //nüüd kutsume NameAge meetodi välja
            //kui kasutad andmetüübi meetodit, siis tuleb class 
            //uuesti välja kutsuda ja initsialiseerida
            Program pro = new();
            pro.NameAge("Asd", 20);
            Console.WriteLine(pro.NameAge("Qwe", 23));

            //-------------------------
            //tule teha andmemeetod Adding, mille sees on kaks muutujat nimega
            //nr1 ja nr2
            Console.WriteLine("Sisesta esimene number");
            int nr1 = int.Parse(Console.ReadLine());

            Console.WriteLine("Sisesta teine number");
            int nr2 = int.Parse(Console.ReadLine());

            int summa = pro.Adding(nr1, nr2);
            Console.WriteLine($"Summa on: {summa}");
        }

        //tuleb kirjutana meetod nimega Intro, milles on parameetrid name ja age
        static void Intro(string name, int age)
        {
            Console.WriteLine($"Minu nimi on {name} ja vanus on {age}");
        }

        public string NameAge(string name, int age)
        {
            return $"Minu nimi on {name} ja vanus on {age}";

            //kui on tegemist andmemeetodiga ja antud juhul on see string,
            //siis ei saa tagastada age, mis on int andmetüüp
            //kui soovid age tagastada, siis meetod peab olema int
            //return age; <---- veateade 
        }

        public int Adding(int nr1, int nr2)
        {
            return nr1 + nr2;
        }
    }
}