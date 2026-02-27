using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using SecureApi.Authorization;
using SecureApi.Endpoints;
using SecureApi.Services;

var builder = WebApplication.CreateBuilder(args);

// ----- JWT Authentication -----
var jwtKey = builder.Configuration["Jwt:Key"] ?? "SuperSecretKeyForDemoOnly-MustBeLongEnough-32Chars!";
var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "SecureApi",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "SecureApi",
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
            ClockSkew = TimeSpan.FromMinutes(1)
        };
        options.Events = new Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerEvents
        {
            OnMessageReceived = ctx =>
            {
                // Fix: if user pasted "Bearer eyJ..." in Swagger, we may get "Bearer Bearer eyJ..." - strip duplicate
                var authHeader = ctx.Request.Headers.Authorization.ToString();
                if (authHeader.StartsWith("Bearer Bearer ", StringComparison.OrdinalIgnoreCase))
                {
                    ctx.Token = authHeader["Bearer Bearer ".Length..].Trim();
                }
                return Task.CompletedTask;
            },
            OnAuthenticationFailed = ctx =>
            {
                var logger = ctx.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
                logger.LogWarning("JWT auth failed: {Message}", ctx.Exception.Message);
                return Task.CompletedTask;
            },
            OnChallenge = ctx =>
            {
                var logger = ctx.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
                var authHeader = ctx.Request.Headers.Authorization.ToString();
                logger.LogWarning("JWT 401 - AuthHeader: {Header}", string.IsNullOrEmpty(authHeader) ? "(none)" : authHeader[..Math.Min(80, authHeader.Length)]);
                return Task.CompletedTask;
            }
        };
    });

// ----- Policy-based Authorization -----
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("CanManageReports", policy =>
        policy.Requirements.Add(new ReportOwnerRequirement()));
});

builder.Services.AddSingleton<IAuthorizationHandler, ReportOwnerHandler>();

// ----- Services -----
builder.Services.AddSingleton<IJwtService, JwtService>();
builder.Services.AddSingleton<IAuthService, AuthService>();
builder.Services.AddSingleton<IReportService, ReportService>();
builder.Services.AddHttpContextAccessor();

// ----- Swagger -----
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Secure API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",  // lowercase - "Bearer" can cause duplicate prefix in some Swagger UI versions
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Name = "Authorization",
        Description = "JWT Bearer token. Enter your token (Swagger will add 'Bearer ' prefix automatically)."
    });
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();

app.MapAuthEndpoints();
app.MapSecureEndpoints();
app.MapVulnerableEndpoints();

app.MapGet("/", () => new
{
    message = "Session 6: Authentication, Authorization & API Security",
    endpoints = new
    {
        auth = "POST /api/auth/login - Get JWT token (alice/alice123 or bob/bob123)",
        secure = "GET /api/reports - Requires Bearer token",
        vulnerable = "GET /api/vulnerable/search?q=... - Intentionally vulnerable (fix in exercise)",
        swagger = "/swagger"
    }
});

app.Run();
