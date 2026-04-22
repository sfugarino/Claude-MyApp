using FastEndpoints;
using FastEndpoints.Swagger;
using AutoMapper;
using MyApp.Application.Features.Products.Create;
using MyApp.Application.Features.Products.List;
using MyApp.Application.Features.Users.Create;
using MyApp.Application.Features.Users.List;
using MyApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyApp.Domain.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddEndpoints();

// Configure database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure()
    ));

// Register repositories and unit of work
builder.Services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Register mappers
builder.Services.AddAutoMapper(typeof(Program));
builder.Services.AddScoped(typeof(IMapper), typeof(AutoMapperMapper));

// Configure FastEndpoints with Swagger
builder.Services.AddFastEndpoints()
    .AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new()
        {
            Title = "MyApp API",
            Version = "v1",
            Description = "Web API using Clean Architecture, Vertical Slices, and FastEndpoints"
        });
    });

var app = builder.Build();

// Configure middleware
app.UseFastEndpoints();
app.UseSwaggerGen();
app.UseSwaggerUi();

app.Run();