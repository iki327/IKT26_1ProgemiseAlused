using System.Numerics;

namespace FileWordReader
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Luuletus");

            FileWordReader();
        }

        static void FileWordReader()
        {
            string line;
            int lineNumber = 1;

            try
            {
                using (StreamReader sr = new StreamReader("C:/Users/opilane/Desktop/luuletus.txt"))
                {
                    while (sr.EndOfStream == false)
                    {
                        line = sr.ReadLine();
                        if (line != null)
                        {
                            Console.WriteLine($"{lineNumber} {line} {line.Length}");
                            lineNumber++;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("faili ei saa lugeda");
                Console.WriteLine(e.Message);
                throw;
            }
        }
    }
}
