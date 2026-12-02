namespace Demeter.Server.Contracts
{
    public class UserDtos
    {

        public sealed record UserProfileResponse(
            string? Username,
            string? DisplayName
        );

    }
}
