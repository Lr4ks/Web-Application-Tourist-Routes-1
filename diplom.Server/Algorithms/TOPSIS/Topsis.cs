namespace diplom.Server.Algorithms.TOPSIS
{
    public class Topsis
    {
        public static double[] CalculateTopsis(double[][] matrix, double[] weights)
        {
            Console.WriteLine("Исходная матрица:");
            PrintMatrix(matrix);

            double[][] normalizedMatrix = NormalizeMatrix(matrix);
            Console.WriteLine("Нормализованная матрица:");
            PrintMatrix(normalizedMatrix);

            double[][] weightedMatrix = CalculateWeightedMatrix(normalizedMatrix, weights);
            Console.WriteLine("Взвешенная матрица:");
            PrintMatrix(weightedMatrix);


            var (idealSolution, antiIdealSolution) = FindIdealSolutions(weightedMatrix);
            Console.WriteLine("Идеальное решение:");
            PrintArray(idealSolution);
            Console.WriteLine("Анти-идеальное решение:");
            PrintArray(antiIdealSolution);
            double[] distancesToIdeal = CalculateDistances(weightedMatrix, idealSolution);
            double[] distancesToAntiIdeal = CalculateDistances(weightedMatrix, antiIdealSolution);

            double[] closeness = new double[matrix.GetLength(0)];
            for (int i = 0; i < closeness.Length; i++)
            {
                closeness[i] = distancesToAntiIdeal[i] / (distancesToIdeal[i] + distancesToAntiIdeal[i]);
            }
            Console.WriteLine("Результат работы алгоритма TOPSIS");
            PrintArray(closeness);
            return closeness;
        }

        private static double[][] NormalizeMatrix(double[][] matrix)
        {
            int rows = matrix.Length;
            int cols = matrix[0].Length;
            double[][] normalized = new double[rows][];
            for (int i = 0; i < rows; i++)
            {
                normalized[i] = new double[cols]; 
            }
            for (int j = 0; j < cols; j++)
            {
                
                double sumOfSquares = 0;
                for (int i = 0; i < rows; i++)
                {
                    sumOfSquares += Math.Pow(matrix[i][j], 2);
                }
                double denominator = Math.Sqrt(sumOfSquares);

                for (int i = 0; i < rows; i++)
                {
                    normalized[i][j] = denominator != 0 ? matrix[i][j] / denominator : 0;
                }
            }

            return normalized;
        }

        private static double[][] CalculateWeightedMatrix(double[][] normalizedMatrix, double[] weights)
        {
            int rows = normalizedMatrix.Length;
            int cols = normalizedMatrix[0].Length;
            double[][] weighted = new double[rows][];

            for (int i = 0; i < rows; i++)
            {
                weighted[i] = new double[cols];
                for (int j = 0; j < cols; j++)
                {
                    weighted[i][j] = normalizedMatrix[i][j] * weights[j];
                }
            }

            return weighted;
        }

        private static (double[] ideal, double[] antiIdeal) FindIdealSolutions(double[][] weightedMatrix)
        {
            int rows = weightedMatrix.Length;
            int cols = weightedMatrix[0].Length;

            double[] ideal = new double[cols];
            double[] antiIdeal = new double[cols];

            for (int j = 0; j < cols; j++)
            {
                double max = double.MinValue;
                double min = double.MaxValue;

                for (int i = 0; i < rows; i++)
                {
                    if (weightedMatrix[i][j] > max) max = weightedMatrix[i][j];
                    if (weightedMatrix[i][j] < min) min = weightedMatrix[i][j];
                }

                ideal[j] = max;
                antiIdeal[j] = min;
            }

            return (ideal, antiIdeal);
        }

        private static double[] CalculateDistances(double[][] matrix, double[] solution)
        {
            int rows = matrix.Length;
            int cols = matrix[0].Length;
            double[] distances = new double[rows];

            for (int i = 0; i < rows; i++)
            {
                double sum = 0;
                for (int j = 0; j < cols; j++)
                {
                    sum += Math.Pow(matrix[i][j] - solution[j], 2);
                }
                distances[i] = Math.Sqrt(sum);
            }

            return distances;
        }
        private static void PrintMatrix(double[][] matrix)
        {
            for (int i = 0; i < matrix.Length; i++)
            {
                Console.Write($"[{i + 1}] ");
                for (int j = 0; j < matrix[i].Length; j++)
                {
                    Console.Write($"{matrix[i][j]:F4} ");
                }
                Console.WriteLine();
            }
        }
        private static void PrintArray(double[] array)
        {
            for (int i = 0; i < array.Length; i++)
            {
                Console.WriteLine($"[{i + 1}] {array[i]:F4}");
            }
        }
    }
}
