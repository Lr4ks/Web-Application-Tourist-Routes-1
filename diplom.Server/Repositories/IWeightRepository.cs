using diplom.Server.Models;
using diplomServer.Models;

namespace diplom.Server.Repositories
{
    public interface IWeightRepository
    {
        Task<Weight> GetByIdAsync(int weightId);
        Task<List<Weight>> GetAllAsync();
        Task AddAsync(Weight weight);
        Task UpdateAsync(Weight weight);
        Task DeleteAsync(int weightId);
        Task<Weight> GetAnyWeightForOptimization();
        Task<List<Weight>> GetWeightsByCriteriaAsync(int criteria1Value, double criteria1Importance,
                                                            int criteria2Value, double criteria2Importance);
    }
}
