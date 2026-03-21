namespace ConsoleApp1;

public class DataBase
{
    private List<Czlowiek>  czlowiek;
    private List<Sprzet> sprzets;
    public List<Wypozyczenie> Wypozyczenie { get; }

    public void addUser(Czlowiek user)
    {
        czlowiek.Add(user);
    }

    public void addSprzet(Sprzet sprzet)
    {
        sprzets.Add(sprzet);
    }

    public void addWypozyczenie(Wypozyczenie wypozycze)
    {
        Wypozyczenie.Add(wypozycze);
    }

    public void showSprzets()
    {
        foreach (Sprzet sprzet in sprzets)
        {
            Console.WriteLine(sprzet.Id + ", " + sprzet.Name + ", " + sprzet.Status);
        }
    }

    public void showAvaliableSprzets()
    {
        foreach (Sprzet sprzet in sprzets)
            if (sprzet.Status == "Avaliable")
            {
                Console.WriteLine(sprzet.Id + ", " + sprzet.Name);
            }
    }
}