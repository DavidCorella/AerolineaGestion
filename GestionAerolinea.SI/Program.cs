using Microsoft.EntityFrameworkCore;
using GestionAerolinea.DA;
using GestionAerolinea.BL;

var builder = WebApplication.CreateBuilder(args);



builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<GestionAerolineaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddScoped<AvionService>();


builder.Services.AddCors(options => {
    options.AddPolicy("PermitirTodo", b => b.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());
});


var app = builder.Build();


app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "API Gestion Aerolinea v1");
    c.RoutePrefix = string.Empty; 
});

app.UseHttpsRedirection();


app.UseCors("PermitirTodo");

app.UseAuthorization();
app.MapControllers();

app.Run();