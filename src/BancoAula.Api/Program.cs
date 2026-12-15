using System.Globalization;
using BancoAula.Api.Intermediarios;

// valores e datas nas mensagens sempre no formato brasileiro, em qualquer máquina
var culturaBrasil = new CultureInfo("pt-BR");
CultureInfo.DefaultThreadCurrentCulture = culturaBrasil;
CultureInfo.DefaultThreadCurrentUICulture = culturaBrasil;

var builder = WebApplication.CreateBuilder(args);

// ---------- Serviços (injeção de dependência) ----------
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
