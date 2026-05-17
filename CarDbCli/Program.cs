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
        else
        {
            Console.WriteLine($"Unknown command: {args[0]}");
            PrintHelp();
        }
    }

    static void PrintHelp()
    {
        Console.WriteLine("Car Database CLI Tool");
        Console.WriteLine("\nUsage:");
        Console.WriteLine("  search --brand <name>   Search cars by brand");
        Console.WriteLine("  --help, -h              Show help benefits");
    }
}