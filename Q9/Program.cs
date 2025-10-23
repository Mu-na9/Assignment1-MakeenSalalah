using static System.Net.Mime.MediaTypeNames;

namespace Q9
{
    internal class Program
    {
        static void Main()
        {
            // program to count the number of vowels in a given string.
            Console.Write("Enter a string: ");
            string text = Console.ReadLine();

            string vowels = "aeiouAEIOU";
            int count = 0;

            foreach (char c in text)
            {
                if (vowels.Contains(c))
                {
                    count++;
                }
            }

            Console.WriteLine("Number of vowels: " + count);
            Console.ReadKey();  
        }
    }
}
