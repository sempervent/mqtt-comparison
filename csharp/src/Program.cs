namespace MQTTComparison;

public static class Program
{
    public static async Task Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.Error.WriteLine("Usage: MQTTComparison.dll <publisher|subscriber> [options]");
            Environment.Exit(1);
        }

        var mode = args[0].ToLowerInvariant();
        var rest = args.Skip(1).ToArray();

        switch (mode)
        {
            case "publisher":
                await PublisherProgram.RunAsync(rest);
                break;
            case "subscriber":
                await SubscriberProgram.RunAsync(rest);
                break;
            default:
                Console.Error.WriteLine($"Unknown mode: {args[0]}. Use publisher or subscriber.");
                Environment.Exit(1);
                break;
        }
    }
}