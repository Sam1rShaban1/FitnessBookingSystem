using FitnessBookingSystem.Data;
using FitnessBookingSystem.DTOs;
using FitnessBookingSystem.Repositories;
using FitnessBookingSystem.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Configure DbContext with InMemory database
builder.Services.AddDbContext<FitnessBookingDbContext>(options =>
    options.UseInMemoryDatabase("FitnessBookingDb"));

// Configure AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// Register Repository
builder.Services.AddScoped<IFitnessClassesRepository, FitnessClassesRepository>();

// Register Service
builder.Services.AddScoped<IFitnessClassesService, FitnessClassesService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
