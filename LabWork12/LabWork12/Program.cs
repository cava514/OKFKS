using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddAuthorization();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var key = Encoding.ASCII.GetBytes("super_secret_jwt_key_1234567890_");
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "Издатель токена",
            ValidateAudience = true,
            ValidAudience = "Получатель токена",
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
        };
    });

var username = "User";
var userRole = "Role";

var tokenHandler = new JsonWebTokenHandler();
var key = Encoding.ASCII.GetBytes("super_secret_jwt_key_1234567890_");
var tokenDescriptor = new SecurityTokenDescriptor
{
    Subject = new ClaimsIdentity(
    [
        new Claim(ClaimTypes.NameIdentifier, username),
        new Claim(ClaimTypes.Role, userRole),
    ]),
    Expires = DateTime.UtcNow.AddDays(1),
    Issuer = "Издатель токена",
    Audience = "Получатель токена",
    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
};
var token = tokenHandler.CreateToken(tokenDescriptor);


builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/token", (string username, string role, HttpContext context) =>
{
    var config = context.RequestServices.GetRequiredService<IConfiguration>();

    return Results.Ok(CreateAccessToken(config, username, role));
});

app.MapGet("/entry", [Authorize(Roles = "ИмяРоли")] (string username, string role, HttpContext context) =>
{
    var config = context.RequestServices.GetRequiredService<IConfiguration>();

    return Results.Ok(CreateAccessToken(config, username, role));
});

app.MapControllers();

app.Run();

static string CreateAccessToken(
    IConfiguration configuration,
    string username,
    string role
    )
{
    var claims = new[]
    {
        new Claim(ClaimTypes.Name, username),
        new Claim(ClaimTypes.Role, role)
    };

    var key = new SymmetricSecurityKey(
        Encoding.ASCII.GetBytes("super_secret_jwt_key_1234567890_"));

    var creditionals = new SigningCredentials(
        key, SecurityAlgorithms.HmacSha256);

    var token = new JwtSecurityToken(
        issuer: "Издатель токена",
        audience: "Получатель токена",
        claims: claims,
        expires: DateTime.UtcNow.AddMinutes(15),
        signingCredentials: creditionals);

    return new JwtSecurityTokenHandler().WriteToken(token);
}