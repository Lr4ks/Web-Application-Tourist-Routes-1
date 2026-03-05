using diplom.Server.Data;
using diplom.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace diplom.Server.Repositories
{
    public class WeightRepository : IWeightRepository
    {
        private readonly TourismContext _context;

        public WeightRepository(TourismContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

    
        public async Task<List<Weight>> GetAllAsync()
        {
            return await _context.Weights
                .Include(w => w.Edge)
                .ToListAsync();
        }

        public async Task<Weight> GetByIdAsync(int weightId)
        {
            return await _context.Weights
                .Include(w => w.Edge)
                .FirstOrDefaultAsync(w => w.WeightId == weightId);
        }

        public async Task<IEnumerable<Weight>> GetWeightsByEdgeIdAsync(int edgeId)
        {
            return await _context.Weights
                .Where(w => w.EdgeId == edgeId)
                .Include(w => w.Edge)
                .ToListAsync();
        }

        public async Task AddAsync(Weight weight)
        {
            await _context.Weights.AddAsync(weight);
            await _context.SaveChangesAsync();

        }

        public async Task UpdateAsync(Weight weight)
        {          
            _context.Weights.Update(weight);
            await _context.SaveChangesAsync();        
        }


        public async Task DeleteAsync(int weightId)
        {
            var weight = await _context.Weights.FindAsync(weightId);
            if (weight != null)
            {
                _context.Weights.Remove(weight);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<Weight> GetAnyWeightForOptimization()
        {
            return await _context.Weights
                .Include(w => w.Edge)
                .FirstOrDefaultAsync();
        }
        public async Task<List<Weight>> GetWeightsByCriteriaAsync(int criteria1Value, double criteria1Importance,
                                                            int criteria2Value, double criteria2Importance
                                                           )
        {
            return await _context.Weights
                .Where(w => w.Distance == criteria1Value &&
                            w.DistanceImportance == criteria1Importance &&
                            w.Time == criteria2Value &&
                            w.TimeImportance== criteria2Importance 
                          )
                .Include(w => w.Edge)
                .ToListAsync();
        }
    }
}
