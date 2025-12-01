using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProdutosApp.API.Contexts;
using ProdutosApp.API.Profiles;
using ProdutosApp.API.Repositories;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddRouting(map => map.LowercaseUrls = true);

builder.Services.AddEndpointsApiExplorer(); //Swagger
builder.Services.AddSwaggerGen(); //Swagger

//AUTOMAPPER
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<ProfileMap>();
});

//MEDIATR
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblies(
        AppDomain.CurrentDomain.GetAssemblies()
    );
});

// SQL SERVER (EF Core)
builder.Services.AddDbContext<SqlServerContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServerConnection")));

// MONGODB
builder.Services.AddSingleton<MongoDbContext>();

//REPOSITORIOS
builder.Services.AddTransient<ProdutoRepositorySqlServer>();
builder.Services.AddTransient<ProdutoRepositoryMongoDB>();

var app = builder.Build();

app.MapOpenApi();

app.UseSwagger(); //Swagger
app.UseSwaggerUI(); //Swagger

app.MapScalarApiReference(s => s.WithTheme(ScalarTheme.BluePlanet)); //Scalar

app.UseAuthorization();
app.MapControllers();
app.Run();
