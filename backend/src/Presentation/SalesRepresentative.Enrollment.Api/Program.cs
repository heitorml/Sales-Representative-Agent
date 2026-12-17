using Microsoft.AspNetCore.Authentication;
using SalesRepresentative.Enrollment.Api.Authentication;
using SalesRepresentative.Enrollment.Api.Features.Enrollment;
using SalesRepresentative.Infrastructure.Persistence.InternalServices;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEnrollmentDatabase(builder.Configuration);
builder.Services.AddAuthentication("EnrollmentBasic")
    .AddScheme<AuthenticationSchemeOptions, EnrollmentBasicAuthenticationHandler>("EnrollmentBasic", _ => { });
builder.Services.AddAuthorization();

var app = builder.Build();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
