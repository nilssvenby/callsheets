using api.Repositories;
using api.Dtos;
using api.Extensions;

namespace api.Services;

public class CallsheetService : ICallsheetService
{
    private readonly ICallsheetRepository _repo;

    public CallsheetService(ICallsheetRepository repo)
    {
        _repo = repo;
    }

    public async Task<CallsheetResponseDto?> GetAsync(Guid guid, CancellationToken cancellationToken = default)
    {
        var callsheetWithMetadata = await _repo.GetAsync(guid, cancellationToken);

        if (callsheetWithMetadata == null)
        {
            return null;
        }

        return callsheetWithMetadata.ToResponseDto();
    }

    public async Task<CallsheetResponseDto> CreateAsync(CallsheetDto callsheet, CancellationToken cancellationToken = default)
    {
        var callsheetWithMetadata = await _repo.SaveAsync(callsheet.ToModel(), cancellationToken);

        return callsheetWithMetadata.ToResponseDto();
    }

    public async Task<CallsheetResponseDto?> UpdateAsync(Guid guid, CallsheetDto callsheet, CancellationToken cancellationToken = default)
    {
        var callsheetWithMetadata = await _repo.UpdateAsync(guid, callsheet.ToModel(), cancellationToken);

        if (callsheetWithMetadata == null)
        {
            return null;
        }

        return callsheetWithMetadata.ToResponseDto();
    }
}
