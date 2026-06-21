using api.Dtos;

namespace api.Services;

public interface ICallsheetService
{
    Task<CallsheetResponseDto?> GetAsync(Guid guid, CancellationToken cancellationToken = default);
    Task<CallsheetResponseDto> CreateAsync(CallsheetDto callsheet, CancellationToken cancellationToken = default);
    Task<CallsheetResponseDto?> UpdateAsync(Guid guid, CallsheetDto callsheet, CancellationToken cancellationToken = default);
}
