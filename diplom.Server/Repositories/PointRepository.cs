using diplom.Server.Data;
using diplomServer.Models;
using Microsoft.EntityFrameworkCore;

namespace diplom.Server.Repositories
{
    public class PointRepository : IPointRepository
    {
        private readonly TourismContext _context;

        public PointRepository(TourismContext context)
        {
            _context = context;
        }

        public async Task SavePointsAsync(List<Point> points)
        {
            foreach (var point in points)
            {
                if (point.PointId == 0)
                    await _context.Points.AddAsync(point);
                else
                    _context.Points.Update(point);
            }
            await _context.SaveChangesAsync();
        }

        public async Task<Point> GetByIdAsync(int pointId)
        {
            return await _context.Points.FindAsync(pointId);
        }
    }
}



