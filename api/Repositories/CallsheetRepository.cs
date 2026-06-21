using api.Models;
using api.Contexts;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace api.Repositories;

public class CallsheetRepository : ICallsheetRepository
{
    private readonly CallsheetContext _context;

    public CallsheetRepository(CallsheetContext context)
    {
        _context = context;
    }

    public async Task<Callsheet?> GetAsync(Guid guid, CancellationToken cancellationToken = default)
    {
        CallsheetRecord? callsheetRecord = await _context.Callsheets
          .AsNoTracking().FirstOrDefaultAsync(cr => cr.Guid == guid, cancellationToken);

        if (callsheetRecord is null)
        {
            return null;
        }

        return JsonSerializer.Deserialize<Callsheet>(callsheetRecord.CallsheetJson);
    }

    public async Task<Guid> SaveAsync(Callsheet callsheet, CancellationToken cancellationToken = default)
    {
        var guid = Guid.NewGuid();

        var record = new CallsheetRecord
        {
            Guid = guid,
            CallsheetJson = JsonSerializer.Serialize(callsheet)
        };

        _context.Callsheets.Add(record);
        await _context.SaveChangesAsync(cancellationToken);

        return guid;
    }

    public async Task UpdateAsync(Guid guid, Callsheet callsheet, CancellationToken cancellationToken = default)
    {

    }
}
