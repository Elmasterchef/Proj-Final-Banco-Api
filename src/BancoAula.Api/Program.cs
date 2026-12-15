var builder = WebApplication.CreateBuilder(args);

// ---------- Serviços (injeção de dependência) ----------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ---------- Pipeline (ordem de execução de cada requisição) ----------
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
