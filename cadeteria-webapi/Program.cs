var builder = WebApplication.CreateBuilder(args);

// 1. Agregar servicios
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 2. Configurar el pipeline HTTP
// --- CAMBIO AQUÍ: Quitamos el IF para que Swagger aparezca SIEMPRE ---
app.UseSwagger();
app.UseSwaggerUI();
// --------------------------------------------------------------------

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();