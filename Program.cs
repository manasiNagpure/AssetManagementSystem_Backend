using AssetManagementSystem.Contexts;
using AssetManagementSystem.Interfaces;
using AssetManagementSystem.Mappers;
using AssetManagementSystem.Models;
using AssetManagementSystem.Repositories;
using AssetManagementSystem.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// DB Context
builder.Services.AddDbContext<AssetManagementContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddAutoMapper(typeof(MappingProfile));

// Repository registrations
builder.Services.AddScoped<IRepository<int, Asset>, AssetRepository>();
builder.Services.AddScoped<IRepository<int, AssetAllocation>, AssetAllocationRepository>();
builder.Services.AddScoped<IRepository<int, Employee>, EmployeeRepository>();
builder.Services.AddScoped<IRepository<int, ServiceRequest>, ServiceRequestRepository>();
builder.Services.AddScoped<IRepository<int, AuditRequest>, AuditRequestRepository>();
builder.Services.AddScoped<IRepository<int, AssetCategory>, CategoryRepository>();
builder.Services.AddScoped<IRepository<int, IssueType>, IssueTypeRepository>();
builder.Services.AddScoped<IRepository<string, User>, UserRepository>();

// Service registrations
builder.Services.AddScoped<IAssetService, AssetService>();
builder.Services.AddScoped<IAssetAllocationService, AssetAllocationService>();
builder.Services.AddScoped<IServiceRequestService, ServiceRequestService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuditRequestService, AuditRequestService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();

// JWT Authentication
var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]);
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});
builder.Services.AddAuthorization();

builder.Services.AddCors(options => options.AddPolicy("DefaultCORS", opts => {
    opts.AllowAnyMethod()
    .AllowAnyHeader()
    .AllowAnyOrigin();
}));

// Swagger JWT config
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "AssetManagementSystem", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header. Example: 'Bearer {token}'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("DefaultCORS");


app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
