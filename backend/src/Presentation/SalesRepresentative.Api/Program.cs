using Azure.AI.OpenAI;
using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using SalesRepresentative.Api.Consumers;
using SalesRepresentative.Application.Shared;
using SalesRepresentative.Infrastructure;
using Serilog;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// JWT Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"] ?? "MinhaChaveSuperSecretaDePeloMenos32Caracteres!";
var key = Encoding.ASCII.GetBytes(secretKey);

builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false;
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});

builder.Services.AddAuthorization();
var azureOpenAIEndpoint = builder.Configuration["AzureOpenAI:Endpoint"];
var azureOpenAIApiKey = builder.Configuration["AzureOpenAI:ApiKey"];

if (string.IsNullOrWhiteSpace(azureOpenAIEndpoint))
{
    throw new InvalidOperationException("Configuration 'AzureOpenAI:Endpoint' is required.");
}

if (string.IsNullOrWhiteSpace(azureOpenAIApiKey))
{
    throw new InvalidOperationException("Configuration 'AzureOpenAI:ApiKey' is required.");
}

var azureOpenAIChatClient = new AzureOpenAIClient(
     new Uri(azureOpenAIEndpoint),
     new Azure.AzureKeyCredential(azureOpenAIApiKey));

builder.Services.AddSingleton(azureOpenAIChatClient);
builder.Services.AddSingleton<IConversationStore, InMemoryConversationStore>();

// Repository
builder.Services.AddSingleton<IMessageRepository, InMemoryMessageRepository>();


// Azure DevOps & Knowledge Base
//builder.Services.AddHttpClient<IAzureDevOpsService, AzureDevOpsService>();
//builder.Services.AddSingleton<IKnowledgeBaseService, KnowledgeBaseService>();


// MassTransit
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<MessageSentConsumer>();

    x.UsingInMemory((context, cfg) =>
    {
        cfg.ConfigureEndpoints(context);
    });
});


// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseSerilogRequestLogging();

app.UseCors("AllowAll");

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
