using diplomServer.Models;

namespace diplom.Server.Repositories
{
    public interface IPointRepository
    {
        Task SavePointsAsync(List<Point> points);

        Task<Point> GetByIdAsync(int pointId);
    }

}
