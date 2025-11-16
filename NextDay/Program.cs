using System;

namespace MatrixApp
{
    class ProcessorGrid
    {
        private int[,] matrix;
        private static Random rndGen = new Random();
        public ProcessorGrid(int N, int M)
        {
            matrix = new int[N, M];
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < M; j++)
                {
                    matrix[i, j] = rndGen.Next(0, 100);
                }
            }
        }
        public void PrintMatrix()
        {
            int N = matrix.GetLength(0);
            int M = matrix.GetLength(1);
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < M; j++)
                {
                    Console.Write($"{matrix[i, j],5}");
                }
                Console.WriteLine();
            }
        }
        public void ReWrite(int N1, int M1)
        {
            int N = matrix.GetLength(0);
            int M = matrix.GetLength(1);

            int[,] newMatrix = new int[N1, M1];

            int copyN = Math.Min(N, N1);
            int copyM = Math.Min(M, M1);

            for (int i = 0; i < copyN; i++)
            {
                for (int j = 0; j < copyM; j++)
                {
                    newMatrix[i, j] = matrix[i, j];
                }
            }
            for (int i = 0; i < copyN; i++)
            {
                for (int j = copyM; j < M1; j++)
                {
                    newMatrix[i, j] = rndGen.Next(0, 100);
                }
            }
            for (int i = copyN; i < N1; i++)
            {
                for (int j = 0; j < M1; j++)
                {
                    newMatrix[i, j] = rndGen.Next(0, 100);
                }
            }
            matrix = newMatrix;
            Console.WriteLine($"\nРозмiр сiтки змiнено на {N1}x{M1}.");
        }
        public void PrintCluster(int newN, int newM, int endN, int endM)
        {
            int N = matrix.GetLength(0);
            int M = matrix.GetLength(1);

            if (newN < 0 || newM < 0 || endN >= N || endM >= M || newN > endN || newM > endM)
            {
                Console.WriteLine("\nПомилка: Заданi iндекси кластера виходять за межi сiтки або некоректнi.");
                Console.WriteLine($"Розмiр сiтки: {N}x{M}. Спробуйте дiапазон [0..{N }] для рядкiв, [0..{M }] для стовпцiв.");
                return;
            }
            Console.WriteLine($"\nФфрагмент сiтки вiд [{newN+1},{newM+1}] до [{endN+1},{endM+1}]");

            for (int i = newN; i <= endN; i++)
            {
                for (int j = newM; j <= endM; j++)
                {
                    Console.Write($"{matrix[i, j],5}");
                }
                Console.WriteLine();
            }
        }
        public void PrintMatrix1()
        {
            int N2s = matrix.GetLength(0);
            int M2s = matrix.GetLength(1);
            for (int i = 0; i < N2s; i++)
            {
                for (int j = 0; j < M2s; j++)
                {
                    Console.Write($"{matrix[i, j],4}");
                }
                Console.WriteLine();
            }
        }
        public int this[int N2, int M2]
        {
            get
            {
                if (N2 >= 0 && N2 < matrix.GetLength(0) && M2 >= 0 && M2 < matrix.GetLength(1))
                {
                    return matrix[N2, M2];
                }
                else
                {
                    Console.WriteLine($"\nIдекси [{N2},{M2}] виходять за межi. Повернено 0.");
                    return 0;
                }
            }
            set
            {
                if (N2 >= 0 && N2 < matrix.GetLength(0) && M2 >= 0 && M2 < matrix.GetLength(1))
                {
                    matrix[N2, M2] = value;
                }
                else
                {
                    Console.WriteLine($"\nIндекси [{N2+1},{M2+1}] виходять за межi. Значення не змiнено.");
                }
            }
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введiть кiлькiсть рядкiв: ");
            int N = int.Parse(Console.ReadLine());

            Console.Write("Введiть кiлькiсть стовпцiв: ");
            int M = int.Parse(Console.ReadLine());

            ProcessorGrid Grid = new ProcessorGrid(N, M);

            Console.WriteLine("\nСгенерована матриця:");
            Grid.PrintMatrix();
            Console.Write("Введiть нову кiлькiсть рядкiв: ");
            int N1 = int.Parse(Console.ReadLine());

            Console.Write("Введiть нову кiлькiсть стовпцiв: ");
            int M1 = int.Parse(Console.ReadLine());
            Grid.ReWrite(N1, M1);
            Grid.PrintMatrix1();

            Console.WriteLine("\nВведення параметрiв для аналiзу кластера.");
            Console.Write("Рядок лiвого верхнього кута: ");
            int newN = int.Parse(Console.ReadLine());

            Console.Write("Стовпець лiвого верхнього кута: ");
            int newM = int.Parse(Console.ReadLine());

            Console.Write("Рядок правого нижнього кута: ");
            int endN = int.Parse(Console.ReadLine());

            Console.Write("Стовпець правого нижнього кута: ");
            int endM = int.Parse(Console.ReadLine());

            Grid.PrintCluster(newN, newM, endN, endM);
            Console.Write("Iндекс рядка: ");
            int testN = int.Parse(Console.ReadLine());

            Console.Write("Iндекс стовпця: ");
            int testM = int.Parse(Console.ReadLine());
            
            Console.Write("Iндекс на який змiнюємо попереднiй: ");
            int newValue = int.Parse(Console.ReadLine());
            
            Console.WriteLine($"\nПоточне завантаження ядра [{testN},{testM}]: {Grid[testN, testM]}");

            Grid[testN, testM] = newValue;
            Console.WriteLine($"Нове завантаження ядра [{testN},{testM}]: {Grid[testN, testM]}");
        }
    }
}