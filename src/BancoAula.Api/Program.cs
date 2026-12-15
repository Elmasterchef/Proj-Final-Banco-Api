using System.Globalization;
using BancoAula.Api.Dados;
using BancoAula.Api.Intermediarios;
using BancoAula.Api.Repositorios;
using BancoAula.Api.Repositorios.Interfaces;
using BancoAula.Api.Servicos;
using BancoAula.Api.Servicos.Interfaces;
using Microsoft.EntityFrameworkCore;

// valores e datas nas mensagens sempre no formato brasileiro, em qualquer máquina
var culturaBrasil = new CultureInfo("pt-BR");
CultureInfo.DefaultThreadCurrentCulture = culturaBrasil;
CultureInfo.DefaultThreadCurrentUICulture = culturaBrasil;

var builder = WebApplication.CreateBuilder(args);

// ---------- Serviços (injeção de dependência) ----------
// Scoped (padrão): um contexto por requisição, compartilhado pelos repositórios dela
builder.Services.AddDbContext<BancoContexto>(opcoes =>
    opcoes.UseSqlServer(builder.Configuration.GetConnectionString("Padrao")));

// repositórios
builder.Services.AddScoped<IAgenciaRepositorio, AgenciaRepositorio>();
builder.Services.AddScoped<IClienteRepositorio, ClienteRepositorio>();

// serviços
builder.Services.AddScoped<IAgenciaServico, AgenciaServico>();
builder.Services.AddScoped<IClienteServico, ClienteServico>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ---------- Pipeline (ordem de execução de cada requisição) ----------
// primeiro da fila: captura as exceções de tudo que vem depois
app.UseMiddleware<TratamentoErros>();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
