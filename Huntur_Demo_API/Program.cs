//using Huntur_Demo_API.Services;
using Huntur_Demo_API.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc( "v1", new OpenApiInfo { });
});

builder.Services.AddHttpClient<OxylabsService>();
//builder.Services.AddScoped<OxylabsService>();

var app = builder.Build();

if (builder.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options => {});
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
