
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("KUJUNDITE JOONISTAMINE");
        Console.WriteLine("1. Püramiid");
        Console.WriteLine("2. Ristkülik");
        Console.WriteLine("3. Ruut");
        Console.WriteLine("4. Trapets");

        Console.Write("Vali kujund (1-4): ");
        int valik = int.Parse(Console.ReadLine());

        if (valik == 1)
        {
            Pyramiid();
        }
        else if (valik == 2)
        {
            Ristkulik();
        }
        else if (valik == 3)
        {
            Ruut();
        }
        else if (valik == 4)
        {
            Trapets();
        }
        else
        {
            Console.WriteLine("Vale valik!");
        }
    }

    // 1. Püramiid
    static void Pyramiid()
    {
        Console.Write("Sisesta püramiidi kõrgus: ");
        int h = int.Parse(Console.ReadLine());

        for (int i = 1; i <= h; i++)
        {
            for (int j = 1; j <= h - i; j++)
            {
                Console.Write(" ");
            }

            for (int j = 1; j <= 2 * i - 1; j++)
            {
                Console.Write("*");
            }

            Console.WriteLine();
        }

        Console.Write("Sisesta külg a: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Sisesta külg b: ");
        double b = double.Parse(Console.ReadLine());

        Console.Write("Sisesta külg c: ");
        double c = double.Parse(Console.ReadLine());

        double P = a + b + c;
        double S = a * a + 2 * a * h;

        Console.WriteLine("2D ümbermõõt: " + P);
        Console.WriteLine("3D täispindala: " + S);
    }

    // 2. Ristkülik
    static void Ristkulik()
    {
        Console.Write("Sisesta laius: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Sisesta kõrgus: ");
        int b = int.Parse(Console.ReadLine());

        for (int i = 1; i <= b; i++)
        {
            for (int j = 1; j <= a; j++)
            {
                Console.Write("*");
            }

            Console.WriteLine();
        }

        int A = a * b;
        int P = 2 * (a + b);

        Console.WriteLine("Pindala: " + A);
        Console.WriteLine("Ümbermõõt: " + P);
    }

    // 3. Ruut
    static void Ruut()
    {
        Console.Write("Sisesta ruudu külje pikkus: ");
        int a = int.Parse(Console.ReadLine());

        for (int i = 1; i <= a; i++)
        {
            for (int j = 1; j <= a; j++)
            {
                Console.Write("*");
            }

            Console.WriteLine();
        }

        int A = a * a;
        int P = 4 * a;

        Console.WriteLine("Pindala: " + A);
        Console.WriteLine("Ümbermõõt: " + P);
    }

    // 4. Trapets
    static void Trapets()
    {
        Console.Write("Sisesta alus 1: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Sisesta alus 2: ");
        double b = double.Parse(Console.ReadLine());

        Console.Write("Sisesta kõrgus: ");
        double h = double.Parse(Console.ReadLine());

        Console.Write("Sisesta külg c: ");
        double c = double.Parse(Console.ReadLine());

        Console.Write("Sisesta külg d: ");
        double d = double.Parse(Console.ReadLine());

        double S = ((a + b) * h) / 2;
        double P = a + b + c + d;

        Console.WriteLine("Pindala: " + S);
        Console.WriteLine("Ümbermõõt: " + P);
    }
}
