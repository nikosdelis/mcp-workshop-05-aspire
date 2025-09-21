# 05-aspire.Calculator

Small ASP.NET Core sample that hosts an MCP (Model Context Protocol) server exposing a simple Calculator tool.

Overview
- Minimal web app (Program.cs) that registers an MCP server and maps endpoints.
- CalculatorTool (Tools/CalculatorTool.cs) is annotated as an McpServerToolType and exposes several arithmetic methods and a prime-number helper.
- The app configures console logging and registers the tool with an HTTP transport. The MCP endpoint is mounted at `/mcp`.

Features
- Add(a, b) — returns a + b
- Subtract(a, b) — returns a - b
- Multiply(a, b) — returns a * b
- Divide(a, b) — returns a / b, throws for division by zero
- NextFivePrimeNumbers(startNumber) — returns the next 5 primes after the given number

Prerequisites
- .NET SDK (version compatible with the project; restore and build with dotnet CLI)
- Any required packages referenced by the project (restore will fetch them)

Run locally
1. Restore and build:
    - dotnet restore
    - dotnet build
2. Run:
    - dotnet run
3. The app starts an HTTP server and mounts MCP at `/mcp`. Console logging is enabled.

Notes for developers
- Program.cs uses the fluent registration:
  - AddMcpServer().WithHttpTransport(o => o.Stateless = true).WithTools<CalculatorTool>()
  - MapMcp("/mcp") exposes the registered tools on the configured path.
- CalculatorTool uses simple synchronous methods; the prime check uses a 6k±1 optimization for efficiency.
- Divide throws ArgumentException on divide-by-zero — callers should handle errors.

Suggested next steps
- Add integration tests exercising each tool method.
- Add authentication/authorization if the MCP endpoint will be exposed beyond trusted networks.
- Document the exact MCP payload/transport format used by your client(s) if external clients will integrate.

License and attribution
- Inspect project files for license details (not included here).

For more details, open Program.cs and Tools/CalculatorTool.cs in this repository.