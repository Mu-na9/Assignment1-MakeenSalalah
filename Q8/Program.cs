namespace Q8
{
    internal class Program
    {
        static void Main()
        {
            // program to reverse a string 
            Console.WriteLine("Enter a string to revers it: ");
            string text = Console.ReadLine(); 
            string reversed = "";

            for (int i = text.Length - 1; i >= 0; i--)
            {
                reversed += text[i];
            }

            
            Console.WriteLine($"Reversed string: {reversed}" + " (^_^)");
            Console.ReadKey();
        }
    }
}
