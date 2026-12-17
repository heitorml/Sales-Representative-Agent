using Azure.AI.OpenAI;
using ChatSystem.Api.Features.Messages.Consumers;
using ChatSystem.Api.Infrastructure;
using ChatSystem.Api.Shared;
using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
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
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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

var azureOpenAIChatClient = new AzureOpenAIClient(
     new Uri(builder.Configuration["AzureOpenAI:Endpoint"]),
     new Azure.AzureKeyCredential(builder.Configuration["AzureOpenAI:ApiKey"]));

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
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging();

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

// Security Headers - Content Security Policy
app.Use(async (context, next) =>
{
    context.Response.Headers.Append("Content-Security-Policy",
        "default-src 'self'; " +
        "script-src 'self' 'unsafe-inline' 'unsafe-eval'; " + // Allow Vite/Dev
        "style-src 'self' 'unsafe-inline'; " +
        "img-src 'self' data: https: http:; " +
        "connect-src 'self' ws: http://localhost:* https://*.openai.azure.com;");
    await next();
});

app.MapControllers();

app.Run();
