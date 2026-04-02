namespace TaskFlow.Core.Interfaces;

using TaskFlow.Core.Entities;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
}
