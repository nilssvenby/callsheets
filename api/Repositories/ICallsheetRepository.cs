using api.Models;

namespace api.Repositories;

public interface ICallsheetRepository
{
    Task<CallsheetWithMetadata?> GetAsync(Guid guid, CancellationToken cancellationToken = default);
    Task<CallsheetWithMetadata> SaveAsync(Callsheet callsheet, CancellationToken cancellationToken = default);
    Task<CallsheetWithMetadata?> UpdateAsync(Guid guid, Callsheet callsheet, CancellationToken cancellationToken = default);
}
