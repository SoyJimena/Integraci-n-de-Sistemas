using Services;

var builder = WebApplication.CreateBuilder(args);

//AGREGAR REGLAS DE CORS
var MisReglasCors = "ReglasCors";

builder.Services.AddCors(option =>
    option.AddPolicy(name: MisReglasCors,
    builder =>
    {
        builder.AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod();
    }));


// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddScoped<ExcelService>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(MisReglasCors);

app.UseAuthorization();

app.MapControllers();

app.Run();
