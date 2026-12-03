# DemeterServer

The service behind Demeter, connecting recipes, people, and nutritional information.

## Secrets

Anything private or environment-specific lives in `.secrets/` (gitignored) as compiled C# constants, one file per concern. The csproj compiles every `.secrets/**/*.cs`, so the build fails if a file is missing. Nothing outside `.secrets/` names a specific service or holds a credential.

Create each file below in `.secrets/` and fill in the values.

### `.secrets/DbKeys.cs`

Postgres connection strings. Which one is used where is noted in the comments.

```csharp
namespace Demeter.Server.secrets
{
    public static class DbKeys
    {
        // Direct: used by the design-time factory for dotnet ef
        public const string DATABASE_URL =
            "Host=" +
            "Database=" +
            "Username=" +
            "Password=" +
            "SSL Mode=";

        // Pooled: used by the running app in Program.cs
        public const string DATABASE_URL_POOLED =
            "Host=" +
            "Database=" +
            "Username=" +
            "Password=" +
            "SSL Mode=";
    }
}
```

### `.secrets/EmailKeys.cs`

SMTP login for whichever email service you use. Emails (confirmation, password reset) are sent over plain SMTP with MailKit, so changing service means changing these constants only. Use the SMTP relay details your service gives you; they are usually separate from its web API key.

```csharp
namespace Demeter.Server.secrets
{
    // SMTP login for whichever email service you use. Leave SMTP_HOST empty to only log emails (Development only).
    public static class EmailKeys
    {
        public const string SMTP_HOST = "";
        public const int SMTP_PORT = 587;
        public const string SMTP_USERNAME = "";
        public const string SMTP_PASSWORD = "";
        public const string SENDER_EMAIL = "";
        public const string SENDER_NAME = "Demeter";
    }
}
```

| Constant                          | Meaning                                                                                                                                        |
| --------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------- |
| `SMTP_HOST`                       | The service's SMTP server. Empty means emails are only logged to the console, and only in Development; any other environment fails at startup. |
| `SMTP_PORT`                       | 587 (STARTTLS) or 465 (implicit TLS). TLS is always required.                                                                                  |
| `SMTP_USERNAME` / `SMTP_PASSWORD` | The SMTP login and SMTP key from your service (not its web API key).                                                                           |
| `SENDER_EMAIL`                    | Address emails come from. Must be a sender or domain verified with your email service.                                                         |
| `SENDER_NAME`                     | Display name shown to recipients.                                                                                                              |