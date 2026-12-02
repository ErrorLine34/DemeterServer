using System.ComponentModel.DataAnnotations;

namespace Demeter.Server.Contracts;

public record LoginRequest(
    [property: Required, StringLength(254)] string Identifier,
    [property: Required, StringLength(128)] string Password);

public record LoginResponse(
    string Token,
    DateTimeOffset ExpiresAt);