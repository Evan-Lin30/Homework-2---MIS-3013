string correctPassword = "mis3013isgreat!";
int maxAttempts = 3;
int attemptsUsed = 0;
bool isAccessGranted = false;
string enteredPassword = "";


do
{
    Console.WriteLine("Please enter the security password:");
    enteredPassword = Console.ReadLine();

    if (enteredPassword == correctPassword)
    {
        Console.WriteLine("Access Granted");
        isAccessGranted = true;
        attemptsUsed++;
    }
    else
    {
        attemptsUsed++;
        Console.WriteLine($"You have , {maxAttempts - attemptsUsed}, left");
    }
} while (!isAccessGranted&& attemptsUsed < maxAttempts);

if (isAccessGranted == false)
{
Console.WriteLine("Security Lockdown Initiated");
}
