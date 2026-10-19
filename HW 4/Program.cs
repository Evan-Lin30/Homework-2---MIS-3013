class Program
{
    static decimal platinumTOUSD(decimal ounces)
    {
        return ounces * 1634.00m;
    }
    static void Main()
    {
        decimal platinumOunces = 0.0m;
        Console.WriteLine("Enter the number of ounces of platinum: ");
        platinumOunces = Convert.ToDecimal(Console.ReadLine());

        decimal totalUSD = 0.0m;
        totalUSD = platinumTOUSD(platinumOunces);
        Console.WriteLine($"Value in USD: {totalUSD:C2}");
    }
}