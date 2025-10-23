namespace Q6
{
    internal class Program
    {
        static void Main()
        {
          // program to check if a given number is prime or not.
            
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
           // Console.ReadLine();
            Console.ReadKey();
        }
    }
}
