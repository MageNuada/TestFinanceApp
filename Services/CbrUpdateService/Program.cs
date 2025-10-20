using CbrUpdateService;
using CbrUpdateService.Services;
using Repository;
using System.Text;

var builder = Host.CreateApplicationBuilder(args);

Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

builder.Services.AddSingleton<CbrCurrencyService>();
builder.Services.AddHostedService<Worker>();

builder.Services.AddDb();

var host = builder.Build();
host.Run();
