using Microsoft.EntityFrameworkCore;
using api.Models;

namespace api.Contexts;

public class CallsheetContext : DbContext
{
    public CallsheetContext(DbContextOptions<CallsheetContext> options) : base(options) { }

    public DbSet<CallsheetRecord> Callsheets { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("callsheets");
    }
}
