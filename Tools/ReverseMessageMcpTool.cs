using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Extensions.Mcp;
using Microsoft.Extensions.Logging;

namespace AzFunctionMCP.Tools;

public class ReverseMessageMcpTool
{
    private readonly ILogger _logger;

    public ReverseMessageMcpTool(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<ReverseMessageMcpTool>();
    }

    [Function("ReverseMessageMcpTool")]
    public IActionResult Run(
        [McpToolTrigger(ToolDefinitions.ReverseMessageTool.Name, ToolDefinitions.ReverseMessageTool.Description)] ToolInvocationContext context,
        [McpToolProperty(ToolDefinitions.ReverseMessageTool.Param.Name, ToolDefinitions.DataTypes.String, ToolDefinitions.ReverseMessageTool.Param.Description)] string message)
    {
        _logger.LogInformation("C# MCP Tool trigger function processed a request. :: " + ToolDefinitions.HelloWorldTool.Name);

        string reversedMessage = new string(message.ToCharArray().Reverse().ToArray());
        return new OkObjectResult($"Hi. I'm {ToolDefinitions.ReverseMessageTool.Name}!. The reversed message is: {reversedMessage}");
    }
}
