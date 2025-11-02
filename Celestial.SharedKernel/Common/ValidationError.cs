namespace Celestial.SharedKernel.Common;

/// <summary>
///     Standard validation error model for all responses.
/// </summary>
public sealed class ValidationError
{
    public ValidationError()
    {
    }

    public ValidationError(string code, string message)
    {
        Code = code;
        Message = message;
    }

    public string? Code { get; set; }
    public string? Message { get; set; }

    public static ValidationError UnhandledValidationError(string code, string message)
    {
        return new ValidationError(code, message);
    }
}