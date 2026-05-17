using System.Text.Json;
using CarDbCli.Services;

namespace CarDbCli;

class Program
{
    static void Main(string[] args)
    {
        var carService = new CarService();

        if (args.Length == 0 || args[0] == "--help" || args[0] == "-h")
        {
            PrintHelp();
            return;
        }

        if (args[0] == "search")
        {
            string brand = string.Empty;
            for (int i = 1; i < args.Length; i++)
            {
                if (args[i] == "--brand" && i + 1 < args.Length)
                {
                    brand = args[i + 1];
                    break;
                }
            }

            if (string.IsNullOrWhiteSpace(brand))
            {
                Console.WriteLine("Error: Brand cannot be empty. Use: search --brand <name>");
                return;
            }

            ExecuteLocalSearch(carService, brand);
        }
        else if (args[0] == "mcp-start")
        {
            RunMcpServer(carService);
        }
        else
        {
            Console.WriteLine($"Unknown command: {args[0]}");
            PrintHelp();
        }
    }

    static void ExecuteLocalSearch(CarService carService, string brand)
    {
        var results = carService.SearchCarsByBrand(brand);
        if (results.Any())
        {
            Console.WriteLine($"Found {results.Count} car(s) for brand '{brand}':");
            foreach (var car in results)
            {
                Console.WriteLine($"- [{car.Id}] {car.Brand} {car.Model} ({car.Year}) | {car.Specs}");
            }
        }
        else
        {
            Console.WriteLine($"No cars found for brand '{brand}'.");
        }
    }

    static void RunMcpServer(CarService carService)
    {
        while (Console.ReadLine() is string input)
        {
            try
            {
                using var doc = JsonDocument.Parse(input);
                var root = doc.RootElement;
                
                if (!root.TryGetProperty("method", out var methodProp)) continue;
                string method = methodProp.GetString() ?? "";
                var id = root.GetProperty("id");

                if (method == "initialize")
                {
                    var response = new { jsonrpc = "2.0", id = id, result = new { protocolVersion = "2024-11-05", capabilities = new { tools = new { } }, serverInfo = new { name = "car-db-server", version = "1.0.0" } } };
                    Console.WriteLine(JsonSerializer.Serialize(response));
                }
                else if (method == "tools/list")
                {
                    var response = new { jsonrpc = "2.0", id = id, result = new { tools = new[] { new { name = "search_cars", description = "Search internal database for car technical specifications by brand name.", inputSchema = new { type = "object", properties = new { brand = new { type = "string", description = "The brand of the car (e.g. Suzuki, Toyota)" } }, required = new[] { "brand" } } } } } };
                    Console.WriteLine(JsonSerializer.Serialize(response));
                }
                else if (method == "tools/call")
                {
                    var paramsProp = root.GetProperty("params");
                    string toolName = paramsProp.GetProperty("name").GetString() ?? "";

                    if (toolName == "search_cars")
                    {
                        var arguments = paramsProp.GetProperty("arguments");
                        string brand = arguments.GetProperty("brand").GetString() ?? "";

                        var cars = carService.SearchCarsByBrand(brand);
                        string textResult = "";

                        if (cars.Any())
                        {
                            textResult = $"Found {cars.Count} car(s):\n" + string.Join("\n", cars.Select(c => $"- {c.Brand} {c.Model} ({c.Year}): {c.Specs}"));
                        }
                        else
                        {
                            textResult = $"No cars found for brand '{brand}' in the local database.";
                        }

                        var response = new { jsonrpc = "2.0", id = id, result = new { content = new[] { new { type = "text", text = textResult } } } };
                        Console.WriteLine(JsonSerializer.Serialize(response));
                    }
                }
            }
            catch
            {
        
            }
        }
    }

    static void PrintHelp()
    {
        Console.WriteLine("Car Database CLI Tool");
        Console.WriteLine("\nUsage:");
        Console.WriteLine("  search --brand <name>   Search cars by brand manually");
        Console.WriteLine("  mcp-start               Start MCP Server mode for AI integration");
        Console.WriteLine("  --help, -h              Show help");
    }
}