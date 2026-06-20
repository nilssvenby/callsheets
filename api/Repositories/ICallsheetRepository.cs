using api.Models;

namespace api.Repositories;

public interface ICallsheetRepository
{
    Task<Callsheet?> GetAsync(Guid guid, CancellationToken cancellationToken = default);
    Task<Guid> SaveAsync(Callsheet callsheet, CancellationToken cancellationToken = default);
    Task UpdateAsync(Guid guid, Callsheet callsheet, CancellationToken cancellationToken = default);
}
