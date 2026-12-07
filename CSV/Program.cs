string filePath = "small_csv.csv";
double totalEng = 0.0;
double countEng = 0.0;
double avgEng = 0.0;

double totalMkt = 0.0;
double countMkt = 0.0;
double avgMkt = 0.0;

double totalAll = 0.0;
double countAll = 0.0;
double avgAll = 0.0;

string[] lines = File.ReadAllLines(filePath);

foreach (string line in lines.Skip(1))
{
    string[] colums = line.Split(",");
    string empid = colums[0];
    string name = colums[1];
    string dept = colums[2];
    double salary = double.Parse(colums[3]);
    totalAll = totalAll + salary;
    countAll++;
    string join = colums[4];

    Console.WriteLine($"Employee ID: {empid} Name: {name} Department: {dept} Salary: {salary} Joined date: {join}");
    
    if (dept == "Engineering")
    {
        totalEng = totalEng + salary;
        countEng++;
    }
    if (dept == "Marketing")
    {
        totalMkt = totalMkt + salary;
        countMkt++;
    }
}
Console.WriteLine("\nEmployee Department, Name, and Salary is:");
foreach (string line in lines.Skip(1))
{
    string[] colums = line.Split(",");
    string name = colums[1];
    string dept = colums[2];
    double salary = double.Parse(colums[3]);

    if (dept == "Engineering")
    {
        Console.WriteLine($"Engineer: {name} Salary:{salary:C2}");
    }

    if (dept == "Marketing")
    {
        Console.WriteLine($"Marketer: {name} Salary:{salary:C2}");
    }
}

if (countEng != 0)
{
    avgEng = totalEng / countEng;
}
Console.WriteLine($"\nEngineering department average salary is: {avgEng:C2}");
File.WriteAllLines("newcsv.csv", lines);

using (StreamWriter writer = new StreamWriter("writer.csv", false))
{
    writer.WriteLine("EmployeeID,Name,Department,Salary,JoiningDate");
    using (StreamReader reader = new StreamReader(filePath))
    {
        string header = reader.ReadLine();
    }
}
if (countMkt != 0)
{
    avgMkt = totalMkt / countMkt;
}
Console.WriteLine($"Marketing department average salary is: {avgMkt:C2}");

if (countAll != 0)
{
    avgAll = totalAll / countAll;
}
Console.WriteLine($"All employees average salary is: {avgAll:C2}");

totalEng = 0.0;
countEng = 0.0;
avgEng = 0.0;

totalMkt = 0.0;
countMkt = 0.0;
avgMkt = 0.0;

totalAll = 0.0;
countAll = 0.0;
avgAll = 0.0;
using (StreamReader reader = new StreamReader(filePath))
{
    string header = reader.ReadLine();

    string line_by_line;

    while ((line_by_line = reader.ReadLine()) != null)
    {
        string[] colums = line_by_line.Split(",");
        string empid = colums[0];
        string name = colums[1];
        string dept = colums[2];
        double salary = double.Parse(colums[3]);
        totalAll = totalAll + salary;
        countAll++;
        string join = colums[4];
        
        Console.WriteLine($"\nEmployee ID: {empid} Name: {name} Department: {dept} Salary: {salary} Joined date: {join}");

        if (dept == "Engineering")
        {
            totalEng = totalEng + salary;
            countEng++;
        }
        if (dept == "Marketing")
        {
            totalMkt = totalMkt + salary;
            countMkt++;
        }
    }
}
if (countEng != 0)
{
    avgEng = totalEng / countEng;
}
Console.WriteLine($"Engineering department average salary is: {avgEng:C2}");

if (countMkt != 0)
{
    avgMkt = totalMkt / countMkt;
}
Console.WriteLine($"Marketing department average salary is: {avgMkt:C2}");

if (countAll != 0)
{
    avgAll = totalAll / countAll;
}
Console.WriteLine($"All employees average salary is: {avgAll:C2}");