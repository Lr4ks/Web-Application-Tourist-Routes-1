using diplom.Server.DTO;
using diplomServer.Models;

namespace diplom.Server.Repositories
{
    public interface ITrailRepository
    {
        Task<Trail?> GetByIdAsync(int trailId);
        Task<Trail?> GetByIdWithDetailsAsync(int trailId);
        Task SaveAsync(Trail trail);
        Task SaveTrailPointsAsync(List<Trail_point> trailPoints);
        Task BeginTransactionAsync();
        Task<List<Trail>> GetAllByUserIdAsync(int userId);
    }
}
