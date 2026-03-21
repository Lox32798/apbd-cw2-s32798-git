namespace ConsoleApp1;

public class RentalService
{
    private const int LimitStudent = 2;
    private const int LimitPracownik = 5;
    private const decimal KaraZaDzien = 5m;

    private readonly DataBase _db;

    public RentalService(DataBase db)
    {
        _db = db;
    }

    private int ActiveRentals(Czlowiek c) =>
        _db.Wypozyczenie.Count(w => w.czlowiek == c && w.Zwrot == null);

    private bool OverLimit(Czlowiek c)
    {
        int count = ActiveRentals(c);

        return c switch
        {
            Sudent => count >= LimitStudent,
            Employee => count >= LimitPracownik,
            _ => false
        };
    }

    public bool Rent(Sprzet s, Czlowiek c)
    {
        if (s.Status == "Niedostępny") return false;
        if (OverLimit(c)) return false;

        s.Status = "Wypożyczony";

        _db.Wypozyczenie.Add(new Wypozyczenie
        {
            Data = DateTime.Now,
            Termin = DateTime.Now.AddDays(14),
            czlowiek = c,
            sprzet = s
        });

        return true;
    }

    public decimal Return(Sprzet s)
    {
        var w = _db.Wypozyczenie
            .FirstOrDefault(x => x.sprzet == s && x.Zwrot == null);

        if (w == null) return 0;

        w.Zwrot = DateTime.Now;

        int delay = (w.Zwrot.Value - w.Termin).Days;
        w.Oplata = delay > 0 ? delay * KaraZaDzien : 0;

        s.Status = "Available";

        return w.Oplata;
    }
}