using Microsoft.AspNetCore.Authentication;
using SalesRepresentative.Infrastructure.Persistence.InternalServices;
using SalesRepresentative.Reissues.Api.Authentication;
using SalesRepresentative.Reissues.Api.Features.Reissues;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddReissuesDatabase(builder.Configuration);
builder.Services.AddAuthentication("ReissueToken")
    .AddScheme<AuthenticationSchemeOptions, ReissueTokenAuthenticationHandler>("ReissueToken", _ => { });
builder.Services.AddAuthorization();

var app = builder.Build();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
