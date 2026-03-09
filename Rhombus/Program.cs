using System;

class Program
{
    static void Main()
    {
        int size;

        Console.Write("Enter the rhombus size (odd number): ");
        size = int.Parse(Console.ReadLine());

        while (size % 2 == 0)
        {
            Console.Write("Invalid number. Please enter an odd number: ");
            size = int.Parse(Console.ReadLine());
        }

        int center = size / 2;

        for (int row = 0; row < size; row++)
        {
            for (int column = 0; column < size; column++)
            {
                if (Math.Abs(row - center) + Math.Abs(column - center) == center)
                    Console.Write("#");
                else
                    Console.Write(" ");
            }

            Console.WriteLine();
        }
    }
}