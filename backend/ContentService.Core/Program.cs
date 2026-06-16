using ContentService.Core.Configuration;
using ContentService.Core.EndpointsSettings;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddConfiguration(builder.Configuration);

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddEndpoints(typeof(Program).Assembly);

builder.Services.AddSwaggerGen();

var app = builder.Build();

app.Configure();

app.Run();
