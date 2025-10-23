namespace Q3
{
    internal class Program
    {
        static void Main()
        {
            // program to print the first 10 powers of 2.

            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine(Math.Pow(2, i));
            }

            Console.ReadKey();
        }
    }
}
