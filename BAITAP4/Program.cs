using System;

class Program
{
    static void Main()
    {
        int choice;

        do
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1. Check triangle type");
            Console.WriteLine("2. Sum and average of 10 numbers");
            Console.WriteLine("3. Multiplication table");
            Console.WriteLine("4. Number triangle pattern");
            Console.WriteLine("5. Display number patterns");
            Console.WriteLine("6. Harmonic series");
            Console.WriteLine("7. Perfect numbers in range");
            Console.WriteLine("8. Check prime number");
            Console.WriteLine("0. Exit");
            Console.Write("Enter your choice: ");
            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    TriangleType();
                    break;

                case 2:
                    SumAndAverage();
                    break;

                case 3:
                    MultiplicationTable();
                    break;

                case 4:
                    NumberTriangle();
                    break;

                case 5:
                    NumberPatterns();
                    break;

                case 6:
                    HarmonicSeries();
                    break;

                case 7:
                    PerfectNumbers();
                    break;

                case 8:
                    PrimeCheck();
                    break;

                case 0:
                    Console.WriteLine("Program ended.");
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }

        } while (choice != 0);
    }

    // 1. Triangle type
    static void TriangleType()
    {
        Console.Write("Enter side a: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Enter side b: ");
        int b = int.Parse(Console.ReadLine());

        Console.Write("Enter side c: ");
        int c = int.Parse(Console.ReadLine());

        if (a == b && b == c)
            Console.WriteLine("Equilateral Triangle");
        else if (a == b || b == c || a == c)
            Console.WriteLine("Isosceles Triangle");
        else
            Console.WriteLine("Scalene Triangle");
    }

    // 2. Sum and average
    static void SumAndAverage()
    {
        int sum = 0;

        for (int i = 1; i <= 10; i++)
        {
            Console.Write("Enter number " + i + ": ");
            int num = int.Parse(Console.ReadLine());
            sum += num;
        }

        double avg = sum / 10.0;

        Console.WriteLine("Sum = " + sum);
        Console.WriteLine("Average = " + avg);
    }

    // 3. Multiplication table
    static void MultiplicationTable()
    {
        Console.Write("Enter a number: ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"{n} x {i} = {n * i}");
        }
    }

    // 4. Triangle number pattern
    static void NumberTriangle()
    {
        Console.Write("Enter number of rows: ");
        int rows = int.Parse(Console.ReadLine());

        for (int i = 1; i <= rows; i++)
        {
            for (int j = 1; j <= i; j++)
            {
                Console.Write(j);
            }
            Console.WriteLine();
        }
    }

    // 5. Display patterns
    static void NumberPatterns()
    {
        int num = 1;

        Console.WriteLine("Pattern 1:");
        for (int i = 1; i <= 4; i++)
        {
            for (int j = 1; j <= i; j++)
            {
                Console.Write(j);
            }
            Console.WriteLine();
        }

        Console.WriteLine("\nPattern 2:");
        num = 1;
        for (int i = 1; i <= 4; i++)
        {
            for (int j = 1; j <= i; j++)
            {
                Console.Write(num + " ");
                num++;
            }
            Console.WriteLine();
        }

        Console.WriteLine("\nPattern 3:");
        num = 1;
        for (int i = 1; i <= 4; i++)
        {
            for (int space = 1; space <= 4 - i; space++)
            {
                Console.Write(" ");
            }

            for (int j = 1; j <= i; j++)
            {
                Console.Write(num + " ");
                num++;
            }

            Console.WriteLine();
        }
    }

    // 6. Harmonic series
    static void HarmonicSeries()
    {
        Console.Write("Enter n: ");
        int n = int.Parse(Console.ReadLine());

        double sum = 0;

        Console.Write("Series: ");

        for (int i = 1; i <= n; i++)
        {
            Console.Write("1/" + i);

            if (i < n)
                Console.Write(" + ");

            sum += 1.0 / i;
        }

        Console.WriteLine("\nSum = " + sum);
    }

    // 7. Perfect numbers
    static void PerfectNumbers()
    {
        Console.Write("Enter range: ");
        int n = int.Parse(Console.ReadLine());

        Console.WriteLine("Perfect numbers:");

        for (int num = 1; num <= n; num++)
        {
            int sum = 0;

            for (int i = 1; i < num; i++)
            {
                if (num % i == 0)
                    sum += i;
            }

            if (sum == num)
                Console.WriteLine(num);
        }
    }

    // 8. Prime check
    static void PrimeCheck()
    {
        Console.Write("Enter a number: ");
        int n = int.Parse(Console.ReadLine());

        bool isPrime = true;

        if (n < 2)
            isPrime = false;
        else
        {
            for (int i = 2; i <= Math.Sqrt(n); i++)
            {
                if (n % i == 0)
                {
                    isPrime = false;
                    break;
                }
            }
        }

        if (isPrime)
            Console.WriteLine(n + " is a prime number.");
        else
            Console.WriteLine(n + " is not a prime number.");
    }
}