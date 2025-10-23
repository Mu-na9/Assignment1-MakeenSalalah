namespace Assignment1_MakeenSalalah
{
    internal class Program
    {
        static void Main(string[] args)
        {


          


           
           
            //Q5 :Write a C# program to print a pattern of stars.(Square)
            int i, j, row;
            Console.Write("Input number of rows : ");
            row = Convert.ToInt32(Console.ReadLine());
            for (i = 1; i <= row; i++)
            {
                for (j = 1; j <= row; j++)
                {
                    Console.Write("* ");
                }
                Console.Write("\n");
            }
            Console.ReadLine();
            //Q6 :Write a C# program to check if a given number is prime or not.
            Console.WriteLine("Enter a number:");
            int number = Convert.ToInt32(Console.ReadLine());
            bool isPrime = true;
            if (number <= 1)
            {
                isPrime = false;
            }
            else
            {
                for (int i = 2; i <= Math.Sqrt(number); i++)
                {
                    if (number % i == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }
            }
            if (isPrime)
            {
                Console.WriteLine($"{number} is a prime number.");
            }
            else
            {
                Console.WriteLine($"{number} is not a prime number.");
            }
            Console.ReadLine();
            //Q7 :Write a C# program to calculate the sum of the digits of a given integer
            Console.WriteLine("Enter a number:");
            int number = int.Parse(Console.ReadLine());
            int sum = 0;
            while (number != 0)
            {
                sum += number % 10;
                number /= 10;
            }
            Console.WriteLine("The sum of the digits is: " + sum);
            Console.ReadLine();
            //Q8 :Write a C# program to reverse a string..
            Console.WriteLine("Enter a string to reverse:");
            string input = Console.ReadLine();
            string reversed = new string(input.Reverse().ToArray());
            Console.WriteLine($"Reversed string: {reversed}");
            Console.ReadLine();
            //Q9 :Write a C# program to count the number of vowels in a given string.
            string input = Console.ReadLine();
            int vowelCount = 0;
            foreach (char c in input)
            {
                if ("aeiouAEIOU".Contains(c))
                {
                    vowelCount++;
                }
            }
            Console.WriteLine($"Number of vowels: {vowelCount}");
            Console.ReadLine();
            //Q10:Write a C# program to find the sum of all even numbers from 1 to 100.
            int sum = 0;
            for (int i = 1; i <= 100; i++)
            {
                if (i % 2 == 0)
                {
                    sum += i;
                }
            }
            Console.WriteLine("The sum of all even numbers from 1 to 100 is: " + sum);
            Console.ReadLine();

            //Q11:Write a C# program to find the factorial of a number.

            Console.WriteLine("Enter a number to find its factorial:");
            int number = Convert.ToInt32(Console.ReadLine());
            long factorial = 1;
            for (int i = 1; i <= number; i++)
            {
                factorial *= i;
            }
            Console.WriteLine($"The factorial of {number} is {factorial}");
            Console.ReadLine();


            Q12 C# program to sort an array of integers in ascending order

            int[] numbers = { 5, 2, 8, 1, 3 };
            Array.Sort(numbers);
            Console.WriteLine("Sorted array in ascending order: " + string.Join(", ", numbers));
            Console.ReadLine();










            Console.WriteLine("Hello, World!");
            Console.ReadKey();

        }
    }
}
