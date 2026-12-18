using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace SalesRepresentative.Eligibility.Api.Authentication;

public sealed class EligibilityBasicAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    IConfiguration configuration)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var authorization = Request.Headers.Authorization.ToString();
        if (!authorization.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
            return Task.FromResult(AuthenticateResult.NoResult());

        string decoded;
        try
        {
            decoded = Encoding.ASCII.GetString(Convert.FromBase64String(authorization[6..].Trim()));
        }
        catch (FormatException)
        {
            return Task.FromResult(AuthenticateResult.Fail("Invalid Basic authorization header."));
        }

        var separatorIndex = decoded.IndexOf(':');
        if (separatorIndex < 0)
            return Task.FromResult(AuthenticateResult.Fail("Invalid Basic credentials."));

        var configuredUser = configuration["EligibilityService:User"];
        var configuredPassword = configuration["EligibilityService:Password"];
        var suppliedUser = decoded[..separatorIndex];
        var suppliedPassword = decoded[(separatorIndex + 1)..];
        if (string.IsNullOrEmpty(configuredUser) || string.IsNullOrEmpty(configuredPassword)
            || !FixedTimeEquals(suppliedUser, configuredUser) || !FixedTimeEquals(suppliedPassword, configuredPassword))
            return Task.FromResult(AuthenticateResult.Fail("Invalid Basic credentials."));

        var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, suppliedUser)], Scheme.Name);
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name)));
    }

    private static bool FixedTimeEquals(string first, string second) =>
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(first), Encoding.UTF8.GetBytes(second));
}
