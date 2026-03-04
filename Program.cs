using System;

namespace Loops
{
    public class Program
    {
        public static void Main(){
            Console.Write("Enter the number of rows for the pyramid: ");
            int numberOfRows = int.Parse(Console.ReadLine());
           
            for(int i = 1; i < numberOfRows; i++){
                for(int j = 1; j < numberOfRows - i; j++){
                    Console.Write(" ");
                }

                for(int k = 1; k <= (2 * i - 1); k++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
    }
}