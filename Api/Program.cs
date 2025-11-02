using Api.Startups;
using Serilog;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder
    .ConfigLogger()
    .ConfigApiDocumentation()
    .ConfigCors()
    .ConfigExceptionHandler();

builder.Services.AddControllers();

WebApplication app = builder.Build();



app.UseCors();
app.UseExceptionHandler("/error");
app.UseSerilogRequestLogging();
app.UseApiDocumentation();
app.MapControllers();


await app.RunAsync();
