using Microsoft.AspNetCore.Authentication;
using SalesRepresentative.Balance.Api.Authentication;
using SalesRepresentative.Balance.Api.Features.Balance;
using SalesRepresentative.Infrastructure.Persistence.InternalServices;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddBalanceDatabase(builder.Configuration);
builder.Services.AddAuthentication("BalanceToken")
    .AddScheme<AuthenticationSchemeOptions, BalanceTokenAuthenticationHandler>("BalanceToken", _ => { });
builder.Services.AddAuthorization();

var app = builder.Build();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
