namespace ConsoleApp1;

public class Servis
{
    public Object createobject()
    {
        return new Servis();
    }

    public string generateId()
    {
        return Guid.NewGuid().ToString();
    }
}