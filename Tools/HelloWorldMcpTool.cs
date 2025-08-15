using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Extensions.Mcp;
using Microsoft.Extensions.Logging;

namespace AzFunctionMCP.Tools;

public class HelloWorldMcpTool
{
    private readonly ILogger _logger;

    public HelloWorldMcpTool(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<HelloWorldMcpTool>();
    }

    [Function("HelloWorldMcpTool")]
    public IActionResult Run([McpToolTrigger(ToolDefinitions.HelloWorldTool.Name, ToolDefinitions.HelloWorldTool.Description)] ToolInvocationContext context)
    {
        _logger.LogInformation("C# MCP Tool trigger function processed a request. :: " + ToolDefinitions.HelloWorldTool.Name);

        return new OkObjectResult($"Hi. I am {ToolDefinitions.HelloWorldTool.Name} and my message is 'HELLO WORLD!'");
    }
}
