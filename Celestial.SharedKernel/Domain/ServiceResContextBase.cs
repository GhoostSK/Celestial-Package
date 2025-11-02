using System.Text.Json.Serialization;
using Celestial.SharedKernel.Common;

namespace Celestial.SharedKernel.Domain;

/// <summary>
///     Base response type for command handlers.
///     Contains validation errors if any.
/// </summary>
public abstract class ServiceResContextBase
{
    protected ServiceResContextBase()
    {
        Error = new ValidationError();
    }

    [JsonIgnore] public bool HasError => !string.IsNullOrWhiteSpace(Error.Code);

    [JsonIgnore] public ValidationError Error { get; set; }

    public void Failure(ValidationError error)
    {
        Error = error;
    }

    public void Failure(string code, string message)
    {
        Error = new ValidationError(code, message);
    }
}