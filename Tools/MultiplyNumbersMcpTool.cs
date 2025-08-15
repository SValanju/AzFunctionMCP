using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Extensions.Mcp;
using Microsoft.Extensions.Logging;

namespace AzFunctionMCP.Tools;

public class MultiplyNumbersMcpTool
{
    private readonly ILogger _logger;

    public MultiplyNumbersMcpTool(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<MultiplyNumbersMcpTool>();
    }

    [Function("MultiplyNumbersMcpTool")]
    public IActionResult Run(
        [McpToolTrigger(ToolDefinitions.MultiplyNumbersTool.Name, ToolDefinitions.MultiplyNumbersTool.Description)] ToolInvocationContext context,
        [McpToolProperty(ToolDefinitions.MultiplyNumbersTool.Param1.Name, ToolDefinitions.DataTypes.Number, ToolDefinitions.MultiplyNumbersTool.Param1.Description)] int firstNumber,
        [McpToolProperty(ToolDefinitions.MultiplyNumbersTool.Param2.Name, ToolDefinitions.DataTypes.Number, ToolDefinitions.MultiplyNumbersTool.Param2.Description)] int secondNumber)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");

        return new OkObjectResult($"Hi. I am {ToolDefinitions.MultiplyNumbersTool.Name}!. The result of {firstNumber} multiplied by {secondNumber} is: {firstNumber * secondNumber}");
    }
}
