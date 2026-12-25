// Constants - Authentication
const int maxAttempts = 3;
const string correctPin = "1234";

// Constants - ATM Menu
const int menuFirstChoice = 1;
const int menuLastChoice = 4;

// Constants - Withdrawal Rules
const decimal openingBalance = 15000;
const decimal minimumWithdrawal = 100;
const decimal maximumWithdrawal = 5000;
const decimal maxDailyLimit = 10000;

// Constants - Banknotes
const int initialNotes200 = 20;
const int initialNotes100 = 30;

const int denomination200 = 200;
const int denomination100 = 100;

// Account State
decimal currentBalance = openingBalance;
decimal remainingDailyLimit = maxDailyLimit;

// ATM State
int availableNotes200 = initialNotes200;
int availableNotes100 = initialNotes100;

decimal atmBalance = (availableNotes200 * denomination200) + (availableNotes100 * denomination100);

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
            // Check Balance
            case 1:
                Console.WriteLine($"Current Balance: {currentBalance:N2} EGP");
                break;

            // Cash Withdrawal
            case 2:
                Console.WriteLine("\n===== CASH WITHDRAWAL =====");

                // Read Withdrawal Amount
                Console.Write("Enter Amount: ");
                string? amountInput = Console.ReadLine();

                bool isValidAmount = decimal.TryParse(amountInput, out decimal amount);

                // Input Validation
                if (!isValidAmount)
                {
                    Console.WriteLine("Invalid amount. Please enter a valid number.");
                    break;
                }

                if (amount < minimumWithdrawal)
                {
                    Console.WriteLine($"Minimum withdrawal amount is {minimumWithdrawal:N2} EGP.");
                    break;
                }

                if (amount > maximumWithdrawal)
                {
                    Console.WriteLine($"Maximum withdrawal amount is {maximumWithdrawal:N2} EGP.");
                    break;
                }

                if (amount % denomination100 != 0)
                {
                    Console.WriteLine($"Withdrawal amount must be a multiple of {denomination100} EGP.");
                    break;
                }

                // Business Rules Validation
                if (amount > currentBalance)
                {
                    Console.WriteLine("Insufficient account balance.");
                    break;
                }

                if (amount > remainingDailyLimit)
                {
                    Console.WriteLine($"Daily withdrawal limit exceeded. Remaining limit: {remainingDailyLimit:N2} EGP.");
                    break;
                }

                if (amount > atmBalance)
                {
                    Console.WriteLine("Insufficient cash in the ATM.");
                    break;
                }

                // Calculate Required Banknotes
                int requiredNotes200 = Math.Min((int)(amount / denomination200), availableNotes200);

                decimal remainingAmount = amount - (requiredNotes200 * denomination200);

                int requiredNotes100 = (int)(remainingAmount / denomination100);

                // Validate Banknotes Availability
                if (requiredNotes100 > availableNotes100)
                {
                    Console.WriteLine("The ATM cannot dispense the exact requested amount.");
                    break;
                }

                // Update ATM State
                availableNotes200 -= requiredNotes200;
                availableNotes100 -= requiredNotes100;

                atmBalance = (availableNotes200 * denomination200) + (availableNotes100 * denomination100);

                // Update Account State
                remainingDailyLimit -= amount;
                currentBalance -= amount;

                // Withdrawal Result
                Console.WriteLine("\n===== WITHDRAWAL SUCCESSFUL =====");
                Console.WriteLine($"Withdrawn Amount: {amount:N2} EGP");
                Console.WriteLine($"{denomination200} EGP Notes: {requiredNotes200}");
                Console.WriteLine($"{denomination100} EGP Notes: {requiredNotes100}");
                Console.WriteLine($"Current Balance: {currentBalance:N2} EGP");
                Console.WriteLine($"Remaining Daily Limit: {remainingDailyLimit:N2} EGP");
                Console.WriteLine("=================================\n");

                break;

            // Cash Deposit
            case 3:
                Console.WriteLine("[3]. Deposit Cash");
                break;

            // Exit
            case 4:
                break;
        }

    } while (choice != 4);
}
else
{
    Console.WriteLine("Access Blocked!");
}
