using System.Globalization;


const string correctPin = "1234";
const int maxPinAttempts = 3;
const decimal openingBalance = 15000m;
const decimal minimumWithdrawal = 100m;
const decimal maximumWithdrawalPerTransaction = 5000m;
const decimal dailyWithdrawalLimit = 10000m;
const decimal maximumDepositPerOperation = 20000m;

decimal currentBalance = openingBalance;
decimal totalWithdrawn = 0m;
decimal totalDeposited = 0m;
int atmNotes200 = 20;
int atmNotes100 = 30;

Console.WriteLine("===== BANK ATM SYSTEM =====");


bool isAuthenticated = false;
int remainingAttempts = maxPinAttempts;

while (remainingAttempts > 0 && !isAuthenticated)
{
    Console.Write("Enter PIN: ");
    string enteredPin = (Console.ReadLine() ?? "").Trim();

    if (enteredPin == correctPin)
    {
        isAuthenticated = true;
    }
    else
    {
        remainingAttempts--;
        Console.WriteLine($"Wrong PIN. Attempts left: {remainingAttempts}");
    }
}

if (!isAuthenticated)
{
    Console.WriteLine("Access blocked due to too many failed PIN attempts.");
    return;
}


bool isRunning = true;

while (isRunning)
{
    Console.WriteLine();
    Console.WriteLine("1. Check Balance   2. Withdraw Cash   3. Deposit Cash   4. Exit");
    Console.Write("Choose: ");
    string choice = (Console.ReadLine() ?? "").Trim();

    switch (choice)
    {
        case "1":
            Console.WriteLine($"Current balance: {currentBalance.ToString("N2", CultureInfo.InvariantCulture)} EGP");
            break;

        case "2":
            
            Console.Write("Amount to withdraw: ");
            string withdrawalInput = (Console.ReadLine() ?? "").Trim();

            if (!decimal.TryParse(withdrawalInput, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal requestedAmount))
            {
                Console.WriteLine("Withdrawal rejected: invalid amount. Please enter a numeric value.");
                break;
            }

            decimal remainingDailyLimit = dailyWithdrawalLimit - totalWithdrawn;
            int totalAtmCash = (atmNotes200 * 200) + (atmNotes100 * 100);

            if (requestedAmount < minimumWithdrawal)
            {
                Console.WriteLine($"Withdrawal rejected: minimum withdrawal is {minimumWithdrawal.ToString("N2", CultureInfo.InvariantCulture)} EGP.");
            }
            else if (requestedAmount > maximumWithdrawalPerTransaction)
            {
                Console.WriteLine($"Withdrawal rejected: maximum withdrawal per transaction is {maximumWithdrawalPerTransaction.ToString("N2", CultureInfo.InvariantCulture)} EGP.");
            }
            else if (requestedAmount % 100m != 0m)
            {
                Console.WriteLine("Withdrawal rejected: amount must be a multiple of 100 EGP.");
            }
            else if (requestedAmount > currentBalance)
            {
                Console.WriteLine($"Withdrawal rejected: insufficient balance. Available balance is {currentBalance.ToString("N2", CultureInfo.InvariantCulture)} EGP.");
            }
            else if (requestedAmount > remainingDailyLimit)
            {
                Console.WriteLine($"Withdrawal rejected: exceeds remaining daily limit of {remainingDailyLimit.ToString("N2", CultureInfo.InvariantCulture)} EGP.");
            }
            else if (requestedAmount > totalAtmCash)
            {
                Console.WriteLine($"Withdrawal rejected: only {totalAtmCash.ToString("N0", CultureInfo.InvariantCulture)} EGP is left in the ATM.");
            }
            else
            {
                
                int requestedWholeAmount = (int)requestedAmount;
                int notes200ToDispense = Math.Min(requestedWholeAmount / 200, atmNotes200);
                int remainingAfter200 = requestedWholeAmount - (notes200ToDispense * 200);
                int notes100ToDispense = remainingAfter200 / 100;

                if (notes100ToDispense > atmNotes100 || (notes200ToDispense * 200) + (notes100ToDispense * 100) != requestedWholeAmount)
                {
                    Console.WriteLine("Withdrawal rejected: the ATM does not have the required banknote combination for this amount.");
                }
                else
                {
                    currentBalance -= requestedAmount;
                    totalWithdrawn += requestedAmount;
                    atmNotes200 -= notes200ToDispense;
                    atmNotes100 -= notes100ToDispense;

                    if (notes200ToDispense > 0 && notes100ToDispense > 0)
                    {
                        Console.WriteLine($"Take: {notes200ToDispense} x 200, {notes100ToDispense} x 100");
                    }
                    else if (notes200ToDispense > 0)
                    {
                        Console.WriteLine($"Take: {notes200ToDispense} x 200");
                    }
                    else
                    {
                        Console.WriteLine($"Take: {notes100ToDispense} x 100");
                    }

                    Console.WriteLine($"Remaining balance: {currentBalance.ToString("N2", CultureInfo.InvariantCulture)} EGP");
                }
            }
            break;

        case "3":
            
            Console.Write("How many banknotes will you deposit? ");
            string banknoteCountInput = (Console.ReadLine() ?? "").Trim();

            if (!int.TryParse(banknoteCountInput, NumberStyles.Integer, CultureInfo.InvariantCulture, out int banknoteCount) || banknoteCount <= 0)
            {
                Console.WriteLine("Invalid number of banknotes. No deposit was made.");
                break;
            }

            decimal acceptedDepositTotal = 0m;
            int acceptedNotes200 = 0;
            int acceptedNotes100 = 0;

            for (int noteNumber = 1; noteNumber <= banknoteCount; noteNumber++)
            {
                Console.Write($"Insert banknote {noteNumber}: ");
                string noteInput = (Console.ReadLine() ?? "").Trim();

                if (!decimal.TryParse(noteInput, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal noteValue) ||
                    (noteValue != 100m && noteValue != 200m))
                {
                    Console.WriteLine("Rejected: only 100 EGP and 200 EGP banknotes are accepted.");
                    continue;
                }

                
                if (acceptedDepositTotal + noteValue > maximumDepositPerOperation)
                {
                    Console.WriteLine($"Deposit limit of {maximumDepositPerOperation.ToString("N2", CultureInfo.InvariantCulture)} EGP reached. Stopping banknote collection.");
                    break;
                }

                acceptedDepositTotal += noteValue;
                if (noteValue == 200m)
                {
                    acceptedNotes200++;
                }
                else
                {
                    acceptedNotes100++;
                }
            }

            if (acceptedDepositTotal > 0m)
            {
                currentBalance += acceptedDepositTotal;
                totalDeposited += acceptedDepositTotal;
                atmNotes200 += acceptedNotes200;
                atmNotes100 += acceptedNotes100;

                Console.WriteLine($"Accepted deposit: {acceptedDepositTotal.ToString("N2", CultureInfo.InvariantCulture)} EGP ({acceptedNotes200} x 200, {acceptedNotes100} x 100)");
                Console.WriteLine($"Updated balance: {currentBalance.ToString("N2", CultureInfo.InvariantCulture)} EGP");
            }
            else
            {
                Console.WriteLine("No deposit was made.");
            }
            break;

        case "4":
            isRunning = false;
            break;

        default:
            Console.WriteLine("Invalid choice. Please choose 1, 2, 3, or 4.");
            break;
    }
}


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

Console.WriteLine();
Console.WriteLine("===== SESSION SUMMARY =====");
Console.WriteLine($"Opening balance : {openingBalance.ToString("N2", CultureInfo.InvariantCulture)} EGP");
Console.WriteLine($"Total withdrawn : {totalWithdrawn.ToString("N2", CultureInfo.InvariantCulture)} EGP");
Console.WriteLine($"Total deposited : {totalDeposited.ToString("N2", CultureInfo.InvariantCulture)} EGP");
Console.WriteLine($"Final balance   : {currentBalance.ToString("N2", CultureInfo.InvariantCulture)} EGP");
Console.WriteLine($"Balance status  : {balanceStatus}");
