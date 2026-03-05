using System;
using System.Collections.Generic;

namespace diplom.Server.Algorithms.ACO
{   public class ACOParameters
    {
        public double a { get; set; }  
        public double b { get; set; }
        public double f { get; set; }
        public ACOParameters() { }
        public ACOParameters(double a, double b, double f)
        {
            this.a = a;
            this.b = b;
            this.f = f;
        }
    }
    public class AntColonyOptimizer
    {
        private double a;
        private double b;
        private double f;
        private double q;
        private int numAnts;
        private int numCities;
        private int iteration = 5;
        private double[][] pheromones;
        public List<int> bestPath { get; set; }
        public double bestPathLength { get; set; }
        public AntColonyOptimizer(ACOParameters parameters, int numberOfAnts, int numberOfCities, double[][] L)
        {
            a = parameters.a;
            b = parameters.b;
            f = parameters.f;
            q = 0;
            numAnts = numberOfAnts;
            numCities = numberOfCities;
            pheromones = InitPheromones(numCities);
            bestPath = new List<int>();
            bestPathLength = double.MaxValue;
            Run(iteration, L);
        }
        public void Run(int iterations, double[][] L)
        {
            for (int it = 0; it < iterations; it++)
            {
                Console.WriteLine($"\n--- Итерация {it + 1}/{iterations} ---");
                List<Ant> ants = InitAnts();
                foreach (var ant in ants)
                {
                    BuildPath(ant, L);                 
                    UpdateBestPath(ant);                   
                }
                q = CalculateDynamicQ(ants);
                UpdatePheromones(ants, q);
                double avgPathLength = ants.Average(ant => ant.PathLength);
                Console.WriteLine($"Текущий лучший путь: {string.Join(" -> ", bestPath)}");
                Console.WriteLine($"Длина лучшего пути: {bestPathLength:F2}");
                Console.WriteLine($"Средняя длина путей муравьев: {avgPathLength:F2}");
                Console.WriteLine($"Максимальная длина на итерации: {ants.Max(ant => ant.PathLength):F2}");
                Console.WriteLine($"Минимальная длина на итерации: {ants.Min(ant => ant.PathLength):F2}");

            }
        }

        private double[][] InitPheromones(int numCities)
        {
            double[][] pheromones = new double[numCities][];
            for (int i = 0; i < numCities; i++)
            {
                pheromones[i] = new double[numCities];
                for (int j = 0; j < numCities; j++)
                {
                    pheromones[i][j] = 1;
                }
            }
            return pheromones;
        }

        private List<Ant> InitAnts()
        {
            List<Ant> ants = new List<Ant>();
            for (int i = 0; i < numAnts; i++)
            {
                ants.Add(new Ant(i));
            }
            return ants;
        }

        private void BuildPath(Ant ant, double[][] L)
        {
            ant.Reset();
            HashSet<int> visited = new HashSet<int>();
            Random rand = new Random();
            int currentPoint = 0;
            ant.VisitNode(currentPoint, 0);
            visited.Add(currentPoint);

            while (visited.Count < numCities)
            {
                int nextPoint = SelectNextPoint(currentPoint, visited, L);


                if (nextPoint < 0 || nextPoint >= numCities || visited.Contains(nextPoint))
                {
                    break;
                }

                ant.VisitNode(nextPoint, L[currentPoint][nextPoint]);
                currentPoint = nextPoint;
                visited.Add(nextPoint);
            }
            Console.WriteLine($"Муравей {ant.Id} прошел путь: {string.Join(" -> ", ant.Path)} с длиной: {ant.PathLength:F2}");
        }

        private int SelectNextPoint(int currentPoint, HashSet<int> visited, double[][] L)
        {
            var available = Enumerable.Range(0, numCities)
                .Where(i => !visited.Contains(i) && L[currentPoint][i] > 0)
                .ToList();

            Console.WriteLine($"Текущая точка: {currentPoint}, доступные: {string.Join(",", available)}");
            if (available.Count == 0) return -1;

            double sum = available.Sum(i =>
        Math.Pow(pheromones[currentPoint][i], a) *
        Math.Pow((1 / L[currentPoint][i]), b));

            Random rand = new Random();
            double randValue = rand.NextDouble();
            double cumulative = 0;

            foreach (int i in available.OrderBy(x => x))
            {
                double probability = Math.Pow(pheromones[currentPoint][i], a) *
                     Math.Pow((1 / L[currentPoint][i]), b) / sum;

                cumulative += probability;
                if (randValue <= cumulative)
                {
                    return i;
                }
            }

            return available.Last();
        }
        private void UpdateBestPath(Ant ant)
        {
            if (ant.PathLength < bestPathLength)
            {
                bestPathLength = ant.PathLength;
                bestPath = new List<int>(ant.Path);
            }
        }
        private double CalculateDynamicQ(List<Ant> ants)
        {
            if (ants.Count == 0) return q; 

            double totalPathLength = ants.Sum(ant => ant.PathLength);
            double averagePathLength = totalPathLength / ants.Count;
            const double C = 1.0;
            return C * averagePathLength;
        }
        private void UpdatePheromones(List<Ant> ants, double q)
        {
            for (int i = 0; i < numCities; i++)
            {
                for (int j = 0; j < numCities; j++)
                {
                    pheromones[i][j] *= 1 - f;
                }
            }
            foreach (var ant in ants)
            {
                double contr = q / ant.PathLength;
                for (int i = 0; i < ant.Path.Count - 1; i++)
                {
                    pheromones[ant.Path[i]][ant.Path[i + 1]] += contr;
                }
            }
        }
    }
}

