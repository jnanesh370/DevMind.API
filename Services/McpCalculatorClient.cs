
using ModelContextProtocol.Client;

namespace DevMind.API.Services;

public sealed class McpCalculatorClient
{
    public async Task<List<string>> GetAvailableToolsAsync(
        CancellationToken cancellationToken = default)
    {
        var transport = new StdioClientTransport(
            new StdioClientTransportOptions
            {
                Name = "DevMind Calculator MCP",
                Command = "dotnet",
                Arguments = ["run", "--no-build"],
                WorkingDirectory =
                    @"C:\Users\Admin\DevMindAI\DevMind.McpServer"
            });

        await using var client =
            await McpClient.CreateAsync(transport);

        var tools = await client.ListToolsAsync(
            cancellationToken: cancellationToken);

        return tools
            .Select(tool => $"{tool.Name}: {tool.Description}")
            .ToList();
    }
    public async Task<object?> ExecuteToolAsync(
    string toolName,
    double a,
    double b,
    CancellationToken cancellationToken = default)
    {
        var transport = new StdioClientTransport(
            new StdioClientTransportOptions
            {
                Name = "DevMind Calculator MCP",
                Command = "dotnet",
                Arguments = ["run", "--no-build"],
                WorkingDirectory =
                    @"C:\Users\Admin\DevMindAI\DevMind.McpServer"
            });

        await using var client =
            await McpClient.CreateAsync(transport);

        var result = await client.CallToolAsync(
            toolName,
            new Dictionary<string, object?>
            {
                ["a"] = a,
                ["b"] = b
            },
            cancellationToken: cancellationToken);

        return result.Content;
    }

    public async Task<List<McpToolInfo>> GetToolDefinitionsAsync(
        CancellationToken cancellationToken = default)
    {
        var transport = new StdioClientTransport(
            new StdioClientTransportOptions
            {
                Name = "DevMind Calculator MCP",
                Command = "dotnet",
                Arguments = ["run", "--no-build"],
                WorkingDirectory =
                    @"C:\Users\Admin\DevMindAI\DevMind.McpServer"
            });

        await using var client =
            await McpClient.CreateAsync(transport);

        var tools = await client.ListToolsAsync(
            cancellationToken: cancellationToken);

        return tools.Select(tool => new McpToolInfo(
            tool.Name,
            tool.Description ?? string.Empty
        )).ToList();
    }

    public sealed record McpToolInfo(
        string Name,
        string Description);

}
