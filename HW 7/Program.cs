using System.IO;
using System.Text.Json;
public class Owner
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Make { get; set; } = "";
    public int Year { get; set; } = 0;
    public string Model { get; set; } = "";
    public string Color { get; set; } = "";
}
public class Program
{
    public static void Main()
    {
        string jsonText = File.ReadAllText("Car_Owners.json");
        List<Owner> owners = JsonSerializer.Deserialize<List<Owner>>(jsonText);
        
        Console.WriteLine("====== MAIN MENU =======");
        Console.WriteLine("1. Display all car owner information");
        Console.WriteLine("2. Search by color");
        int option = Convert.ToInt16(Console.ReadLine());


        if (option == 1)
        {
            foreach (Owner o in owners)
            {
                DisplayInfo(o);
                //Console.WriteLine($"\n firstname: {o.FirstName}");
                //Console.WriteLine($"lastname: {o.LastName}");
                //Console.WriteLine($"make: {o.Make}");
                //Console.WriteLine($"year: {o.Year}");
                //Console.WriteLine($"model: {o.Model}");
                //Console.WriteLine($"color: {o.Color}");
            }
        }
        else if (option == 2)
        {
            //search by color
            Console.WriteLine("Please enter the color:");
            string user_color = Console.ReadLine();

            foreach (Owner o in owners)
            {
                if (o.Color == user_color)
                {
                    DisplayInfo(o);
                    //Console.WriteLine($"/nfirstname {o.FirstName}");
                    //Console.WriteLine($"/nlastname {o.LastName}");
                   // Console.WriteLine($"/make {o.Make}");
                   // Console.WriteLine($"/year {o.Year}");
                   // Console.WriteLine($"/model {o.Model}");
                   // Console.WriteLine($"/color {o.Color}");
                }
            }
        }
        else
        {
            Console.WriteLine("Incorrect option. Please choose between 1 and 2.");
        }
    }

    public static void DisplayInfo(Owner o)
    {
        Console.WriteLine($"\nfirstname {o.FirstName}");
        Console.WriteLine($"lastname {o.LastName}");
        Console.WriteLine($"make {o.Make}");
        Console.WriteLine($"year {o.Year}");
        Console.WriteLine($"model {o.Model}");
        Console.WriteLine($"color {o.Color}");
    }
}