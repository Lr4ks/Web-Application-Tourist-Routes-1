using diplom.Server.Data;
using diplom.Server.Models;
using diplomServer.Models;
using Microsoft.EntityFrameworkCore;

namespace diplom.Server.Repositories;

public class UserRepository : IUserRepository
{
    private readonly TourismContext _context;
    private readonly ILogger<UserRepository> _logger;

    public UserRepository(TourismContext context, ILogger<UserRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<User?> GetByIdAsync(int userId)
    {
        try
        {
            return await _context.Users
                .Include(u => u.Trails)
                .FirstOrDefaultAsync(u => u.UserId == userId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user by ID");
            throw;
        }
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        try
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserEmail == email);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user by email");
            throw;
        }
    }

    public async Task<User> CreateAsync(User user)
    {
        try
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user");
            throw;
        }
    }

    public async Task UpdateAsync(User user)
    {
        try
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user");
            throw;
        }
    }

    public async Task DeleteAsync(int userId)
    {
        try
        {
            var user = await GetByIdAsync(userId);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user");
            throw;
        }
    }

    public async Task<bool> ExistsAsync(string email)
    {
        return await _context.Users
            .AnyAsync(u => u.UserEmail == email);
    }
}