using LaboProject.EF;
using LaboProject.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Récupérer la chaîne de connexion
var scon = builder.Configuration.GetConnectionString("myconn");

// Ajouter le service DbContext
builder.Services.AddDbContext<ApplicationContext>(opt =>
    opt.UseSqlServer(scon));

// Unit of Work
builder.Services.AddTransient<IUnitOfWork, UnitOfWork>();

// Base Repository pour l'entité Equipe
builder.Services.AddTransient<IBaseRepository<Equipe, int>, BaseRepository<Equipe, int>>();

// Ajouter les repositories pour DI
builder.Services.AddScoped<IEquipeRepository, EquipeRepository>();

// Ajouter les services au conteneur
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configurer le pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
