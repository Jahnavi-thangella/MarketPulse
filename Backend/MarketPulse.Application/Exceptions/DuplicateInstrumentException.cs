namespace MarketPulse.Application.Exceptions;

public class DuplicateInstrumentException : Exception
{
    public DuplicateInstrumentException(string message)
        : base(message)
    {
    }
}