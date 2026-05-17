namespace CarDbCli.Models;

public class Car
{
    public string Id { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Specs { get; set; } = string.Empty;
}