// Constants - Authentication
const int maxAttempts = 3;
const string correctPin = "1234";

// Constants - ATM Menu
const int menuFirstChoice = 1;
const int menuLastChoice = 4;

// Constants - Deposit Rules
const decimal maximumDepositPerTime = 20000;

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

// Session State
decimal totalWithdrawn = 0;
decimal totalDeposited = 0;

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
                string? withdrawalAmountInput = Console.ReadLine();

                bool isValidWithdrawalAmount = decimal.TryParse(withdrawalAmountInput, out decimal withdrawalAmount);

                // Input Validation
                if (!isValidWithdrawalAmount)
                {
                    Console.WriteLine("Invalid amount. Please enter a valid number.");
                    break;
                }

                if (withdrawalAmount < minimumWithdrawal)
                {
                    Console.WriteLine($"Minimum withdrawal amount is {minimumWithdrawal:N2} EGP.");
                    break;
                }

                if (withdrawalAmount > maximumWithdrawal)
                {
                    Console.WriteLine($"Maximum withdrawal amount is {maximumWithdrawal:N2} EGP.");
                    break;
                }

                if (withdrawalAmount % denomination100 != 0)
                {
                    Console.WriteLine($"Withdrawal amount must be a multiple of {denomination100} EGP.");
                    break;
                }

                // Business Rules Validation
                if (withdrawalAmount > currentBalance)
                {
                    Console.WriteLine("Insufficient account balance.");
                    break;
                }

                if (withdrawalAmount > remainingDailyLimit)
                {
                    Console.WriteLine($"Daily withdrawal limit exceeded. Remaining limit: {remainingDailyLimit:N2} EGP.");
                    break;
                }

                if (withdrawalAmount > atmBalance)
                {
                    Console.WriteLine("Insufficient cash in the ATM.");
                    break;
                }

                // Calculate Required Banknotes
                int withdrawalNotes200 = Math.Min((int)(withdrawalAmount / denomination200), availableNotes200);

                decimal remainingWithdrawalAmount = withdrawalAmount - (withdrawalNotes200 * denomination200);

                int withdrawalNotes100 = (int)(remainingWithdrawalAmount / denomination100);

                // Validate Banknotes Availability
                if (withdrawalNotes100 > availableNotes100)
                {
                    Console.WriteLine("The ATM cannot dispense the exact requested amount.");
                    break;
                }

                // Update ATM State
                availableNotes200 -= withdrawalNotes200;
                availableNotes100 -= withdrawalNotes100;

                atmBalance = (availableNotes200 * denomination200)
                           + (availableNotes100 * denomination100);

                // Update Account State
                remainingDailyLimit -= withdrawalAmount;
                currentBalance -= withdrawalAmount;

                // Update Session State
                totalWithdrawn += withdrawalAmount;

                // Withdrawal Result
                Console.WriteLine("\n===== WITHDRAWAL SUCCESSFUL =====");
                Console.WriteLine($"Withdrawn Amount: {withdrawalAmount:N2} EGP");
                Console.WriteLine($"{denomination200} EGP Notes: {withdrawalNotes200}");
                Console.WriteLine($"{denomination100} EGP Notes: {withdrawalNotes100}");
                Console.WriteLine($"Current Balance: {currentBalance:N2} EGP");
                Console.WriteLine($"Remaining Daily Limit: {remainingDailyLimit:N2} EGP");
                Console.WriteLine("=================================\n");

                break;

            // Cash Deposit
            case 3:
                {
                    Console.WriteLine("\n===== CASH DEPOSIT =====");

                    // Read Banknote Count
                    Console.Write("How many banknotes do you have? ");
                    string? depositBanknotesInput = Console.ReadLine();

                    bool isValidBanknoteCount = int.TryParse(depositBanknotesInput, out int banknoteCount);

                    if (!isValidBanknoteCount || banknoteCount <= 0)
                    {
                        Console.WriteLine("Invalid banknote count. Enter a positive number.");
                        break;
                    }

                    Console.WriteLine($"\nThe ATM only accepts {denomination100} and {denomination200} EGP banknotes.");

                    // Deposit State
                    decimal depositTotal = 0;

                    int deposited100 = 0;
                    int deposited200 = 0;

                    // Process Banknotes
                    for (int i = 1; i <= banknoteCount; i++)
                    {
                        Console.Write($"Enter banknote {i}: ");
                        string? banknoteAmountInput = Console.ReadLine();

                        bool isValidBanknoteAmount = decimal.TryParse(banknoteAmountInput, out decimal banknoteAmount);

                        // Validate Banknote
                        if (!isValidBanknoteAmount ||
                            (banknoteAmount != denomination100 && banknoteAmount != denomination200))
                        {
                            Console.WriteLine($"Rejected. Only {denomination100} and {denomination200} EGP banknotes are accepted.");
                            continue;
                        }

                        // Validate Deposit Limit
                        if (depositTotal + banknoteAmount > maximumDepositPerTime)
                        {
                            Console.WriteLine($"Deposit limit of {maximumDepositPerTime:N2} EGP exceeded. Banknote rejected.");
                            break;
                        }

                        // Accept Banknote
                        depositTotal += banknoteAmount;

                        if (banknoteAmount == denomination100)
                        {
                            deposited100++;
                        }
                        else
                        {
                            deposited200++;
                        }
                    }

                    // Validate Deposit Result
                    if (depositTotal == 0)
                    {
                        Console.WriteLine("No deposit was made.");
                        break;
                    }

                    // Deposit Result
                    Console.WriteLine("\n===== DEPOSIT SUCCESSFUL =====");
                    Console.WriteLine($"Deposited Amount: {depositTotal:N2} EGP");
                    Console.WriteLine($"{denomination100} EGP Notes: {deposited100}");
                    Console.WriteLine($"{denomination200} EGP Notes: {deposited200}");

                    // Update Account State
                    currentBalance += depositTotal;

                    // Update ATM State
                    availableNotes100 += deposited100;
                    availableNotes200 += deposited200;
                    atmBalance += depositTotal;

                    // Update Session State
                    totalDeposited += depositTotal;

                    // Display Updated Balance
                    Console.WriteLine($"Current Balance: {currentBalance:N2} EGP");
                    Console.WriteLine("==============================\n");

                    break;
                }
            // Exit
            case 4:
                break;
        }

    } while (choice != 4);

    // Determine Balance Status
    string balanceStatus;

    if (currentBalance > openingBalance)
    {
        balanceStatus = "Increased";
    }
    else if (currentBalance < openingBalance)
    {
        balanceStatus = "Decreased";
    }
    else
    {
        balanceStatus = "Unchanged";
    }

    // Session Summary
    Console.WriteLine("\n===== SESSION SUMMARY =====");
    Console.WriteLine($"Opening Balance: {openingBalance:N2} EGP");
    Console.WriteLine($"Total Withdrawn: {totalWithdrawn:N2} EGP");
    Console.WriteLine($"Total Deposited: {totalDeposited:N2} EGP");
    Console.WriteLine($"Final Balance: {currentBalance:N2} EGP");
    Console.WriteLine($"Balance Status: {balanceStatus}");
    Console.WriteLine("===========================");
}
else
{
    Console.WriteLine("Access Blocked!");
}
