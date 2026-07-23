using MongoDB.Driver;
using TaskManagementApi.Application.Interfaces;
using TaskManagementApi.Application.Services;
using TaskManagementApi.Infrastructure.Data;
using TaskManagementApi.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// 1. Controller desteğini ekle
builder.Services.AddControllers();

// 2. Swagger desteğini ekle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 3. appsettings.json'daki "MongoDbSettings" bölümünü MongoDbSettings class'ına bağla
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));

// 4. MongoDbContext'i DI container'a kaydet (Singleton: tüm uygulama boyunca tek bir bağlantı)
builder.Services.AddSingleton<MongoDbContext>();

// 5. Repository'yi interface üzerinden kaydet (Scoped: her HTTP isteğinde yeni instance)
builder.Services.AddScoped<ITaskRepository, TaskRepository>();

// 6. Service'i kaydet
builder.Services.AddScoped<TaskService>();

var app = builder.Build();

// Middleware pipeline (isteklerin sırayla geçtiği katmanlar)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();