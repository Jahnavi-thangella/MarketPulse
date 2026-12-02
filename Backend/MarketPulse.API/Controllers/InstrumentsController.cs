
using MarketPulse.Application.DTOs.Instruments;
using MarketPulse.Application.Interfaces.Instruments;
using Microsoft.AspNetCore.Mvc;
using MarketPulse.Application.Exceptions;
namespace MarketPulse.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InstrumentsController : ControllerBase
{
    private readonly IInstrumentService _service;

    public InstrumentsController(IInstrumentService service)
    {
        _service = service;
    }

    [HttpPost]
public async Task<IActionResult> CreateInstrument(
    [FromBody] CreateInstrumentRequest request)
{
    try
    {
        var result = await _service.CreateInstrumentAsync(request);

        return CreatedAtAction(
            nameof(GetInstrumentById),
            new { id = result.Id },
            result);
    }
    catch (DuplicateInstrumentException ex)
    {
        return Conflict(new
        {
            message = ex.Message
        });
    }
}
    // GET: api/Instruments
    [HttpGet]
    public async Task<IActionResult> GetAllInstruments()
    {
        var result = await _service.GetAllInstrumentsAsync();

        return Ok(result);
    }

    // GET: api/Instruments/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetInstrumentById(Guid id)
    {
        var result = await _service.GetInstrumentByIdAsync(id);

        if (result is null)
        {
            return NotFound(new
            {
                message = $"Instrument with ID {id} was not found."
            });
        }

        return Ok(result);
    }
}
