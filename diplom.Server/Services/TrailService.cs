using diplom.Server.Algorithms;
using diplom.Server.Algorithms.ACO;
using diplom.Server.Algorithms.TOPSIS;
using diplom.Server.Data;
using diplom.Server.DTO;
using diplom.Server.Models;
using diplom.Server.Repositories;
using diplomServer.Models;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Math.EC;
using System.Diagnostics;

namespace diplom.Server.Services
{
    public class TrailService
    {
        private readonly TourismContext _context;
        private readonly ITrailRepository _trailRepository;
        private readonly IPointRepository _pointRepository;
        private readonly IEdgeRepository _edgeRepository;
        private readonly IUserRepository _userRepository;
        private readonly ILogger<TrailService> _logger;

        public TrailService(
            TourismContext context,
            ITrailRepository trailRepository,
            IPointRepository pointRepository,
            IEdgeRepository edgeRepository,
            IUserRepository userRepository,
            ILogger<TrailService> logger)
        {
            _context = context;
            _trailRepository = trailRepository;
            _pointRepository = pointRepository;
            _edgeRepository = edgeRepository;
            _userRepository = userRepository;
            _logger = logger;
        }

        public async Task<IActionResult> SaveCompleteTrailDataAsync(CompleteTrailDataDto trailData)
        {
            await _trailRepository.BeginTransactionAsync();
            try
            {
                var trail = new Trail
                {
                    Name = trailData.Name,
                    UserId = trailData.UserId
                };

                await _trailRepository.SaveAsync(trail);

                var points = trailData.Points.Select((dto, idx) => new Point
                {
                    Latitude = (decimal)dto.Latitude,
                    Longitude = (decimal)dto.Longitude,
                    OrderId = idx
                }).ToList();

                await _pointRepository.SavePointsAsync(points);

                var idMapping = new Dictionary<int, int>();
                for (int i = 0; i < trailData.Points.Count; i++)
                {
                    idMapping[i + 1] = points[i].PointId;
                }

                var trailPoints = points.Select((p, index) => new Trail_point
                {
                    TrailId = trail.TrailId,
                    PointId = p.PointId
                }).ToList();

                await _trailRepository.SaveTrailPointsAsync(trailPoints);

                var distanceMatrix = trailData.DistanceMatrix;
                var timeMatrix = trailData.TimeMatrix;
                var edges = new List<Edge>();
                foreach (var e in trailData.Edges)
                {
                    if (!idMapping.TryGetValue(e.FromPointId, out var realFromId) ||
                        !idMapping.TryGetValue(e.ToPointId, out var realToId))
                    {
                        _logger.LogWarning($"Пропущено ребро {e.FromPointId}->{e.ToPointId} - не найдено соответствие ID");
                        continue;
                    }

                    var fromIndex = points.FindIndex(p => p.PointId == realFromId);
                    var toIndex = points.FindIndex(p => p.PointId == realToId);

                    edges.Add(new Edge
                    {
                        FromPointId = realFromId,
                        ToPointId = realToId,
                        Weight = new Weight
                        {
                            Distance = trailData.DistanceMatrix[fromIndex][toIndex],
                            DistanceImportance = e.DistanceCriteria,
                            Time = trailData.TimeMatrix[fromIndex][toIndex],
                            TimeImportance = e.TimeCriteria
                        }
                    });
                }

                await _edgeRepository.SaveEdgesAsync(edges);

                var (criteriaMatrix, importanceValues) = Addition.GetMatrixCriteria(_context, trail.TrailId);
                var topsisResult = Topsis.CalculateTopsis(criteriaMatrix, importanceValues);
                var matrixDistance = Addition.GetMatrixDistance(_context, trail.TrailId, topsisResult);
                var parameters = new ACOParameters(a: 1.0, b: 2.0, f: 0.5);
                AntColonyOptimizer optimizer = new AntColonyOptimizer(parameters, points.Count(), points.Count(), matrixDistance);

                Console.WriteLine("Лучший путь: " + string.Join(" -> ", optimizer.bestPath));

                for (int order = 0; order < optimizer.bestPath.Count; order++)
                {
                    var pointIndex = optimizer.bestPath[order];
                    points[pointIndex].OrderId = order + 1;
                }
                await _pointRepository.SavePointsAsync(points);
                await _context.SaveChangesAsync();
                await _context.Database.CommitTransactionAsync();

                _logger.LogInformation($"Маршрут {trail.TrailId} сохранен. Оптимальный порядок: {string.Join("->", points.OrderBy(p => p.OrderId).Select(p => p.PointId))}");

                var response = new ResponseDto
                {
                    OrderedPoints = points
        .OrderBy(p => p.OrderId)
        .Select(p => new PointResponseDto
        {
            Latitude = (double)p.Latitude,
            Longitude = (double)p.Longitude,
            OrderId = p.OrderId
        })
        .ToList(),
                };

                _logger.LogInformation($"Маршрут {trail.TrailId} успешно сохранен");

                return new OkObjectResult(response);
            }
            catch (Exception ex)
            {
                await _context.Database.RollbackTransactionAsync();
                _logger.LogError(ex, "Ошибка сохранения маршрута");
                return new ObjectResult(new { Error = ex.Message })
                {
                    StatusCode = 500
                };
            }
        }

        public async Task<UserGetInformationDto> GetUserProfileDataAsync(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            var userDto = new UserInformationDto
            {
                Name = user.FIO,
                Email = user.UserEmail,
                Phone = user.UserPhone
            };

            var trails = await _trailRepository.GetAllByUserIdAsync(userId);

            var savedRoutes = trails.Select((Trail trail) =>
            {
                int pointCount = trail.Trail_points?.Count() ?? 0;

                // Log the trail name and the count of Trail_points
                Console.WriteLine($"Trail Name: {trail.Name}, Trail Points Count: {pointCount}");

                return new TrailResponseDto
                {
                    Name = trail.Name,
                    PointTrail = trail.Trail_points.Select((Trail_point tp) => new PointDto
                    {
                        Longitude = (double)tp.Point.Longitude,
                        Latitude = (double)tp.Point.Latitude,
                        OrderId = tp.Point.OrderId // Assuming OrderId is part of PointDto
                    }).ToList() // Populate the PointTrail with PointDto objects
                };
            }).ToList();

            return new UserGetInformationDto
            {
                userInformationDto = userDto,
                SavedRoutes = savedRoutes
            };
        }
    }
}
