var builder = WebApplication.CreateBuilder(args);

// 1. Agregamos Controllers
builder.Services.AddControllers();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();

// 2. Mapeamos Controllers
app.MapControllers();

app.Run();