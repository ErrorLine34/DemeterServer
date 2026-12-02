using System.ComponentModel.DataAnnotations;

namespace Demeter.Server.Contracts;

public record RegisterRequest(
    [property: Required, StringLength(30, MinimumLength = 6)]
    [property: RegularExpression("^[a-z0-9]{3}[a-z0-9_-]*$",
        ErrorMessage = "First 3 characters must be letters or digits; the rest can be either letters, digits, - or _.")]
    string Username,

    [property: Required, EmailAddress, StringLength(254)]
    string Email,

    [property: Required, StringLength(128)]
    string Password,

    [property: StringLength(25)]
    string? DisplayName);