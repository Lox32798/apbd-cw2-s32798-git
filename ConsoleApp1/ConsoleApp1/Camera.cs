namespace ConsoleApp1;

public class Camera : Sprzet
{
    public string Id { get; set; }
    public string Name { get; set; }
    public static string Description = "A camera is an instrument used to capture and store images and videos, either digitally via an electronic image sensor, or chemically via a light-sensitive material such as photographic film.";
    public string Status { get; set; }

    public string Resolution { get; set; }
    public string Battery { get; set; }
}