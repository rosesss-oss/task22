namespace _22TASK22

{
    internal class Program
    {
        static void Main(string[] args)
        {
            char x;
            do
            {


                List<int> numbers = new List<int>() { };
                Console.WriteLine("P-Print numbers\r\n\r\nA- Add a number\r\n\r\nM-Display mean of the numbers\r\n\r\nS - Display the smallest number\r\n\r\nL-Display the largest number\r\n\r\nQ- Quit, World!");
                Console.WriteLine(" ENTER YOUR CHOICE IN CABITAL:");
                x = char.Parse(Console.ReadLine());


                switch (x)
                {
                    case 'P':


                        for (int i = 0; i < numbers.Count; i++)
                        {
                            Console.WriteLine(numbers[i]);
                        }

                        break;

                    case 'p':


                        for (int i = 0; i < numbers.Count; i++)
                        {
                            Console.WriteLine(numbers[i]);
                        }


                        break;

                    case 'A':
                        Console.WriteLine(" enter a number to add");
                        int Y = Convert.ToInt16(Console.ReadLine());
                        numbers.Add(Y);
                        break;

                    case 'M':
                        int V = numbers.Count;

                        int Z = 0;
                        for (int i = 0; i < numbers.Count; i++)
                        {

                            Z += numbers[i];
                        }
                        int R = V / Z;
                        Console.WriteLine(R);
                        break;


                    case 'L':
                        int K = 0;
                        for (int i = 0; i < numbers.Count; i++)
                        {

                            if (K < numbers[i]) K = numbers[i];
                        }
                        Console.WriteLine(K);

                        break;


                    case 'S':
                        int B = 99999;
                        for (int i = 0; i < numbers.Count; i++)
                        {
                            if (B > numbers[i]) B = numbers[i];
                        }
                        Console.WriteLine(B);

                        break;




                    case 'Q':
                        Console.WriteLine("good bye ");
                        break;


                    default:
                        Console.WriteLine("unown selection , please try again");

                        break;
                }
            } while (x != 'Q');

        }
    }
}
