// Constants
const int menuFirstChoice = 1;
const int menuLastChoice = 4;
const int maxAttempts = 3;
const string correctPin = "1234";
const decimal openingBalance = 15000;

// Account State
decimal currentBalance = openingBalance;

// Customer Authentication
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

// ATM Services
if (isAuthenticated)
{
    int choice;

    do
    {
        Console.WriteLine("===== ATM MENU =====");
        Console.WriteLine("[1]. Check Balance");
        Console.WriteLine("[2]. Withdraw Cash");
        Console.WriteLine("[3]. Deposit Cash");
        Console.WriteLine("[4]. Exit");
        Console.WriteLine("====================");

        Console.Write("Choose an option: ");
        string? choiceInput = Console.ReadLine();

        bool isParsed = int.TryParse(choiceInput, out choice);

        if (!isParsed || choice < menuFirstChoice || choice > menuLastChoice)
        {
            Console.WriteLine("Invalid choice!");
            continue;
        }

        switch (choice)
        {
            case 1:
                Console.WriteLine($"Current Balance: {currentBalance:N2} EGP");
                break;

            case 2:
                Console.WriteLine("[2]. Withdraw Cash");
                break;

            case 3:
                Console.WriteLine("[3]. Deposit Cash");
                break;

            case 4:
                break;
        }

    } while (choice != 4);
}
else
{
    Console.WriteLine("Access Blocked!");
}
