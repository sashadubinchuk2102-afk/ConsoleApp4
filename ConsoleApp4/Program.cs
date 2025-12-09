namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter 6-digit number: ");
            string num = Console.ReadLine()!;
            string rev = "" + num[5] + num[4] + num[3] + num[2] + num[1] + num[0];
            Console.WriteLine("Reversed: " + rev);



            Console.Write("Enter start: ");
            int start = int.Parse(Console.ReadLine()!);

            Console.Write("Enter end: ");
            int end = int.Parse(Console.ReadLine()!);

            int a = 0;
            int b = 1;

            if (a >= start && a <= end) Console.Write(a + " ");
            if (b >= start && b <= end) Console.Write(b + " ");

            int c = a + b;

            while (c <= end)
            {
                if (c >= start)
                    Console.Write(c + " ");

                a = b;
                b = c;
                c = a + b;
            }

            Console.WriteLine();




            Console.Write("Enter A: ");
            int A = int.Parse(Console.ReadLine()!);

            Console.Write("Enter B: ");
            int B = int.Parse(Console.ReadLine()!);

            for (int i = A; i <= B; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    Console.Write(i + " ");
                }
                Console.WriteLine();
            }





            Console.Write("Enter line length: ");
            int length = int.Parse(Console.ReadLine()!);

            Console.Write("Enter symbol: ");
            char symbol = Console.ReadLine()![0];

            Console.Write("Enter direction (h or v): ");
            string dir = Console.ReadLine()!;

            if (dir == "h")
            {
                for (int i = 0; i < length; i++)
                {
                    Console.Write(symbol);
                }
            }
            else
            {
                for (int i = 0; i < length; i++)
                {
                    Console.WriteLine(symbol);
                }
            }

        }

    }
}