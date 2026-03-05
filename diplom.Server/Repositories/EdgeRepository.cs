using diplom.Server.Data;
using diplomServer.Models;
using Microsoft.EntityFrameworkCore;

namespace diplom.Server.Repositories
{
    public class EdgeRepository : IEdgeRepository
    {
        private readonly TourismContext _context;

        public EdgeRepository(TourismContext context)
        {
            _context = context;
        }

        public async Task SaveEdgesAsync(List<Edge> edges)
        {
            _context.Edges.AddRange(edges);
            await _context.SaveChangesAsync();
        }

        public async Task<Edge> GetByIdAsync(int edgeId)
        {
            return await _context.Edges.FindAsync(edgeId);
        }

        public async Task<List<Edge>> GetAllAsync()
        {
            return await _context.Edges.ToListAsync();
        }

        public async Task UpdateAsync(Edge edge)
        {
            _context.Edges.Update(edge);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int edgeId)
        {
            var edge = await GetByIdAsync(edgeId);
            if (edge != null)
            {
                _context.Edges.Remove(edge);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Edge>> GetAllWithWeightsAsync()
        {
            return await _context.Edges.Include(e => e.Weight).ToListAsync();
        }
        public async Task<List<Edge>> GetEdgesForPointsAsync(List<int> pointIds)
        {
            return await _context.Edges
                .Where(edge => pointIds.Contains(edge.FromPointId) || pointIds.Contains(edge.ToPointId))
                .ToListAsync();
        }
    }
}
