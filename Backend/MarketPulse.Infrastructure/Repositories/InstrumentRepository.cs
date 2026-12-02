
using MarketPulse.Application.Interfaces.Instruments;
using MarketPulse.Domain.Entities;
using MarketPulse.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MarketPulse.Infrastructure.Repositories;

public class InstrumentRepository : IInstrumentRepository
{
    private readonly MarketPulseDbContext _context;

    public InstrumentRepository(MarketPulseDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Instrument instrument)
    {
        await _context.Instruments.AddAsync(instrument);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
    public async Task<List<Instrument>> GetAllAsync()
    {
        return await _context.Instruments
            .AsNoTracking()
            .OrderBy(x => x.Symbol)
            .ToListAsync();
    }

    public async Task<Instrument?> GetByIdAsync(Guid id)
    {
        return await _context.Instruments
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }
    public async Task<bool> ExistsAsync(string symbol, string exchange)
{
    return await _context.Instruments
        .AnyAsync(x =>
            x.Symbol == symbol &&
            x.Exchange == exchange);
}
}
