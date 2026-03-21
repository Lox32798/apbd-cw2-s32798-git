namespace ConsoleApp1;

public class Program
{
        public static void Main(string[] args)
        {
            var db = new DataBase();
            var equipment = new EquipmentService(db);
            var rental = new RentalService(db);

            Console.WriteLine("=== 1. Dodanie sprzętu ===");
            var laptop = equipment.Create("laptop", "2kg", "i7");
            var camera = equipment.Create("camera", "1080p", "3000mAh");
            var projector = equipment.Create("projector", "500W", "LCD");

            Console.WriteLine("Dodano: laptop, camera, projector\n");

            Console.WriteLine("=== 2. Dodanie użytkowników ===");
            var student = new Sudent { Name = "Jan Student" };
            var employee = new Employee { Name = "Adam Pracownik" };
            db.czlowiek.Add(student);
            db.czlowiek.Add(employee);

            Console.WriteLine("Dodano: Student i Pracownik\n");

            Console.WriteLine("=== 3. Poprawne wypożyczenie sprzętu ===");
            rental.Rent(laptop, student);
            Console.WriteLine("Student wypożyczył laptop\n");

            Console.WriteLine("=== 4. Próba niepoprawnej operacji ===");
            equipment.MarkUnavailable(camera);
            bool ok = rental.Rent(camera, student);
            Console.WriteLine(ok ? "Wypożyczono" : "Nie można wypożyczyć sprzętu niedostępnego\n");

            Console.WriteLine("=== 5. Zwrot sprzętu w terminie ===");
            decimal oplata1 = rental.Return(laptop);
            Console.WriteLine($"Zwrot laptopa. Kara: {oplata1} zł\n");

            Console.WriteLine("=== 6. Zwrot opóźniony ===");
            rental.Rent(projector, employee);

            
            var wyp = db.Wypozyczenie.First(w => w.sprzet == projector);
            wyp.Termin = DateTime.Now.AddDays(-3); // 3 dni spóźnienia

            decimal oplata2 = rental.Return(projector);
            Console.WriteLine($"Zwrot projektora. Kara: {oplata2} zł\n");
    }
}