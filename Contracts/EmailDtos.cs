using System.ComponentModel.DataAnnotations;

namespace Demeter.Server.Contracts;

public record ForgottenPasswordRequest(
    [property: Required, EmailAddress, StringLength(254)]
    string Email);

public record ResetPasswordRequest(
    [property: Required, StringLength(450)]
    string UserId,

    [property: Required, StringLength(2048)]
    string Token,

    [property: Required, StringLength(128)]
    string NewPassword);