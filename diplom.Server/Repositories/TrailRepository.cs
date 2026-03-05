using diplom.Server.Data;
using diplom.Server.DTO;
using diplom.Server.Models;
using diplom.Server.Repositories;
using diplomServer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Text.Json;

public class TrailRepository : ITrailRepository
{
    private readonly TourismContext _context;

    public TrailRepository(TourismContext context)
    {
        _context = context;
    }

    public async Task<Trail?> GetByIdAsync(int trailId)
    {
        return await _context.Trails.FindAsync(trailId);
    }

    public async Task<Trail?> GetByIdWithDetailsAsync(int trailId)
    {
        return await _context.Trails
            .Include(t => t.Trail_points)
            .FirstOrDefaultAsync(t => t.TrailId == trailId);
    }

    public async Task SaveAsync(Trail trail)
    {
        if (trail.TrailId == 0)
        {
            await _context.Trails.AddAsync(trail);
        }
        else
        {
            _context.Trails.Update(trail);
        }
        await _context.SaveChangesAsync();
    }

    public async Task SaveTrailPointsAsync(List<Trail_point> trailPoints)
    {
        _context.Trail_points.AddRange(trailPoints);
        await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        await _context.Database.BeginTransactionAsync();
    }
    public async Task<List<Trail>> GetAllByUserIdAsync(int userId)
    {
        return await _context.Trails
            .Include(t => t.Trail_points) 
                .ThenInclude(tp => tp.Point) 
            .Where(t => t.UserId == userId)
            .ToListAsync();
    }

}