// Constants
const int maxAttempts = 3;
const string correctPin = "1234";

//  Customer Authentication
int attemptsLeft = maxAttempts;
bool isAuthenticated = false;

while (attemptsLeft > 0 && !isAuthenticated)
{
    Console.Write("Enter PIN: ");
    string? enteredPin = Console.ReadLine();

    if (correctPin == enteredPin)
    {
        isAuthenticated = true;
        Console.WriteLine("Login Successful!");
    }
    else
    {
        attemptsLeft--;
        Console.WriteLine($"Wrong PIN. Attempts left: {attemptsLeft}");
    }

}

if (isAuthenticated)
{
    Console.WriteLine("===== ATM MENU =====");
}
else
{
    Console.WriteLine("Access Blocked!");
}
