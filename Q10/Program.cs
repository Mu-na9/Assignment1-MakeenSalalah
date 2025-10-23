namespace Q10
{
    internal class Program
    {
        static void Main()
        {
            //  program to find the sum of all even numbers from 1 to 100.
            int sum = 0;
            for (int i = 1; i <= 100; i++)
            {
                if (i % 2 == 0)
                {
                    sum += i;
                }
            }
           
            Console.WriteLine("The sum of all even numbers from 1 to 100 is: " + sum);
            Console.ReadKey();
        }
    }
}
