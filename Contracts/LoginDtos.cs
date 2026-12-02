using System.ComponentModel.DataAnnotations;

namespace Demeter.Server.Contracts;

public record LoginRequest(
    [property: Required, StringLength(254)] string Identifier,
    [property: Required, StringLength(128)] string Password,
    [property: Required] string UserAgent);

public record LoginResponse(
    string Token,
    DateTimeOffset ExpiresAt);