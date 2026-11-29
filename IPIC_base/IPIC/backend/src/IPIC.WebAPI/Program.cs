using IPIC.Application;
using IPIC.Infrastructure;
using IPIC.Infrastructure.Persistence;
using IPIC.Infrastructure.Security;
using IPIC.WebAPI.Middleware;
using IPIC.WebAPI.Setup;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options => options.AddPolicy("AllowAll",
    policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
    // Datos que no se pueden leer (p. ej. una fecha mal escrita): mismo formato de error.
    options.InvalidModelStateResponseFactory = _ =>
        new BadRequestObjectResult(new { message = "La solicitud tiene datos con un formato no válido." }));

builder.Services.AddApiSwagger();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApiAuthentication(JwtKeyProvider.GetKeyBytes(builder.Configuration));

var app = builder.Build();

// Crea la base si no existe y, en desarrollo, carga los datos de ejemplo.
await DatabaseInitializer.InitializeAsync(app.Services, seedDemoData: app.Environment.IsDevelopment());

app.UseApiSwagger();

// En desarrollo la redirección a HTTPS hace fallar Swagger.
if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();

app.UseCors("AllowAll");
app.UseMiddleware<ApiErrorsMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
