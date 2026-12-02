
using MarketPulse.Domain.Entities;

namespace MarketPulse.Application.Interfaces.Instruments;

public interface IInstrumentRepository
{
    Task AddAsync(Instrument instrument);
    Task SaveChangesAsync();
    Task<List<Instrument>> GetAllAsync();

    Task<Instrument?> GetByIdAsync(Guid id);
    Task<bool> ExistsAsync(string symbol, string exchange);
}
