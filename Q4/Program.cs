namespace Q4
{
    internal class Program
    {
        static void Main()
        {
            //program to find the largest number in an array of integers.

            int[] numbers = { 34, 67, 23, 89, 12, 90, 45 };
            int largest = numbers.Max();

            Console.WriteLine("Largest Number in Array: " + largest);
            Console.ReadKey();
        }
    }
}
