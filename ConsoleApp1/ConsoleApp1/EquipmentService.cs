namespace ConsoleApp1;

public class EquipmentService
{
    private readonly DataBase _db;

    public EquipmentService(DataBase db)
    {
        _db = db;
    }

    public Sprzet Create(string type, string f1, string f2)
    {
        Sprzet s = type.ToLower() switch
        {
            "laptop" => new Laptop { Waga = f1, Processor = f2 },
            "camera" => new Camera { Resolution = f1, Battery = f2 },
            "projector" => new Projector { Moc = f1, SystempPojecyjny = f2 },
            _ => throw new ArgumentException("Unknown type")
        };

        s.Id = Guid.NewGuid().ToString();
        s.Name = type;
        s.Status = "Available";

        _db.sprzets.Add(s);
        return s;
    }

    public void MarkUnavailable(Sprzet s, string reason = null)
    {
        s.Status = "Niedostępny";
    }
}