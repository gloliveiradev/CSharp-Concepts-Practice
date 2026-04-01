using System;
using System.IO;

namespace Using
{
    class Program
    {
        static void Main(string[] args)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "text.txt");

            try
            {
                // At the end of each using block, resources are automatically closed and disposed.
                using (FileStream fs = new FileStream(path, FileMode.Open))
                {
                    using (StreamReader sr = new StreamReader(fs))
                    {
                        while (!sr.EndOfStream)
                            Console.WriteLine(sr.ReadLine());
                    }
                }
            }
            catch (IOException error)
            {
                Console.WriteLine("An error occurred. " + error.Message);
            }

        }
    }
}
