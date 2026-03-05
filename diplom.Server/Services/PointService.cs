using diplom.Server.Repositories;
using diplomServer.Models;

namespace diplom.Server.Services
{
    public class PointService
    {
        private readonly IPointRepository _pointRepository;

        public PointService(IPointRepository pointRepository)
        {
            _pointRepository = pointRepository;
        }

        public async Task<bool> AddPointAsync(Point point)
        {
            var points = new List<Point> { point };
            await _pointRepository.SavePointsAsync(points);
            return true;
        }

        public async Task<Point> GetPointByIdAsync(int pointId)
        {
            return await _pointRepository.GetByIdAsync(pointId);
        }


    }
}
