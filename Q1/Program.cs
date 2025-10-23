namespace Q1
{
    internal class Program
    {
        static void Main()
        {
            //program to print the first 10 even numbers.

            for (int i = 1; i <= 10; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine(i);
                }
            }
            Console.ReadKey();
        }
    }
}
