using diplomServer.Models;

namespace diplom.Server.Repositories
{
    public interface IEdgeRepository
    {

        Task SaveEdgesAsync(List<Edge> edges);
        Task<Edge> GetByIdAsync(int edgeId);
        Task<List<Edge>> GetAllAsync();
        Task DeleteAsync(int edgeId);
        Task UpdateAsync(Edge edge);
        Task<List<Edge>> GetAllWithWeightsAsync();
        Task<List<Edge>> GetEdgesForPointsAsync(List<int> pointIds);
    }
}
