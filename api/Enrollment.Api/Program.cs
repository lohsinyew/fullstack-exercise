using System.Text.Json.Serialization;
using Enrollment.Api.Data;
using Enrollment.Api.Services;
using Microsoft.EntityFrameworkCore;

const string SpaCorsPolicy = "SinglePageApp";

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddDbContext<EnrollmentDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("EnrollmentDb")));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
builder.Services.AddScoped<IReferenceDataService, ReferenceDataService>();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddPolicy(SpaCorsPolicy, policy => policy
    .WithOrigins(allowedOrigins)
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();

if (app.Configuration.GetValue<bool>("Database:MigrateAndSeedOnStartup"))
{
    await MigrateAndSeedDatabaseAsync(app);
}

app.UseHttpsRedirection();
app.UseCors(SpaCorsPolicy);
app.MapControllers();

app.Run();

static async Task MigrateAndSeedDatabaseAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<EnrollmentDbContext>();

    await dbContext.Database.MigrateAsync();
    await EnrollmentSeeder.SeedAsync(dbContext);
}

// Lets the tests reference Program.
public partial class Program;
