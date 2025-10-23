namespace Q7
{
    internal class Program
    {

        static void Main()
        {
            // program to calculate the sum of the digits of a given integer
            int number = 12345;
            int sum = 0;

            while (number > 0)
            {
                sum += number % 10;
                number /= 10;
            }


            Console.WriteLine("The sum of the digits is: " + sum);
            Console.ReadKey();

        }
    }
}
