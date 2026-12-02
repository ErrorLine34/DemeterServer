namespace Demeter.Server.Contracts;
public class ApiResults
{
    public record Response(string ErrorCode, string ErrorMessage);

    public static IResult InvalidCredentials() =>
    Results.Json(
        new Response("InvalidCredentials", "The provided credentials are invalid."),
        statusCode: StatusCodes.Status401Unauthorized);

}