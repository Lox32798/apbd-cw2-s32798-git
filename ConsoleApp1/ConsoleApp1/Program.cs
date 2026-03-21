namespace ConsoleApp1;

public class Program
{
    public static void Main(string[] args)
    {

        DataBase db = new DataBase();
        EquipmentService equipment = new EquipmentService(db);
        RentalService rental = new RentalService(db);

        var laptop = equipment.Create("laptop", "2kg", "i7");
        var student = new Sudent { Name = "Michal" };

        if (!rental.Rent(laptop, student))
            Console.WriteLine("Nie można wypożyczyć");

        decimal oplata = rental.Return(laptop);
        Console.WriteLine($"Kara: {oplata}");

    }
}