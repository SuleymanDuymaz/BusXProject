using Autofac;
using Autofac.Extensions.DependencyInjection;
using BusXAPI.Main.DependencyResolvers;
using BusXAPI.Main.Extensions;
using BusXAPI.Main.Utilities.IoC;
using BusXAPI.Persistence;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options => options.AddDefaultPolicy
(policy => policy.WithOrigins("http://localhost:4200", "http://localhost:4200").AllowAnyHeader().AllowAnyMethod()));
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug() 
    .WriteTo.Console()   
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day) // Dosyaya yaz, günlük dosya
    .CreateLogger();

// 🔹 1. Autofac kullanacağımızı bildiriyoruz
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

// 🔹 2. Autofac modülümüzü (Persistence tarafı) yüklüyoruz
builder.Host.ConfigureContainer<ContainerBuilder>(containerBuilder =>
{
    containerBuilder.RegisterModule(new ServiceRegistration());
});


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 🔹 4. CoreModule (Infrastructure bağımlılıklarını) yüklüyoruz
builder.Services.AddDependencyResolvers(new ICoreModule[]
{
    new CoreModule()
});

// 🔹 5. ServiceTool’u initialize ediyoruz
ServiceTool.Create(builder.Services);
builder.Host.UseSerilog();
var app = builder.Build();
app.UseSerilogRequestLogging();
app.UseCors();
// 🔹 6. Middleware pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
