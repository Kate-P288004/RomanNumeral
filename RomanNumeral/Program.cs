using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace RomanNumeral
{
        public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter a Roman numeral:");
            string input = Console.ReadLine().ToUpperInvariant();
            if (Regex.IsMatch(input, @"^[IVXLCDM]+$"))
            {
                int result = RomanDecode.RomanToInt(input);
                Console.WriteLine($"The integer value of {input} is {result}.");
            }
            else
            {
                Console.WriteLine("No solution.");
            }
        }
    }
}
