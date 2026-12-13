namespace MEHWAR.Application.Exceptions;

public class HousingDraftException : Exception
{
    public int StatusCode { get; }
    public IDictionary<string, string[]>? Errors { get; }

    public HousingDraftException(int statusCode, string message,
        IDictionary<string, string[]>? errors = null) : base(message)
    {
        StatusCode = statusCode;
        Errors = errors;
    }
}