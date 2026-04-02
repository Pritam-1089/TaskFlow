namespace TaskFlow.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using TaskFlow.Core.Entities;
using TaskFlow.Core.Interfaces;
using TaskFlow.Infrastructure.Data;

public class ProjectRepository : Repository<Project>, IProjectRepository
{
    public ProjectRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Project>> GetProjectsByUserIdAsync(int userId) =>
        await _context.Projects
            .Where(p => p.Members.Any(m => m.UserId == userId))
            .Include(p => p.CreatedBy)
            .Include(p => p.Members)
            .Include(p => p.Tasks)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

    public async Task<Project?> GetProjectWithMembersAsync(int projectId) =>
        await _dbSet
            .Include(p => p.Members).ThenInclude(m => m.User)
            .Include(p => p.CreatedBy)
            .FirstOrDefaultAsync(p => p.Id == projectId);

    public async Task<Project?> GetProjectWithTasksAsync(int projectId) =>
        await _dbSet
            .Include(p => p.Tasks).ThenInclude(t => t.AssignedTo)
            .Include(p => p.Tasks).ThenInclude(t => t.Comments)
            .Include(p => p.Members).ThenInclude(m => m.User)
            .Include(p => p.CreatedBy)
            .FirstOrDefaultAsync(p => p.Id == projectId);
}
