namespace Q2
{
    internal class Program
    {
        static void Main()
        {
            // program to print the first 15 Fibonacci numbers.

            int n = 15, a = 0, b = 1;
            for (int i = 1; i <= n; i++)
            {
                Console.WriteLine(a + "");

                int next = a + b;
                a = b;
                b = next;
            }
          
            Console.ReadKey();
        }
    }
}
