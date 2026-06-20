using api.Models;

namespace api.Services;

public interface ICallsheetRepository
{
    Task<Callsheet?> GetAsync(Guid guid, CancellationToken cancellationToken = default);
    Task SaveAsync(Callsheet callsheet, CancellationToken cancellationToken = default);
    Task UpdateAsync(Guid guid, Callsheet callsheet, CancellationToken cancellationToken = default);
}
