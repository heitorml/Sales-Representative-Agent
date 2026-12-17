using Microsoft.AspNetCore.Authentication;
using SalesRepresentative.Eligibility.Api.Authentication;
using SalesRepresentative.Eligibility.Api.Features.Eligibility;
using SalesRepresentative.Infrastructure.Persistence.InternalServices;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEligibilityDatabase(builder.Configuration);
builder.Services.AddAuthentication("EligibilityBasic")
    .AddScheme<AuthenticationSchemeOptions, EligibilityBasicAuthenticationHandler>("EligibilityBasic", _ => { });
builder.Services.AddAuthorization();

var app = builder.Build();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
