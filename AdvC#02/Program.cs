namespace AdvC_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region EX01
            int[] arr = new int[3];

            bool isParsed;
            int q1, q2, q3;
            int count1 = 0, count2 = 0, count3 = 0;
            do
            {
                Console.Write($"Enter query #1 : ");
                isParsed = int.TryParse(Console.ReadLine(), out q1);

                Console.Write($"Enter query #2 : ");
                isParsed = int.TryParse(Console.ReadLine(), out q2);

                Console.Write($"Enter query #3 : ");
                isParsed = int.TryParse(Console.ReadLine(), out q3);

            } while (!isParsed);

            for (int i = 0; i < 3; i++)
            {

                Console.Write($"Enter elemeent #{i + 1}: ");
                isParsed = int.TryParse(Console.ReadLine(), out arr[i]);

            }
            for (int i = 0; i < 3; i++)
            {
                if (arr[i] > q1)
                {
                    count1++;
                }
            }
            for (int i = 0; i < 3; i++)
            {
                if (arr[i] > q2)
                {
                    count2++;
                }

            }
            for (int i = 0; i < 3; i++)
            {
                if (arr[i] > q3)
                {
                    count3++;
                }
            }
            Console.WriteLine($"Count for query 1 : {count1}");
            Console.WriteLine($"Count for query 2 : {count2}");
            Console.WriteLine($"Count for query 3 : {count3}");
            #endregion
        }
    }
}
