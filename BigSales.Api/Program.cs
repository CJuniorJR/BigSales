using BigSales.Application.DependecyInjection;
using BigSales.Infra.DependencyInjection;


var builder = WebApplication.CreateBuilder(args);

// 1. Controllers
builder.Services.AddControllers();

// 2. Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 3. DI da camada de aplicação e infra
builder.Services.AddApplication();      // extensão na Application
builder.Services.AddInfrastructure(builder.Configuration); // extensão na Infra

var app = builder.Build();

// 4. Pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    //app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
