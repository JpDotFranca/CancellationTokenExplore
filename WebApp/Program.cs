using WebApp;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddHostedService<MyBackgroundService>();

WebApplication app = builder.Build();

const int PROCESSMENT_SECONDS = 10;

app.MapGet("/withToken", (CancellationToken cancellationToken) =>
{
    try
    {
        TimeSpan end = DateTime.Now.AddSeconds(PROCESSMENT_SECONDS).TimeOfDay;
        while (DateTime.Now.TimeOfDay < end)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Console.WriteLine("Processing...");
        }

        Console.WriteLine("Transaction was createded");

        return "Transaction was created!";
    }
    catch (Exception e)
    {
        Console.WriteLine("Transaction was not createded");

        return "Transaction was not created!";
    }
});

app.MapGet("/withoutToken", () =>
{
    TimeSpan end = DateTime.Now.AddSeconds(PROCESSMENT_SECONDS).TimeOfDay;
    while (DateTime.Now.TimeOfDay < end)
    {
        Task.Delay(TimeSpan.FromSeconds(1));
        Console.WriteLine("Processing...");
    }

    Console.WriteLine("Transaction was createded");

    return "Transaction was created!";
});

app.Run();
