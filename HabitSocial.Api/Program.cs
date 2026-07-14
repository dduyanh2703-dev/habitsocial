using HabitSocial.BLL.Services;
using Microsoft.OpenApi.Models;
using HabitSocial.DAL;
using HabitSocial.DAL.Entities;
using HabitSocial.DAL.Interfaces;
using HabitSocial.DAL.Repositories;
using HabitSocial.DAL.UnitOfWork;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Lấy chuỗi Connection String từ file appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// 2. Đăng ký HabitSocialDbContext từ tầng DAL vào container DI của tầng API
builder.Services.AddDbContext<HabitSocialDbContext>(options =>
    options.UseSqlServer(connectionString));

// Đăng ký Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Đăng ký Generic Repository cho thực thể User
builder.Services.AddScoped<IGenericRepository<User>, GenericRepository<User>>();

// Đăng ký UserService
builder.Services.AddScoped<IUserService, UserService>();

// Đăng ký thêm Repository cho Habit và CheckIn
builder.Services.AddScoped<IGenericRepository<Habit>, GenericRepository<Habit>>();
builder.Services.AddScoped<IGenericRepository<CheckIn>, GenericRepository<CheckIn>>();
builder.Services.AddScoped<IGenericRepository<Follow>, GenericRepository<Follow>>();

// Đăng ký HabitService
builder.Services.AddScoped<IHabitService, HabitService>();

// Đăng ký SocialService
builder.Services.AddScoped<ISocialService, SocialService>();

// Đăng ký JwtHelper
builder.Services.AddScoped<HabitSocial.BLL.Helpers.JwtHelper>();

// Cấu hình JWT Authentication
var jwtSettings = builder.Configuration.GetSection("Jwt");
var secretKey = jwtSettings["Key"] ?? "DefaultSecretKeyForJwtAuthenticationWhichShouldBeLongEnough";
var key = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(secretKey));

builder.Services.AddAuthentication(Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = key
        };
    });

// Thêm các dịch vụ Controller mặc định
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Hãy dán thẳng Token của bạn vào đây (KHÔNG cần gõ chữ 'Bearer ' ở trước)",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors("AllowAll");

// Cấu hình HTTP request pipeline cho môi trường Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();