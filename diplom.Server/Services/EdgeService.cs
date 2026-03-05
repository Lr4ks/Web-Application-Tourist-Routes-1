using diplom.Server.Models;
using diplom.Server.Repositories;
using diplomServer.Models;

namespace diplom.Server.Services
{
    public class EdgeService
    {
        private readonly IEdgeRepository _edgeRepository;

        public EdgeService(IEdgeRepository edgeRepository)
        {
            _edgeRepository = edgeRepository;
        }

        public async Task<bool> AddEdgeAsync(Edge edge)
        {
            await _edgeRepository.SaveEdgesAsync(new List<Edge> { edge });
            return true; 
        }

        public async Task<Edge> GetEdgeByIdAsync(int edgeId)
        {
            return await _edgeRepository.GetByIdAsync(edgeId);
        }

        public async Task<List<Edge>> GetAllEdgesAsync()
        {
            return await _edgeRepository.GetAllAsync();
        }

        public async Task<bool> UpdateEdgeAsync(Edge edge)
        {
            var existingEdge = await _edgeRepository.GetByIdAsync(edge.EdgeId);
            if (existingEdge == null)
            {
                return false; 
            }

            await _edgeRepository.UpdateAsync(edge);
            return true; 
        }
        public async Task<List<Edge>> GetAllWithWeightsAsync(Edge edge)
        {
            return await _edgeRepository.GetAllWithWeightsAsync();
        }

        public async Task<bool> DeleteEdgeAsync(int edgeId)
        {
            var existingEdge = await _edgeRepository.GetByIdAsync(edgeId);
            if (existingEdge == null)
            {
                return false;
            }

            await _edgeRepository.DeleteAsync(edgeId);
            return true;
        }
    }
}
