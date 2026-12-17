using SalesRepresentative.Cards.Api.Features.Cards;
using SalesRepresentative.Infrastructure.Persistence.InternalServices;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddCardsDatabase(builder.Configuration);

var app = builder.Build();
app.UseHttpsRedirection();
app.MapControllers();
app.Run();
