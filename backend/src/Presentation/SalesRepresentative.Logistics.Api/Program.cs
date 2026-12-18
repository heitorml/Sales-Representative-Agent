using SalesRepresentative.Infrastructure.Persistence.InternalServices;
using SalesRepresentative.Logistics.Api.Features.Logistics;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddLogisticsDatabase(builder.Configuration);

var app = builder.Build();
app.UseHttpsRedirection();
app.MapControllers();
app.Run();
