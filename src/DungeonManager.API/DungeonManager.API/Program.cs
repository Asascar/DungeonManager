using DungeonManager.Core.Interfaces;
using DungeonManager.Core.Services;
using DungeonManager.Infrastructure.Data;
using DungeonManager.Infrastructure.Repositories;
using DungeonManager.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database
builder.Services.AddDbContext<DungeonManagerContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories
builder.Services.AddScoped<IPersonagemRepository, PersonagemRepository>();
builder.Services.AddScoped<ICombateRepository, CombateRepository>();
builder.Services.AddScoped<IEfeitoRepository, EfeitoRepository>();

// Services
builder.Services.AddScoped<IPersonagemService, PersonagemService>();
builder.Services.AddScoped<ICombateService, CombateService>();
builder.Services.AddScoped<IEfeitoService, EfeitoService>();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAngularApp");

app.UseAuthorization();

app.MapControllers();

// Ensure database is created
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<DungeonManagerContext>();
    context.Database.EnsureCreated();
}

app.Run();