using System.ComponentModel.DataAnnotations;
namespace MarketPulse.Application.DTOs.Instruments;




public class CreateInstrumentRequest
{
    [Required]
    [StringLength(20)]
    public string Symbol { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Exchange { get; set; } = string.Empty;

    [Required]
    [StringLength(3, MinimumLength = 3)]
    [RegularExpression("^[A-Za-z]{3}$",
        ErrorMessage = "Currency must contain exactly 3 letters.")]
    public string Currency { get; set; } = string.Empty;
}
