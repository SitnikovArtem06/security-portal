using SecurityPortal.Api.Auth;
using SecurityPortal.Api.Handlers;
using SecurityPortal.Api.Middleware;
using SecurityPortal.Application;
using SecurityPortal.Application.Ports;
using SecurityPortal.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<PortalDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Portal")));
builder.Services.AddScoped<IPortalRepository, PortalRepository>();
builder.Services.AddScoped<PortalService>();
builder.Services.AddScoped<IAssessmentRepository, AssessmentRepository>();
builder.Services.AddScoped<AssessmentService>();
builder.Services.AddScoped<IServiceRepository, ServiceRepository>();
builder.Services.AddScoped<ServiceOrderService>();
builder.Services.AddSingleton<IAttachmentStorage>(new DiskAttachmentStorage(
    builder.Configuration["Attachments:Path"] ?? Path.Combine(builder.Environment.ContentRootPath, "attachments")));
builder.Services.AddSingleton(CatalogLoader.Load(builder.Configuration["Catalogs:Path"]
    ?? Path.Combine(builder.Environment.ContentRootPath, "Catalogs")));
builder.Services.AddOpenApi();
builder.Services.AddPortalAuthentication(builder.Configuration, builder.Environment);

var app = builder.Build();
app.UsePortalRequestHandling();
app.UseAuthentication();
app.UseAuthorization();
app.MapOpenApi();
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "SecurityPortal API"));
    app.MapDevelopmentLogin();
}

app.MapSystemEndpoints();
var api = app.MapGroup("/api").RequireAuthorization();
api.MapProfileEndpoints();
api.MapOrganizationEndpoints();
api.MapObjectEndpoints();
api.MapAssessmentEndpoints();
api.MapServiceEndpoints();

using (var scope = app.Services.CreateScope())
    await SeedData.InitializeAsync(scope.ServiceProvider.GetRequiredService<PortalDbContext>(), CancellationToken.None);

app.Run();

public partial class Program;
