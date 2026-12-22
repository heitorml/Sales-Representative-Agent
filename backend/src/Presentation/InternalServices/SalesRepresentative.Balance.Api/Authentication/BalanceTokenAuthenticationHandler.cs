using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace SalesRepresentative.Balance.Api.Authentication;

public sealed class BalanceTokenAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    IConfiguration configuration)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var expectedToken = configuration["SaldoService:Token"];
        var suppliedToken = Request.Headers["token"].ToString();


        if (string.IsNullOrWhiteSpace(expectedToken) || string.IsNullOrWhiteSpace(suppliedToken) || 
             !CryptographicOperations.FixedTimeEquals
                (
                    Encoding.UTF8.GetBytes(suppliedToken),
                    Encoding.UTF8.GetBytes(expectedToken))
                ) /*Security*/
            return Task.FromResult(AuthenticateResult.Fail("Invalid internal service token."));


        var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, Scheme.Name)], Scheme.Name);

        return Task.FromResult(
            AuthenticateResult.Success(
                new AuthenticationTicket(
                    new ClaimsPrincipal(identity),
                    Scheme.Name)
                )
            );
    }
}
