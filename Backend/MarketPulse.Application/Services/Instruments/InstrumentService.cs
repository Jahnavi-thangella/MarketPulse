
using MarketPulse.Application.DTOs.Instruments;
using MarketPulse.Application.Interfaces.Instruments;
using MarketPulse.Domain.Entities;
using MarketPulse.Application.Exceptions;

namespace MarketPulse.Application.Services.Instruments;

public class InstrumentService : IInstrumentService
{
   private readonly IInstrumentRepository _repository;

public InstrumentService(IInstrumentRepository repository)
{
    _repository = repository;
}

    public async Task<InstrumentResponse> CreateInstrumentAsync(
    CreateInstrumentRequest request)
{
    var symbol = request.Symbol.Trim().ToUpperInvariant();
    var exchange = request.Exchange.Trim().ToUpperInvariant();

    var exists = await _repository.ExistsAsync(symbol, exchange);

    if (exists)
    {
        throw new DuplicateInstrumentException(
            $"Instrument {symbol} already exists in {exchange}.");
    }

    var instrument = new Instrument
    {
        Id = Guid.NewGuid(),
        Symbol = symbol,
        Name = request.Name.Trim(),
        Exchange = exchange,
        Currency = request.Currency.Trim().ToUpperInvariant(),
        IsActive = true,
        CreatedAtUtc = DateTime.UtcNow
    };

    await _repository.AddAsync(instrument);
    await _repository.SaveChangesAsync();

    return MapToResponse(instrument);
}
     public async Task<List<InstrumentResponse>> GetAllInstrumentsAsync()
    {
        var instruments = await _repository.GetAllAsync();

        return instruments
            .Select(MapToResponse)
            .ToList();
    }

    public async Task<InstrumentResponse?> GetInstrumentByIdAsync(Guid id)
    {
        var instrument = await _repository.GetByIdAsync(id);

        if (instrument is null)
        {
            return null;
        }

        return MapToResponse(instrument);
    }

    private static InstrumentResponse MapToResponse(Instrument instrument)
    {
        return new InstrumentResponse
        {
            Id = instrument.Id,
            Symbol = instrument.Symbol,
            Name = instrument.Name,
            Exchange = instrument.Exchange,
            Currency = instrument.Currency,
            IsActive = instrument.IsActive,
            CreatedAtUtc = instrument.CreatedAtUtc
        };
    }
}
