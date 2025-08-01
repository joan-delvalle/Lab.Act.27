using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Act._27
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the number of rows: ");
                if (!int.TryParse(Console.ReadLine(), out int rows) || rows <= 0)
                {
                    Console.WriteLine("Please enter a valid positive integer.");
                    return;
                }

                int number = 1;

                for (int i = 1; i <= rows; i++)  
                {
                    for (int j = 1; j <= i; j++) 
                    {
                        Console.Write(number + " ");
                        number++;
                    }
                    Console.WriteLine();
                }
            
        }

    }

}
