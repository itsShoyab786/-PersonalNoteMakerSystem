using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Note.API.Middleware;
using Note.API.Services;
using Notes.Core.Configuration;
using Notes.Core.FluentValidation;
using Notes.Core.Interfaces.Services;
using Notes.Core.Mapping;
using Notes.Infrastructure.DependencyInjections;
using System.Text;
var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddValidatorsFromAssembly(typeof(UserRegisterValidator).Assembly);
builder.Services.AddValidatorsFromAssembly(typeof(CreateNoteValidator).Assembly);
builder.Services.AddAutoMapper(cfg => cfg.AddMaps(typeof(ProjectMapping).Assembly));

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<INoteService, NoteService>();
builder.Services.AddScoped<IAuthService, AuthService>();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition(
      "Bearer",
    new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT token"
    });

    options.AddSecurityRequirement(
    new OpenApiSecurityRequirement
    {
        {
          new OpenApiSecurityScheme
          {
              Reference =
              new OpenApiReference
              {
                   Type = ReferenceType.SecurityScheme,
                   Id="Bearer"
              }
          },
          new string[]{}
        }
    });
});

builder.Services.AddAuthentication(
options =>
{
    options.DefaultAuthenticateScheme =
    JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme =
    JwtBearerDefaults.AuthenticationScheme;

})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters =
    new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };

});
var app = builder.Build();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseMiddleware<GlobalException>();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
