# AzFunctionMCP

A sample Azure Functions project that implements the Model Context Protocol (MCP). This project is designed to be used with GitHub Copilot's agent mode and the ModelContextProtocol Inspector tool.

This project can be used as a template for building your own MCP applications, allowing you to manage and interact with data in a structured way.

## Prerequisites
- [Visual Studio 2022 or later](https://visualstudio.microsoft.com/vs/) (with Azure Functions workload installed)
- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- [Microsoft.Azure.Functions.Worker.Extensions.Mcp --prerelease](https://www.nuget.org/packages/Microsoft.Azure.Functions.Worker.Extensions.Mcp) (NuGet package)

## Configuration & Setup

1. **Clone the repository**
   ```sh
   git clone https://github.com/SValanju/AzFunctionMCP.git
   cd AzFunctionMCP
   ```

2. **Restore dependencies of the project**
   ```sh
   dotnet restore
   ```

3. **Run the project & copy the port no from the application URL**
   ```sh
   dotnet run
   ```

4. **Replace `{PORT}` with the actual port no in `.mcp.json` file**
   ```json
   {
     "servers": {
       "AzFunctionsMCP": {
         "type": "sse",
         "url": "http://localhost:{PORT}/runtime/webhooks/mcp/sse"
       }
     }
   }
   ```

## Using with GitHub Copilot Agent Mode

To use this MCP app in GitHub Copilot agent mode:
1. Ensure the `.mcp.json` file is present and updated as mentioned in above step. This file configures the MCP server for Copilot agent integration.
2. Open GitHub Copilot chat in your development environment.
3. Switch to Agent Mode in Copilot chat.
4. In the tools section, select your project name (e.g., AzFunctionsMCP) to connect the agent to your MCP server.
6. Ask the Copilot agent to perform actions like multiplying two numbers, it will use the available tool from our MCP server to process the request and return the result.

Refer to the Copilot agent documentation for details on agent mode setup and integration.

## Using with ModelContextProtocol/Inspector

To use AzFunctionsMCP with ModelContextProtocol/Inspector:

### 1. Install Inspector
Install the Inspector tool (refer to the official documentation for platform-specific instructions). Available as a node package, use:
```sh
npm install -g @modelcontextprotocol/inspector
```

### 2. Launch Inspector
Start the Inspector tool by running:
```sh
npx @modelcontextprotocol/inspector
```

### 3. Use Inspector
- Once the Inspector is running, it will provide an interactive interface.
- In the Inspector UI, add a new server configuration:
  - **Name**: AzFunctionsMCP
  - **Type**: SSE
  - **URL**: `http://localhost:{PORT}/runtime/webhooks/mcp/sse` (replace `{PORT}` with the actual port number from your running Azure Functions app)
- Click on Connect to start a session with the MCP server.
- Once connected, you can interact with the MCP server using the Inspector's UI.

Refer to the [Inspector](https://modelcontextprotocol.io/legacy/tools/inspector) documentation for advanced usage and troubleshooting.
