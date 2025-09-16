using macroAPI.Models;
using macroAPI.Services;
using macroAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var dbName = new ConfigurationBuilder().AddJsonFile("appsettings.Development.json").Build().GetSection("MacroDB")["dbName"];
var user = new ConfigurationBuilder().AddJsonFile("appsettings.Development.json").Build().GetSection("MacroDB")["user"];
var password = new ConfigurationBuilder().AddJsonFile("appsettings.Development.json").Build().GetSection("MacroDB")["password"];
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

var builder = WebApplication.CreateBuilder(args);

//-- Injecting interfaces
builder.Services.AddTransient<IUserDS, UserDS>();

//-- Setting up swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//-- Setting up CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
        policy =>
        {
            policy.SetIsOriginAllowed(origin => true)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
        });
});

builder.Services.AddControllers();

//--Setting up DB
var connectionString = "server=localhost;database=" + dbName + ";user=" + user + ";password=" + password;
builder.Services.AddDbContext<GeneralContext>(
    DbContextOptions => DbContextOptions
        .UseMySQL(connectionString)
        .EnableSensitiveDataLogging()
        .EnableDetailedErrors()
);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors(MyAllowSpecificOrigins);
app.MapControllers();

app.Run();
