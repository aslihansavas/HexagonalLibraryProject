using HexagonalLibraryProject.Application.DependencyResolvers;
using HexagonalLibraryProject.Persistence.DependencyResolvers;
using HexagonalLibraryProject.WebApi.Controllers;

var builder = WebApplication.CreateBuilder(args);

// Dependency Injection - Single Responsibility uygulandı
builder.Services.AddDbContextService(builder.Configuration);  // Persistence katmanından
builder.Services.AddRepositoryService();                       // Persistence katmanından
builder.Services.AddUseCaseService();                          // Application katmanından

// Controller assembly'sini tanıt
builder.Services.AddControllers().AddApplicationPart(typeof(AuthorController).Assembly);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.Run();
