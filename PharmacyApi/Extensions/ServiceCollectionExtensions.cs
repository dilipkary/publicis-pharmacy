using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using PharmacyApi.Data;
using PharmacyApi.Data.Stores;
using PharmacyApi.Models;
using PharmacyApi.Services;

namespace PharmacyApi.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSwaggerWithJwt(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "ABC Pharmacy API",
                Version = "v1",
                Description = "API for ABC Pharmacy medicine inventory and sales management"
            });
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Enter your JWT token"
            });
            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = []
            });
        });

        return services;
    }

    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration config)
    {
        var jwtSettings = config.GetSection("Jwt");

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSettings["Issuer"],
                ValidAudience = jwtSettings["Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtSettings["Key"]!))
            };
        });

        services.AddAuthorization();
        return services;
    }

    public static IServiceCollection AddDataStores(this IServiceCollection services, IConfiguration config, IWebHostEnvironment env)
    {
        var dataStoreType = config.GetValue<string>("DataStore:Type") ?? "Json";

        if (dataStoreType.Equals("Sql", StringComparison.OrdinalIgnoreCase))
        {
            services.AddDbContext<PharmacyDbContext>(options =>
                options.UseSqlServer(config.GetConnectionString("DefaultConnection")));

            services.AddScoped<IDataStore<Medicine>, SqlDataStore<Medicine>>();
            services.AddScoped<IDataStore<Sale>, SqlDataStore<Sale>>();
            services.AddScoped<IDataStore<User>, SqlDataStore<User>>();
        }
        else
        {
            var dataDir = Path.Combine(env.ContentRootPath, "Data");
            services.AddSingleton<IDataStore<Medicine>>(
                new JsonDataStore<Medicine>(Path.Combine(dataDir, "medicines.json")));
            services.AddSingleton<IDataStore<Sale>>(
                new JsonDataStore<Sale>(Path.Combine(dataDir, "sales.json")));
            services.AddSingleton<IDataStore<User>>(
                new JsonDataStore<User>(Path.Combine(dataDir, "users.json")));
        }

        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IMedicineService, MedicineService>();
        services.AddScoped<ISaleService, SaleService>();
        services.AddScoped<IAuthService, AuthService>();
        return services;
    }

    public static IServiceCollection AddAppCors(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy.AllowAnyOrigin()
                      .AllowAnyHeader()
                      .AllowAnyMethod();
            });
        });

        return services;
    }
}
