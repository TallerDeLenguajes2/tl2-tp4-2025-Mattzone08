var builder = WebApplication.CreateBuilder(args);

// Agrego soporte para controladores
builder.Services.AddControllers();

// Agrego Swagger para probar la API desde el navegador
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configuración del pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Habilitar controladores
app.MapControllers();

app.Run();