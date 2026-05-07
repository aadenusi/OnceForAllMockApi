using OnceForAllMockApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddXmlSerializerFormatters();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<ContractorMockDataService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () => Results.Ok(new
{
    message = "Once For All Mock API",
    endpoints = new[]
    {
        "GET /api/contractors/{id} - Get contractor details"
    },
    example = "/api/contractors/01H3KVBK79F0B8FYD2YV85BHVF"
}));

app.MapControllers();

app.Run();

public partial class Program;
