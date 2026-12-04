using System.Text.Json;

namespace DevMind.API.Services;

public sealed class ToolExecutionService(
    CalculatorTool calculatorTool)
{
    public object Execute(string toolName, JsonElement arguments)
    {
        var a = arguments.GetProperty("a").GetDouble();
        var b = arguments.GetProperty("b").GetDouble();

        return toolName switch
        {
            "Add" => calculatorTool.Add(a, b),

            "Subtract" => calculatorTool.Subtract(a, b),

            "Multiply" => calculatorTool.Multiply(a, b),

            "Divide" => calculatorTool.Divide(a, b),

            _ => throw new InvalidOperationException(
                $"Unknown tool: {toolName}")
        };
    }
}