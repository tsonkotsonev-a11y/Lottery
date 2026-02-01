using LotteryDomain;
using LotteryDomain.Interfaces;
using LotteryService;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false).Build();

AppSettings? settings = configuration.GetSection("AppSettings").Get<AppSettings>();
if (settings == null)
    throw new InvalidDataException("appsettings.json is missing or not valid");

// Setup DI Container
var serviceProvider = new ServiceCollection()
    .AddSingleton<IAppSettings>(settings)
    .AddTransient<LotteryAppRunner>()
    .AddSingleton<IRandomGenerator, RandomGenerator>()
    .AddTransient<ILottery, Lottery>()
    .AddSingleton<Func<ILottery>>(x => () => x.GetRequiredService<ILottery>())
    .BuildServiceProvider();

// Start the AppRunner service
var app = serviceProvider.GetRequiredService<LotteryAppRunner>();
app.Run();