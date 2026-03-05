using diplom.Server.Data;
using diplomServer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace diplom.Server.Algorithms
{
    public class Addition
    {
        public static (double[][], double[]) GetMatrixCriteria(TourismContext context, int trailId)
        {
            var trailPointIds = context.Trail_points
     .Where(tp => tp.TrailId == trailId)
     .Select(tp => tp.PointId)
     .Distinct() 
     .ToList();

            var edgesWithWeights = context.Edges
    .Where(e => trailPointIds.Contains(e.FromPointId) && trailPointIds.Contains(e.ToPointId))
    .ToList();
            Console.WriteLine($"Найдено рёбер: {edgesWithWeights.Count}");
  
            var firstWeight = edgesWithWeights.FirstOrDefault()?.Weight;
            int criteriaCount = 2;
            int edgeCount = edgesWithWeights.Count;

            double[][] matrix = new double[edgeCount][];
            double[] importanceValues = new double[criteriaCount];

            for (int i = 0; i < edgeCount; i++)
            {
                matrix[i] = new double[criteriaCount];
                var weight = edgesWithWeights[i].Weight;
                    matrix[i][0] = weight.Distance;
                    matrix[i][1] = weight.Time;                               
            }
            importanceValues[0] = firstWeight.DistanceImportance;
            importanceValues[1] = firstWeight.TimeImportance;
            return (matrix, importanceValues);
        }
      
        public static void PrintMatrix(double[][] matrix)
        {
            int edgeCount = matrix.GetLength(0);
            int criteriaCount = matrix.GetLength(1);

            for (int i = 0; i < edgeCount; i++)
            {
                for (int j = 0; j < criteriaCount; j++)
                {
                    Console.Write(matrix[i][j] + " ");
                }
                Console.WriteLine();
            }
        }
        public static double[][] GetMatrixDistance(TourismContext context, int routeId, double[] matrix)
        {
            // Получаем только точки, принадлежащие указанному маршруту
            var routePoints = context.Trail_points
                .Where(rp => rp.TrailId == routeId)
                .Select(rp => rp.PointId)
                .Distinct()
                .OrderBy(id => id)
                .ToList();

            int countPoint = routePoints.Count;
            double[][] matrixDistance = new double[countPoint][];

            // Инициализация матрицы
            for (int i = 0; i < countPoint; i++)
            {
                matrixDistance[i] = new double[countPoint];
            }

            // Создаем словарь для быстрого доступа к индексам точек в маршруте
            var pointIndexMap = routePoints
                .Select((id, index) => new { PointId = id, Index = index })
                .ToDictionary(x => x.PointId, x => x.Index);

            // Получаем только ребра, соединяющие точки маршрута
            var edges = context.Edges
                .Where(e => routePoints.Contains(e.FromPointId) && routePoints.Contains(e.ToPointId))
                .ToList();

            // Заполняем матрицу
            for (int k = 0; k < edges.Count && k < matrix.Length; k++)
            {
                var edge = edges[k];
                int i = pointIndexMap[edge.FromPointId];
                int j = pointIndexMap[edge.ToPointId];

                matrixDistance[i][j] = matrix[k];
            }

            return matrixDistance;
        }
    }
}
