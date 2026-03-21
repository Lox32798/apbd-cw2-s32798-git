namespace ConsoleApp1;

public class Laptop : Sprzet
{
    public string Id { get; set; }
    public string Name { get; set; }

    public static string Description = "A laptop[a] is a portable personal computer (PC). Laptops typically have a clamshell form factor with a flat-panel screen on the inside of the upper lid and an alphanumeric keyboard and pointing device on the inside of the lower lid.";
    public string Status { get; set; }

    public string Waga { get; set; }
    public string Processor  { get; set; }
}