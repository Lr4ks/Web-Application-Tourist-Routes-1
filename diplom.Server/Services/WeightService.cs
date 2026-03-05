using diplom.Server.Models;
using diplom.Server.Repositories;

namespace diplom.Server.Services
{
    public class WeightService
    {
        private readonly IWeightRepository _weightRepository;

        public WeightService(IWeightRepository weightRepository)
        {
            _weightRepository = weightRepository;
        }

        public async Task<bool> AddWeightAsync(Weight weight)
        {
            await _weightRepository.AddAsync(weight);
            return true;
        }

        public async Task<Weight> GetWeightByIdAsync(int weightId)
        {
            return await _weightRepository.GetByIdAsync(weightId);
        }

        public async Task<List<Weight>> GetAllWeightsAsync()
        {
            return await _weightRepository.GetAllAsync();
        }

        public async Task<bool> UpdateWeightAsync(Weight weight)
        {
            var existingWeight = await _weightRepository.GetByIdAsync(weight.WeightId);
            if (existingWeight == null)
            {
                return false;
            }

            await _weightRepository.UpdateAsync(weight);
            return true;
        }

        public async Task<bool> DeleteWeightAsync(int weightId)
        {
            var existingWeight = await _weightRepository.GetByIdAsync(weightId);
            if (existingWeight == null)
            {
                return false;
            }

            await _weightRepository.DeleteAsync(weightId);
            return true;
        }

        public async Task<List<Weight>> GetWeightsByCriteriaAsync(int criteria1Value, double criteria1Importance,
                                                           int criteria2Value, double criteria2Importance,
                                                           int criteria3Value, double criteria3Importance)
        {
            return await _weightRepository.GetWeightsByCriteriaAsync(criteria1Value, criteria1Importance, criteria2Value, criteria2Importance);
        }
    }
}
