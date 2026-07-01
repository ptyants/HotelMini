using HotelMini.Helpers;
using HotelMini.MCP;
using HotelMini.Middlewares;
//using HotelMini.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ========================================
// ADD SERVICES
// ========================================

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();
//builder.Services.AddSingleton<S3Service>();

builder.Services
    .AddMcpServer()
    .WithHttpTransport(options =>
    {
        options.Stateless = true;
    })
    .WithTools<RoomTools>()
    .WithTools<BookingTools>()
    //.WithTools<PaymentTools>()
    .WithTools<AuthTools>();


static byte[] GetJwtKey(string secret)
{
    var keyBytes =
        Encoding.UTF8.GetBytes(secret);

    if (keyBytes.Length < 32)
    {
        using (var sha = SHA256.Create())
        {
            keyBytes =
                sha.ComputeHash(
                    Encoding.UTF8.GetBytes(secret)
                );
        }
    }

    return keyBytes;
}

// ========================================
// CORS
// ========================================

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy
                .AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

// ========================================
// CONNECTION STRING
// ========================================

DbHelper.SetConnectionString(
    builder.Configuration
        .GetConnectionString("MyConnectString")
);

// ========================================
// JWT SECRET
// ========================================

var jwtSecret =
    builder.Configuration["Jwt:Secret"];

JwtHelper.SetSecret(jwtSecret);

// ========================================
// JWT AUTHENTICATION
// ========================================

builder.Services
    .AddAuthentication(
        JwtBearerDefaults.AuthenticationScheme
    )
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        GetJwtKey(jwtSecret)
                    )
            };
    });

builder.Services.AddAuthorization();

// ========================================
// BUILD APP
// ========================================

var app = builder.Build();

// ========================================
// HTTP PIPELINE
// ========================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();
}

app.Use(async (context, next) =>
{
    context.Response.Headers.Append(
        "Content-Security-Policy",
        "default-src * 'unsafe-inline' 'unsafe-eval' data: blob:;"
    );

    await next();
});

app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();
app.MapMcp("/mcp");

app.Run();