using System;

namespace Night4
{
    class MyArray
    {
        private int[] myArray;
        private Random rndGen = new Random();

        public MyArray(int size)
        {
            myArray = new int[size];

            for (int i = 0; i < myArray.Length; i++)
            {
                myArray[i] = rndGen.Next(-100, 100);
            }
        }
        public void PrintMinMax()
        {
            Console.WriteLine(string.Join(", ", myArray));
 
            Console.WriteLine($"Найменьший елемент масиву є {myArray.Min()}. Найбiльший елемент масиву є {myArray.Max()}.");
        }
        public void PrintSum()
        {
            Console.WriteLine("Сума елементiв масиву є {0}.",myArray.Sum());
        }
        public void PrintMiddle()
        {
            Console.WriteLine("Середнє арифметичне елементiв масиву є {0}.", myArray.Average());
        } 
        public void PrintOdd()
        {
            Console.Write("Непарнi елементи масиву: ");
            foreach (var item in myArray)
            {
                if (item % 2 != 0)
                {
                    Console.Write(item + " ");
                }
            }
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the size of the array: ");
            int size = int.Parse(Console.ReadLine());

            MyArray arrayInstance = new MyArray(size);

            Console.WriteLine("Generated array:");
            arrayInstance.PrintMinMax();
            arrayInstance.PrintSum();
            arrayInstance.PrintMiddle();
            arrayInstance.PrintOdd();
        }
    }
}