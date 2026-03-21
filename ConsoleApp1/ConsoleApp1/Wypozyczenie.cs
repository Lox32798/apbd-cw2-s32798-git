namespace ConsoleApp1;

public class Wypozyczenie
{
    public DateTime  Data { set; get; }
    public DateTime  Termin { set; get; }
    public DateTime?  Zwrot { set; get; }
    public decimal  Oplata { set; get; }
    
    public Czlowiek czlowiek;
    public Sprzet sprzet;
}