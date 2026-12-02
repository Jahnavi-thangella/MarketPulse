
using MarketPulse.Application.DTOs.Instruments;

namespace MarketPulse.Application.Interfaces.Instruments;

public interface IInstrumentService
{
    Task<InstrumentResponse> CreateInstrumentAsync(
        CreateInstrumentRequest request);
        Task<List<InstrumentResponse>> GetAllInstrumentsAsync();

    Task<InstrumentResponse?> GetInstrumentByIdAsync(Guid id);
}
