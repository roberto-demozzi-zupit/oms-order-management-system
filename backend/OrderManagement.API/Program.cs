using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OrderManagement.API.Data;
using OrderManagement.API.Middleware;
using OrderManagement.API.Repositories;
using OrderManagement.API.Repositories.Interfaces;
using OrderManagement.API.Services;
using Serilog;
using System.Security.Claims;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();
builder.Host.UseSerilog();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        policy.WithOrigins(builder.Configuration["Cors:AllowedOrigins"] ?? "http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddAutoMapper(typeof(Program));

builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<ICommentRepository, CommentRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ICommentService, CommentService>();
builder.Services.AddHttpClient<IKeycloakUserService, KeycloakUserService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = builder.Configuration["Keycloak:Authority"];
        options.RequireHttpsMetadata = builder.Environment.IsProduction();
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            // Accept tokens even if audience is Keycloak's default 'account'.
            // Consider adding an audience mapper in Keycloak to include the API client ID
            // and then re-enable audience validation.
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Keycloak:Authority"],
            // We'll project realm roles into ClaimsIdentity with type ClaimTypes.Role
            RoleClaimType = ClaimTypes.Role,
            NameClaimType = "preferred_username"
        };
        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                Log.Error("Authentication failed: {Error}", context.Exception.Message);
                return Task.CompletedTask;
            },
            OnTokenValidated = context =>
            {
                try
                {
                    var identity = context.Principal?.Identity as ClaimsIdentity;
                    if (identity != null)
                    {
                        var realmAccessRaw = identity.Claims.FirstOrDefault(c => c.Type == "realm_access")?.Value;
                        if (!string.IsNullOrWhiteSpace(realmAccessRaw))
                        {
                            using var doc = JsonDocument.Parse(realmAccessRaw);
                            if (doc.RootElement.TryGetProperty("roles", out var rolesElement) && rolesElement.ValueKind == JsonValueKind.Array)
                            {
                                var extractedRoles = new List<string>();
                                foreach (var r in rolesElement.EnumerateArray())
                                {
                                    var roleName = r.GetString();
                                    if (!string.IsNullOrWhiteSpace(roleName) && !identity.Claims.Any(c => c.Type == ClaimTypes.Role && c.Value == roleName))
                                    {
                                        identity.AddClaim(new Claim(ClaimTypes.Role, roleName));
                                    }
                                    if (!string.IsNullOrWhiteSpace(roleName)) extractedRoles.Add(roleName!);
                                }
                                Log.Information("Mapped realm roles: {Roles}", string.Join(",", extractedRoles));
                            }
                            else
                            {
                                Log.Warning("realm_access claim present but roles array missing or invalid: {Raw}", realmAccessRaw);
                            }
                        }
                        else
                        {
                            Log.Warning("No realm_access claim found; user will have no role claims");
                        }
                    }
                    Log.Information("Token validated for {User}", context.Principal?.Identity?.Name);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Failed to map realm roles to role claims");
                }
                return Task.CompletedTask;
            }
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseGlobalExceptionHandler();
app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAngularApp");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

try
{
    Log.Information("Starting Order Management API");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
