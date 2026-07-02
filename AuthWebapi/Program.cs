using AuthWebapi.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;


using System.Text;

var builder = WebApplication.CreateBuilder(args);


// =============================
// DATABASE
// =============================

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});


// =============================
// CONTROLLERS
// =============================

builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5177")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});


// =============================
// SWAGGER
// =============================

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

// =============================
// AUTHENTICATION
// =============================

builder.Services
.AddAuthentication(options =>
{
    // JWT will be used by default

    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;
})


// JWT

.AddJwtBearer(options =>
{
    options.TokenValidationParameters =
        new TokenValidationParameters
        {
            ValidateIssuer = true,

            ValidateAudience = true,

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,

            ValidIssuer =
                builder.Configuration["Jwt:Issuer"],

            ValidAudience =
                builder.Configuration["Jwt:Audience"],

            IssuerSigningKey =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(
                        builder.Configuration["Jwt:Key"]!))
        };
})


// COOKIE

.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme,
options =>
{
    options.Cookie.Name = "AuthenticationCookie";

    options.Cookie.HttpOnly = true;

    options.Cookie.SecurePolicy =
        CookieSecurePolicy.SameAsRequest;

    options.Cookie.SameSite = SameSiteMode.Lax;

    options.LoginPath = "/api/auth/login";

    options.AccessDeniedPath =
        "/api/auth/accessdenied";

    options.ExpireTimeSpan =
        TimeSpan.FromHours(1);

    options.SlidingExpiration = true;
});


// =============================
// AUTHORIZATION
// =============================

builder.Services.AddAuthorization();


// =============================
// BUILD APP
// =============================

var app = builder.Build();


// =============================
// MIDDLEWARE
// =============================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("ReactPolicy");


app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();