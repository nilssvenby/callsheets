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

    public async Task<CallsheetWithMetadata?> GetAsync(Guid guid, CancellationToken cancellationToken = default)
    {
        CallsheetRecord? callsheetRecord = await _context.Callsheets
          .AsNoTracking().SingleOrDefaultAsync(cr => cr.Guid == guid, cancellationToken);

        if (callsheetRecord is null)
        {
            return null;
        }

        // TODO: Might have to look at this again, if it should throw instead.
        var callsheet = JsonSerializer.Deserialize<Callsheet>(callsheetRecord.CallsheetJson);

        if (callsheet == null)
        {
            return null;
        }

        var metadata = new CallsheetMetadata(
            Guid: callsheetRecord.Guid,
            CreatedAtUtc: callsheetRecord.CreatedAtUtc,
            UpdatedAtUtc: callsheetRecord.UpdatedAtUtc,
            Version: callsheetRecord.Version,
            SchemaVersion: callsheetRecord.SchemaVersion
        );

        return new CallsheetWithMetadata(callsheet, metadata);
    }

    public async Task<CallsheetWithMetadata> SaveAsync(Callsheet callsheet, CancellationToken cancellationToken = default)
    {
        var guid = Guid.NewGuid();

        var now = DateTimeOffset.UtcNow;

        var record = new CallsheetRecord
        {
            Guid = guid,
            CallsheetJson = JsonSerializer.Serialize(callsheet),
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            Version = 1,
            SchemaVersion = 1
        };

        _context.Callsheets.Add(record);
        await _context.SaveChangesAsync(cancellationToken);

        var metadata = new CallsheetMetadata(
            Guid: record.Guid,
            CreatedAtUtc: record.CreatedAtUtc,
            UpdatedAtUtc: record.UpdatedAtUtc,
            Version: record.Version,
            SchemaVersion: record.SchemaVersion
        );

        return new CallsheetWithMetadata(callsheet, metadata);
    }

    public async Task<CallsheetWithMetadata?> UpdateAsync(Guid guid, Callsheet callsheet, CancellationToken cancellationToken = default)
    {
        CallsheetRecord? callsheetRecord = await _context.Callsheets
          .SingleOrDefaultAsync(cr => cr.Guid == guid, cancellationToken);

        if (callsheetRecord is null)
        {
            return null;
        }

        callsheetRecord.CallsheetJson = JsonSerializer.Serialize(callsheet);
        callsheetRecord.UpdatedAtUtc = DateTimeOffset.UtcNow;
        callsheetRecord.Version++;

        await _context.SaveChangesAsync(cancellationToken);

        var metadata = new CallsheetMetadata(
            Guid: callsheetRecord.Guid,
            CreatedAtUtc: callsheetRecord.CreatedAtUtc,
            UpdatedAtUtc: callsheetRecord.UpdatedAtUtc,
            Version: callsheetRecord.Version,
            SchemaVersion: callsheetRecord.SchemaVersion
        );

        return new CallsheetWithMetadata(callsheet, metadata);
    }
}
