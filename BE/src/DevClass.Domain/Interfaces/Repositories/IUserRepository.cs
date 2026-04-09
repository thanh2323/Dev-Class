using DevClass.Domain.Entities;
using DevClass.Domain.Interfaces;

namespace DevClass.Domain.Interfaces.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<User?> GetByIdWithRoomsAsync(Guid id, CancellationToken ct = default);
}