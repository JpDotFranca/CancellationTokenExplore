
// As a client

CancellationTokenSource source = new CancellationTokenSource(TimeSpan.FromSeconds(1));
CancellationToken cancellationToken = source.Token;

cancellationToken.Register(() => Console.WriteLine($"CancellationToken registration"));

List<Task> calls = new List<Task>();

for (int i = 0; i < 5; i++)
{
    calls.Add(Task.Factory.StartNew(async () =>
    {
        try
        {
            HttpClient client = new HttpClient();
            HttpResponseMessage response = await client.GetAsync("https://webhook.site/573279f2-bf8e-4aeb-8f98-eb835c53cd8e", source.Token);
            Console.WriteLine(response.StatusCode);
        }
        catch (TaskCanceledException e)
        {
            Console.WriteLine($"Token was cancelled");
            Console.WriteLine($"-----------------------");
            Console.WriteLine($"{e}");
        }
    }));
}

await Task.WhenAll(calls);

Console.ReadKey();


