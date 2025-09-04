using System;

class Program
{
    static async Task Main()
    {
        // The tool generates a client type based on service name.
        // Commonly HelloServiceClient or IHelloServiceClient depending on WSDL.
        using var client = new HelloServiceClient();
        var reply = await client.HelloAsync("VS Code");
        Console.WriteLine(reply);
    }
}

