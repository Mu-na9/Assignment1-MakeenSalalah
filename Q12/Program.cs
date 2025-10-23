namespace Q12
{
    internal class Program
    {
        static void Main()
        {
          //  program to sort an array of integers in ascending order
           
            int[] numbers = { 5, 2, 8, 1, 3 };
            Array.Sort(numbers);
            
            Console.WriteLine("Sorted array in ascending order: " + string.Join(", ", numbers));
            Console.ReadKey();
        }
    }
}
