using Lernzeit.Api.Authentication;
using Lernzeit.Api.Repositories;
using Lernzeit.Api.HealthChecks;
using Lernzeit.Api.Logging;
using MySqlConnector;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks().AddCheck<DatabaseHealthCheck>("database");
builder.Services.AddSingleton(
    new MySqlDataSource(
        builder.Configuration.GetConnectionString("Default")!
        )
    );

//Needed to combine cotroller with repository
builder.Services.AddScoped<ClassRepository>();
builder.Services.AddSchoolAuthentication(builder.Configuration);
builder.Services.AddLernzeitLogging(builder.Configuration);
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseLernzeitLogging();
app.UseExceptionHandler();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health").AllowAnonymous();

app.Run();