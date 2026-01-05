using System;
using System.IO;

namespace HexViewerApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Introdu fisier text: ");
            string filePath = Console.ReadLine()
                                        .Trim()          
                                        .Replace("\"", ""); 

            int bytesPerLine = 16;

            if (!File.Exists(filePath))
            {
                Console.WriteLine("Fisierul nu a fost gasit.");
                return;
            }

            try
            {
                byte[] fileContents = File.ReadAllBytes(filePath);

                Console.WriteLine($"\nAfisare hexazecimala pentru: {filePath}\n");

                for (int i = 0; i < fileContents.Length; i += bytesPerLine)
                {
 
                    Console.Write($"{i:X8}: ");

                    for (int j = 0; j < bytesPerLine; j++)
                    {
                        if (i + j < fileContents.Length)
                        {
                            Console.Write($"{fileContents[i + j]:X2} ");
                        }
                        else
                        {
                            Console.Write("   ");
                        }
                    }

                    Console.Write("| ");

                    for (int j = 0; j < bytesPerLine; j++)
                    {
                        if (i + j < fileContents.Length)
                        {
                            byte b = fileContents[i + j];

                            if (b < 32 || b > 126)
                                Console.Write(".");
                            else
                                Console.Write((char)b);
                        }
                    }

                    Console.WriteLine();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"A aparut o eroare: {ex.Message}");
            }

            Console.ReadKey();
        }
    }
}
