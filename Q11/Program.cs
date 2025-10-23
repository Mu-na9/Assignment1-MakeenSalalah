namespace Q11
{
    internal class Program
    {
        static void Main()
        {
            // program to find the factorial of a number.

            Console.WriteLine("Enter a number to find its factorial:");
            int number = Convert.ToInt32(Console.ReadLine());
            long factorial = 1;
            
            for (int i = 1; i <= number; i++)
            {
                factorial *= i;
            }
           
            Console.WriteLine($"The factorial of {number} is {factorial}");
            Console.ReadKey(); 

        }
    }
}
