namespace ConsoleApp1;

public class Servis
{
    public Object createobject()
    {
        return new Servis();
    }

    public void generateId(Sprzet sprzet)
    {
        sprzet.Id = Guid.NewGuid().ToString();
    }
}