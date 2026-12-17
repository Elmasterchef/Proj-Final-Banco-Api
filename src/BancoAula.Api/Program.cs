using System.Globalization;
using System.Text.Json.Serialization;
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
builder.Services.AddScoped<IContaRepositorio, ContaRepositorio>();
builder.Services.AddScoped<ITransacaoRepositorio, TransacaoRepositorio>();
builder.Services.AddScoped<IEmprestimoRepositorio, EmprestimoRepositorio>();
builder.Services.AddScoped<ICartaoRepositorio, CartaoRepositorio>();

// serviços
builder.Services.AddScoped<IAgenciaServico, AgenciaServico>();
builder.Services.AddScoped<IClienteServico, ClienteServico>();
builder.Services.AddScoped<IContaServico, ContaServico>();
builder.Services.AddScoped<IMovimentacaoServico, MovimentacaoServico>();
builder.Services.AddScoped<IEmprestimoServico, EmprestimoServico>();
builder.Services.AddScoped<ICartaoServico, CartaoServico>();

// enums trafegam como texto no JSON ("Corrente" em vez de 0)
builder.Services.AddControllers()
    .AddJsonOptions(opcoes => opcoes.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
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
