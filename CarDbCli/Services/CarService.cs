using CarDbCli.Models;

namespace CarDbCli.Services;

public class CarService
{
    private readonly List<Car> _database = new()
    {
        new Car { Id = "1", Brand = "Suzuki", Model = "Skipidi", Year = 2010, Specs = "1.3L, Hatchback, FWD" },
        new Car { Id = "2", Brand = "SsangYong", Model = "Kyron", Year = 2008, Specs = "2.0L Diesel, SUV, 4WD" },
        new Car { Id = "3", Brand = "Toyota", Model = "Corolla", Year = 2015, Specs = "1.6L, Sedan, FWD" }
    };

    public List<Car> SearchCarsByBrand(string brand)
    {
        if (string.IsNullOrWhiteSpace(brand))
        {
            return new List<Car>();
        }

        return _database
            .Where(c => c.Brand.Contains(brand, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}