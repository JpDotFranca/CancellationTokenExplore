using Azure.Messaging.ServiceBus;

namespace WebApp;

public class MyBackgroundService : BackgroundService
{
    private readonly ServiceBusClient _serviceBusClient;
    private ServiceBusProcessor _serviceBusProcessor;

    public MyBackgroundService(IConfiguration config)
    {
        _serviceBusClient = new(config.GetValue<string>("ServiceBusConnection"));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _serviceBusProcessor = _serviceBusClient.CreateProcessor("sbt-queue-to-test");
        _serviceBusProcessor.ProcessMessageAsync += HandleMessageAsync;
        _serviceBusProcessor.ProcessErrorAsync += HandleErrorAsync;

        await _serviceBusProcessor.StartProcessingAsync(stoppingToken);

        await Task.Delay(TimeSpan.FromSeconds(10)).ContinueWith(async _ =>
        {
            Console.WriteLine($"Token cancelled");
            await _serviceBusProcessor.StopProcessingAsync(stoppingToken);
        });
    }

    private async Task HandleMessageAsync(ProcessMessageEventArgs args)
    {
        Console.WriteLine($"Messsage received from queue: {args.Message.Body.ToString()}");

        int lastSecond = 0;

        while (args.CancellationToken.IsCancellationRequested == false)
        {
            lastSecond = DateTime.Now.Second;
            if (DateTime.Now.Second != lastSecond)
                Console.WriteLine(lastSecond);
        }

        Console.WriteLine("Token was cancelled");
        Console.ReadKey();
    }

    private async Task HandleErrorAsync(ProcessErrorEventArgs argsCancellationToken)
    {
        Console.WriteLine("some error");
    }

}
