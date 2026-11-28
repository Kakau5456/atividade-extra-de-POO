using LocadoraApi.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Registra as Controllers e o Swagger.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Mantém uma única instância do repositório durante a execução da API.
builder.Services.AddSingleton<IVeiculoRepository, VeiculoRepository>();

// Política CORS: permite qualquer origem, método e cabeçalho.
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTudo", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

// O Swagger fica disponível somente no ambiente de desenvolvimento.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("PermitirTudo");

app.MapControllers();

app.Run();
