using api.Models;

namespace api.Services;

public interface ICallsheetRepository
{
    Task<Callsheet?> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task SaveAsync(Callsheet callsheet, CancellationToken cancellationToken = default);
    Task UpdateAsync(Callsheet callsheet, CancellationToken cancellationToken = default);
}
