using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SwiftOrder_BLL.Interfaces;
using SwiftOrder_BLL.Services;

var builder = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults()
    .ConfigureServices(services =>
    {
        services.AddSingleton<IOrderService, OrderService>();
        services.AddLogging(logging =>
        {
            logging.AddConsole();
        });
        services.AddApplicationInsightsTelemetryWorkerService();
        services.ConfigureFunctionsApplicationInsights();
        var connectionString = context.Configuration.GetConnectionString("DefaultConnection") 
                               ?? context.Configuration["SqlConnectionString"];
        
        services.AddDbContext<SwiftOrderDbContext>(options =>
            options.UseSqlServer(connectionString));
    });
    


var app = builder.Build();
app.Run();
