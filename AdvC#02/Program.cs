using System.Collections.Generic;
namespace AdvC_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int N, Q;
            bool isparsed;
            do
            {
                Console.Write("Enter the number of elements in the list: ");
                isparsed = int.TryParse(Console.ReadLine(), out N);
            } while (!isparsed || N <= 0);

            do
            {
                Console.Write("Enter the number of queries: ");
                isparsed = int.TryParse(Console.ReadLine(), out Q);
            } while (!isparsed || Q <= 0);




            List<int> arr = new List<int>();

            for (int i = 0; i < N; i++)
            {
                int value;
                bool isParsed;

          
                do
                {
                    Console.Write($"Enter element {i + 1}: ");
                    isParsed = int.TryParse(Console.ReadLine(), out value);
                } while (!isParsed);

                arr.Add(value);
            }

          
            foreach (int num in arr)
            {
                Console.WriteLine(num);
            }
        
          
            
            for (int i = 0; i < Q; i++)
            {
                int X;
            
                do
                {
                    Console.Write($"Enter query {i + 1}: ");
                    isparsed = int.TryParse(Console.ReadLine(), out X);
                } while (!isparsed);
                Console.WriteLine(List.countGreater(arr, X));
            }
          
            

        }
          

        }
    }

