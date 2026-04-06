using PharmacyApi.Data.Seed;
using PharmacyApi.Extensions;
using PharmacyApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Configuration (extracted to extension methods)
builder.Services.AddSwaggerWithJwt();
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddDataStores(builder.Configuration, builder.Environment);
builder.Services.AddApplicationServices();
builder.Services.AddAppCors();

var app = builder.Build();

// Auto-migrate and seed database when using SQL mode
DatabaseSeeder.SeedDatabase(app.Services, app.Configuration);

// Middleware pipeline
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "ABC Pharmacy API v1");
});

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

app.MapFallbackToFile("index.html");

app.Run();
