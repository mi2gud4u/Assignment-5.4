using System;

namespace Assignment_5._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("----- Individual Digits using Recursion-----");
            Console.Write("Input any number: ");
            int num = int.Parse(Console.ReadLine());
            Console.Write($"The digits in the number {num} are: ");
            Digits(num);
            Console.WriteLine();

            Console.WriteLine("\n----- Sum of Diagonal Elements -----");
            Console.Write("Input the size of the square matrix: ");
            int size = int.Parse(Console.ReadLine());
            int[,] numArray = new int[size,size];

            Console.WriteLine("Input elements in the first matrix.");
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    Console.Write($"element - [{i}],[{j}]: ");
                    numArray[i, j] = int.Parse(Console.ReadLine());
                }
            }
            SumOfMatrix(numArray);

            Console.WriteLine("The matrix is :");
            for (int i = 0; i < numArray.GetLength(0); i++)
            {
                for (int j = 0; j < numArray.GetLength(1); j++)
                {
                    Console.Write(numArray[i , j] + " ");
                }
                Console.WriteLine();
            }
            
            Console.WriteLine($"Addition of the right Diagonal elements is: {SumOfMatrix(numArray)}");
        }

        static void Digits(int n)
        {
            int arrLength = (int)Math.Log10(n) + 1; 
            int[] digits = new int[arrLength]; 

            void Recursion(int num)
            {
                if (num == 0) return;

                arrLength--;
                digits[arrLength] = num % 10;
                Recursion(num / 10);
            }

            Recursion(n);
            foreach (int num in digits)
            {
                Console.Write(num + " ");
            }
        }

        static int SumOfMatrix(int[,] num)
        {
            int sum = 0;

            for (int i = 0; i < num.GetLength(0); i++)
            {
                sum += num[i,i];
            }
            return sum;
        }
        
    }
}
