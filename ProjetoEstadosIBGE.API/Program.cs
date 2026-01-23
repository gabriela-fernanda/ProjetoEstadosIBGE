using ProjetoEstadosIBGE.Application.Estados.Queries;
using ProjetoEstadosIBGE.Application.Estados.Service;
using ProjetoEstadosIBGE.Configuration.Redis;
using ProjetoEstadosIBGE.Domain.Interfaces;
using ProjetoEstadosIBGE.Infra.Contexts;
using ProjetoEstadosIBGE.Infra.Repositories;
using ProjetoEstadosIBGE.Infra.Services;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddSingleton<DapperContext>();

builder.Services.AddScoped<IUfWriteRepository, UfWriteRepository>();
builder.Services.AddScoped<IEstadosCacheService, EstadosCacheService>();


builder.Services.AddHttpClient<IIBGEService, IBGEService>(client =>
    client.BaseAddress = new Uri("https://servicodados.ibge.gov.br/api/v1/localidades/"));

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(ListarEstadosQueryHandler).Assembly));

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration =
        builder.Configuration.GetValue<string>("RedisCache:ConnectionString");
});


builder.Services.Configure<RedisCacheSettings>(
    builder.Configuration.GetSection("RedisCache"));

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
