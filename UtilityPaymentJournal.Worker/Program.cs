using UtilityPaymentJournal.Common.Extensions;
using UtilityPaymentJournal.Worker;
using UtilityPaymentJournal.Worker.Extensions;

//var builder = Host.CreateApplicationBuilder(args);
//builder.Services.AddHostedService<Worker>();

//var host = builder.Build();
//host.Run();

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

builder.Services
    .AddHttpContextAccessor()
    .AddCurrentUserContext()
    .AddDatabase(builder.Configuration)
    .AddWorkerMessageBroker(builder.Configuration);

IHost host = builder.Build();
await host.RunAsync();




