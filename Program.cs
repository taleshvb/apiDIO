var builder = WebApplication.CreateBuilder(args);

// Adiciona serviços padrão (Controllers, Swagger, etc.)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () => "API Tempo DIO rodando com sucesso 🚀");
app.MapGet("/tempo", () => new
{
    Local = "São Paulo",
    Temperatura = "28°C",
    Condicao = "Ensolarado"
});

app.Run();
