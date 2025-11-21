using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using static System.Net.Mime.MediaTypeNames;

namespace AdvC_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region EX01
            //int[] arr = new int[3];

            //bool isParsed;
            //int q1, q2, q3;
            //int count1 = 0, count2 = 0, count3 = 0;
            //do
            //{
            //    Console.Write($"Enter query #1 : ");
            //    isParsed = int.TryParse(Console.ReadLine(), out q1);

            //    Console.Write($"Enter query #2 : ");
            //    isParsed = int.TryParse(Console.ReadLine(), out q2);

            //    Console.Write($"Enter query #3 : ");
            //    isParsed = int.TryParse(Console.ReadLine(), out q3);

            //} while (!isParsed);

            //for (int i = 0; i < 3; i++)
            //{

            //    Console.Write($"Enter elemeent #{i + 1}: ");
            //    isParsed = int.TryParse(Console.ReadLine(), out arr[i]);

            //}
            //for (int i = 0; i < 3; i++)
            //{
            //    if (arr[i] > q1)
            //    {
            //        count1++;
            //    }
            //}
            //for (int i = 0; i < 3; i++)
            //{
            //    if (arr[i] > q2)
            //    {
            //        count2++;
            //    }

            //}
            //for (int i = 0; i < 3; i++)
            //{
            //    if (arr[i] > q3)
            //    {
            //        count3++;
            //    }
            //}
            //Console.WriteLine($"Count for query 1 : {count1}");
            //Console.WriteLine($"Count for query 2 : {count2}");
            //Console.WriteLine($"Count for query 3 : {count3}");
            #endregion
            #region EX02
            //bool isParsed;
            //int size;
            //do
            //{
            //    Console.Write("Enter size of array: ");
            //    isParsed = int.TryParse(Console.ReadLine(), out size);
            //} while (!isParsed || size <= 0);
            //int[] arr = new int[size];

            //for (int i = 0; i < size; i++)
            //{
            //    Console.Write($"Enter elemeent #{i + 1}: ");
            //    isParsed = int.TryParse(Console.ReadLine(), out arr[i]);
            //} bool isPalindrome = true;
            //for (int i = 0, j = size-1; i < size; i++, j--)
            //{
            //    if (arr[i] != arr[j])
            //    {
            //        isPalindrome = false;
            //        break;

            //    }
            //}
            //if(isPalindrome) {
            //    Console.WriteLine("YES");
            //    }
            //else
            //    {
            //    Console.WriteLine("NO");
            //} 
            #endregion
            #region EX03
            //Stack<int> stack = new Stack<int>();
            //Queue<int> queue = new Queue<int>();
            //for (int i = 1; i <= 5; i++)
            //{
            //    queue.Enqueue(i)  ;
            //    Console.WriteLine(i);
            //}

            //Console.WriteLine("--------------------------------");
            //while (queue.Count > 0)
            //{
            //    queue.TryDequeue(out int dq);
            //    int item = dq;
            //    stack.Push(item);
            //}

            //while (stack.Count > 0)
            //{
            //    stack.TryPop(out int pop);
            //    int item = pop;
            //    queue.Enqueue(item);
            //    Console.WriteLine(item);
            //} 
            #endregion
            #region EX04
            //  bool IsBalanced(string s)
            //{
            //    Stack<char> stack = new Stack<char>();

            //    foreach (char ch in s)
            //    {

            //        if (ch == '(' || ch == '{' || ch == '[')
            //        {
            //            stack.Push(ch);
            //        }
            //        else if (ch == ')' || ch == '}' || ch == ']')
            //        {

            //            if (stack.Count == 0)
            //                return false;

            //            char top = stack.Pop();

            //            if ((ch == ')' && top != '(') ||
            //                (ch == '}' && top != '{') ||
            //                (ch == ']' && top != '['))
            //                return false;
            //        }
            //    }

            //    return stack.Count == 0;
            //}

            //string input = "[()]{}";
            //    if (IsBalanced(input))
            //        Console.WriteLine("Balanced");
            //    else
            //        Console.WriteLine("Not Balanced"); 
            #endregion
            #region EX05
            // List<int> arr = new List<int>()
            //{
            //    1, 5, 7, 8, 7, 3, 5, 7, 9, 8 
            // };


            //    for(int i = 0; i < arr.Count; i++)
            //     { 
            //        for(int j = i+1; j < arr.Count; j++)
            //            {
            //                 if(arr[i] == arr[j])
            //                 {
            //                     arr.RemoveAt(j);
            //                    j--;
            //                 }
            //            }
            //     }


            // foreach (int item in arr)
            // {
            //     Console.WriteLine(item);

            // }   
            #endregion
            #region EX06
            //ArrayList arrayList = new ArrayList()
            //{
            //    1, "Hello", 3.14, 'A', true
            //};
            //for (int i = arrayList.Count - 1; i >= 0; i--)
            //{
            //    if (arrayList[i] is int num && num  % 2 != 0)
            //        arrayList.RemoveAt(i);

            //}
            //for (int i = 0; i < arrayList.Count; i++)
            //{
            //    Console.WriteLine(arrayList[i]);
            //} 
            #endregion
            #region EX07
            //Queue<Object> queue = new Queue<Object>();
            //queue.Enqueue(1);
            //queue.Enqueue("Apple");
            //queue.Enqueue(5.28);
            //foreach (var item in queue)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion
            #region EX08
            //int target, count =0;
            //bool isParsed;
            //do
            //{
            //    Console.Write("Enter target value to search in stack: ");
            //    isParsed = int.TryParse(Console.ReadLine(), out target);
            //} while (!isParsed);

            //Stack<int> stack = new Stack<int>();
            //stack.Push(10);
            //stack.Push(20);
            //stack.Push(30);
            //stack.Push(40);
            //stack.Push(50);
            //while (stack.Count > 0)
            //{
            //  stack.TryPop(out int pop);
            //    int item = pop;
            //    if (item != target)
            //    {
            //        count++;
            //    }
            //    else
            //    {
            //        Console.WriteLine($"Target found after popping {count} elements.");
            //        break;
            //    }
            //}
            //  if(true)
            //    {
            //        Console.WriteLine($"Target was found successfully and the count = {count} ");
            //    }


            #endregion
            #region EX09
            //int[] arr01 = { 1, 2, 3, 5, 5 };
            //int[] arr02 = { 1, 2, 3, 4, 5 };

            //for (int i = 0; i < arr01.Length; i++)
            //{
            //    if (arr01[i] == arr02[i])
            //    {
            //        Console.WriteLine(arr02[i]);

            //    }
            //} 
            #endregion
            #region EX10
            //ArrayList arrayList = new ArrayList()
            //{
            //   1, 2,3 ,7,8,11,20
            //};

            //int target = 17;


            //for (int i = 0; i < arrayList.Count; i++)
            //{
            //    int sum = 0;
            //    ArrayList subarray = new ArrayList();

            //    for (int j = i; j < arrayList.Count; j++)
            //    {
            //        int num = Convert.ToInt32(arrayList[j]);
            //        sum += num;
            //        subarray.Add(num);

            //        if (sum == target)
            //        {
            //            foreach (int item in subarray)
            //            {
            //                Console.WriteLine(item);

            //            }
            //            break;
            //        }

            //        else if (sum > target)
            //        {
            //            break;
            //        }
            //    }
            //}

            #endregion
            Queue<int> queue = new Queue<int>();
            queue.Enqueue(1);
            queue.Enqueue(2);
            queue.Enqueue(3);
            queue.Enqueue(4);
            queue.Enqueue(5);
            int k = 3;
            ReverseFirstK(queue, k);

            Console.WriteLine("Queue after reversing first K elements:");
            foreach (var item in queue)
            {
                Console.WriteLine(item);
            }
        }

        static void ReverseFirstK(Queue<int> queue, int K)
        {
            if (K > queue.Count || K <= 0)
            {
                Console.WriteLine("Invalid K");
                return;
            }

            Stack<int> stack = new Stack<int>();

           
            for (int i = 0; i < K; i++)
            {
                stack.Push(queue.Dequeue());
            }

            while (stack.Count > 0)
            {
                queue.Enqueue(stack.Pop());
            }

            int remaining = queue.Count - K;
            for (int i = 0; i < remaining; i++)
            {
                queue.Enqueue(queue.Dequeue());
            }
        }
    }






}



