namespace ConsoleApp1;

public class Servis
{
    private const int LimitStudent = 2;
    private const int LimitPracownik = 5;
    private const decimal KaraZaDzien = 5m;
    private DataBase db = new DataBase();
    public Object createobject()
    {
        return new Servis();
    }
    private int AktywneWypozyczenia(Czlowiek c)
    {
        return db.Wypozyczenie.Count(w => w.czlowiek == c && w.Zwrot == null);
    }
    
    
    public void addWyporzycznie(Sprzet sprzet, Czlowiek czlowiek)
    {
        sprzet.Status = "Wypozyczony";
        if (sprzet.Status == "Niedostępny")
        {
            Console.WriteLine("Sprzęt jest niedostępny i nie może zostać wypożyczony.");
            return;
        }
        Wypozyczenie w = new Wypozyczenie
        {
            Data = DateTime.Now,
            Termin = DateTime.Now.AddDays(14),
            czlowiek =  czlowiek,
            sprzet = sprzet
        };
        db.addWypozyczenie(w);
    }

    public Sprzet createSprzet(string sprzetName, string field1, string field2)
    {
        Sprzet s;
        switch (sprzetName.ToLower())
        {
            case "laptop":
                s = new Laptop
                {
                    Name = sprzetName,
                    Status = "Available",
                    Waga = field1,
                    Processor = field2
                };
                break;

            case "camera":
                s = new Camera
                {
                    Name = sprzetName,
                    Status = "Available",
                    Resolution = field1,
                    Battery = field2
                };
                break;

            case "projector":
                s = new Projector
                {
                    Name = sprzetName,
                    Status = "Available",
                    Moc = field1,
                    SystempPojecyjny = field2
                };
                break;

            default:
                throw new ArgumentException("Unknown equipment type");
        }
        generateId(s);
        db.addSprzet(s);
        return s;
    }
    
    public Decimal ZwrotSprzetu(Sprzet sprzet)
    {
        
        Wypozyczenie? w = db.Wypozyczenie
            .FirstOrDefault(x => x.sprzet == sprzet && x.Zwrot == null);

        if (w == null)
            return 0;
        
        w.Zwrot = DateTime.Now;
        
        int dniSpóźnienia = (w.Zwrot.Value - w.Termin).Days;

        if (dniSpóźnienia > 0)
            w.Oplata = dniSpóźnienia * 5;
        else
            w.Oplata = 0;
        
        sprzet.Status = "Available";
        return w.Oplata;
    }
    public void generateId(Sprzet sprzet)
    {
        sprzet.Id = Guid.NewGuid().ToString();
    }
    public void generateId(Czlowiek czlowiek)
    {
        czlowiek.Id = Guid.NewGuid().ToString();
    }

    public void OznaczJakoNiedostepny(Sprzet sprzet)
    {
        sprzet.Status = "Niedostępny";
    }
    
    public void PokazAktywneWypozyczenia(Czlowiek czlowiek)
    {
        var aktywne = db.Wypozyczenie
            .Where(w => w.czlowiek == czlowiek && w.Zwrot == null)
            .ToList();

        if (aktywne.Count == 0)
        {
            Console.WriteLine("Użytkownik nie ma aktywnych wypożyczeń.");
            return;
        }

        Console.WriteLine("Aktywne wypożyczenia użytkownika:");

        foreach (Wypozyczenie w in aktywne)
        { 
            Console.WriteLine($"- {w.sprzet.Name}, wypożyczono: {w.Data}, termin: {w.Termin}");
        }
    }
    public void PokazPrzeterminowane()
    {
        var przeterminowane = db.Wypozyczenie
            .Where(w => w.Zwrot == null && w.Termin < DateTime.Now)
            .ToList();

        if (przeterminowane.Count == 0)
        {
            Console.WriteLine("Brak przeterminowanych wypożyczeń.");
            return;
        }

        Console.WriteLine("Przeterminowane wypożyczenia:");

        foreach (var w in przeterminowane)
        {
            int dni = (DateTime.Now - w.Termin).Days;

            Console.WriteLine(
                $"- {w.sprzet.Name}, użytkownik: {w.czlowiek.Name}, " +
                $"termin: {w.Termin}, spóźnienie: {dni} dni");
        }
    }

    public void Raport()
    {
        Console.WriteLine("===== RAPORT WYPOŻYCZALNI =====");
        foreach (var wypozyczenie in db.Wypozyczenie)
        {
            Console.WriteLine(wypozyczenie);
        }
    }
}