namespace Q5
{
    internal class Program
    {
        static void Main()
        {
            // program to print a pattern of stars.(Square)
           
            int i, j, row;
            Console.Write("Input number of rows : ");
            row = Convert.ToInt32(Console.ReadLine());
           
            for (i = 1; i <= row; i++)
            {
                for (j = 1; j <= row; j++)
                {
                    Console.Write("* ");
                }
               Console.Write("\n");
            }
            Console.ReadLine();
            Console.ReadKey();  
          
        }
    }
}
