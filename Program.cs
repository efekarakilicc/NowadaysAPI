using Microsoft.EntityFrameworkCore;
using Nowadays.API.Data;
using Nowadays.API.Entities;
using Nowadays.API.Services;
using Nowadays.API.KpsPublic;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<NowadaysDbContext>(options =>
    options.UseInMemoryDatabase("NowadaysDb"));

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
    });
builder.Services.AddScoped<ITCKimlikService, TCKimlikService>();
builder.Services.AddSingleton<KPSPublicSoapClient>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo 
    { 
        Title = "Nowadays API", 
        Version = "v1",
        Description = "Project Management API"
    });
    
    // XML documentation'ı etkinleştir
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
