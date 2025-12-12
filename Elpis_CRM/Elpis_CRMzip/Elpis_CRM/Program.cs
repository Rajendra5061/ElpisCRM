using Elpis_CRM.Data;
using Elpis_CRM.Service;
using Elpis_CRM.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Graph;

/// <summary>
/// Application entry point for the Elpis CRM Backend API.
/// Configures dependency injection, database context, authentication via session cookies,
/// CORS policy for React frontend, and Swagger API documentation.
/// </summary>
var builder = WebApplication.CreateBuilder(args);

/// <summary>
/// Adds and configures CORS to allow requests from the specific React server.
/// </summary>
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactPolicy", policy =>
    {
        policy.WithOrigins("http://10.67.157.54:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

/// <summary>
/// Adds support for API controllers.
/// </summary>
builder.Services.AddControllers();

/// <summary>
/// Enables distributed memory cache for session storage.
/// </summary>
builder.Services.AddDistributedMemoryCache();

/// <summary>
/// Adds MVC with session state support for TempData.
/// </summary>
builder.Services.AddControllersWithViews()
       .AddSessionStateTempDataProvider();

/// <summary>
/// Configures session management including cookie rules for both development and production.
/// </summary>
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;

    if (builder.Environment.IsDevelopment())
    {
        // HTTP behavior in Development
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.None;
    }
    else
    {
        // HTTPS behavior in Production
        options.Cookie.SameSite = SameSiteMode.None;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    }
});

/// <summary>
/// Adds Swagger documentation with cookie-based authentication support.
/// </summary>
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("cookieAuth", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Cookie",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        In = Microsoft.OpenApi.Models.ParameterLocation.Cookie,
        Description = "Session cookie for authentication",
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "cookieAuth"
                }
            },
            new string[] {}
        }
    });
});

/// <summary>
/// Registers EF Core DbContext with SQL Server provider.
/// </summary>
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));




builder.Services.AddHttpContextAccessor();
/// <summary>
/// Registers application services for Dependency Injection.
/// </summary>
builder.Services.AddScoped<ForgotPasswordService>();
builder.Services.AddScoped<AccountService>();
builder.Services.AddScoped<ContactService>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<DealsService>();
builder.Services.AddScoped<TaskListService>();
builder.Services.AddScoped<TemplateService>();

var app = builder.Build();

/// <summary>
/// Exposes the API to the network using a specific HTTP port.
/// </summary>
//app.Urls.Add("http://0.0.0.0:7185");

/// <summary>
/// Enables Swagger only during development for API testing.
/// </summary>
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
        c.ConfigObject.AdditionalItems["withCredentials"] = true;
    });

}

/// <summary>
/// Middleware pipeline configuration.
/// Enables CORS, Routing, Session and Authorization features.
/// </summary>
app.UseCors("ReactPolicy");
// app.UseHttpsRedirection(); // disabled for LAN environment
app.UseRouting();
app.UseSession();
app.UseAuthorization();

/// <summary>
/// Maps controller endpoints.
/// </summary>
app.MapControllers();

/// <summary>
/// Starts the web application.
/// </summary>
app.Run();
