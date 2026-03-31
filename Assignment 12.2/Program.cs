using System;
using System.Collections.Generic;

namespace Assignment_12._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LinkedList<int> list = new LinkedList<int>();
            list.AddLast(1);
            list.AddLast(2);
            list.AddLast(6);
            list.AddLast(3);
            list.AddLast(4);
            list.AddLast(5);
            list.AddLast(6);

            DeleteNode(list, 6);
            PrintList(list); 

            LinkedList<int> list1 = new LinkedList<int>();
            DeleteNode(list1, 1);
            PrintList(list1);

            LinkedList<int> list2 = new LinkedList<int>();
            list2.AddLast(7);
            list2.AddLast(7);
            list2.AddLast(7);
            list2.AddLast(7);

            DeleteNode(list2, 7);
            PrintList(list2); 
        }

        public static void DeleteNode(LinkedList<int> list, int num)
        {
            var current = list.First;

            while (current != null)
            {
                var nextNode = current.Next;

                if (current.Value == num)
                {
                    list.Remove(current);
                }

                current = nextNode;
            }
        }

        public static void PrintList(LinkedList<int> list)
        {
            Console.WriteLine("List after deletion:");

            foreach (int i in list)
            {
                Console.Write(i + " ");
            }

            Console.WriteLine();
        }
    }
}