using Firstlight.Modules.Knowledge.Domain;

namespace Firstlight.Modules.Knowledge.Tests;

internal static class Documents
{
    public static DocumentContent Content(
        string code = "RB-PAY-001",
        string team = "payments",
        string service = "payments-api",
        string title = "Slow payments",
        string date = "2026-05-12",
        string body = "Check the database.") =>
        new(code, team, service, title, DateOnly.Parse(date, System.Globalization.CultureInfo.InvariantCulture), body);
}
