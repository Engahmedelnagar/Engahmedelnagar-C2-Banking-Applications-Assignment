using System.Globalization;

Console.WriteLine("===== SMART LOAN MANAGEMENT SYSTEM =====");
Console.WriteLine("Enter all 12 application values (dates as DD/MM/YYYY):");
Console.WriteLine();

// 2.1 Collect all 12 inputs in the exact order required before validating
Console.Write("1. Application date (DD/MM/YYYY): ");
string applicationDateInput = (Console.ReadLine() ?? "").Trim();

Console.Write("2. Full name: ");
string rawFullName = Console.ReadLine() ?? "";

Console.Write("3. National ID (14 digits): ");
string rawNationalId = (Console.ReadLine() ?? "").Trim();

Console.Write("4. Email: ");
string rawEmail = Console.ReadLine() ?? "";

Console.Write("5. Date of birth (DD/MM/YYYY): ");
string dateOfBirthInput = (Console.ReadLine() ?? "").Trim();

Console.Write("6. Employment start date (DD/MM/YYYY): ");
string employmentStartDateInput = (Console.ReadLine() ?? "").Trim();

Console.Write("7. Monthly net income (EGP): ");
string monthlyNetIncomeInput = (Console.ReadLine() ?? "").Trim();

Console.Write("8. Monthly living expenses (EGP): ");
string monthlyLivingExpensesInput = (Console.ReadLine() ?? "").Trim();

Console.Write("9. Existing monthly debt payments (EGP): ");
string existingMonthlyDebtInput = (Console.ReadLine() ?? "").Trim();

Console.Write("10. Requested financing amount (EGP): ");
string requestedAmountInput = (Console.ReadLine() ?? "").Trim();

Console.Write("11. Duration in months: ");
string durationMonthsInput = (Console.ReadLine() ?? "").Trim();

Console.Write("12. Annual interest rate (%): ");
string annualInterestRateInput = (Console.ReadLine() ?? "").Trim();

Console.WriteLine();

// Parse dates (accepting 1- or 2-digit day/month in day/month/year order) and numeric inputs safely
if (!DateTime.TryParseExact(applicationDateInput, "d/M/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime applicationDate))
{
    Console.WriteLine("Error: Application date must be in DD/MM/YYYY format.");
    return;
}

if (!DateTime.TryParseExact(dateOfBirthInput, "d/M/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dateOfBirth))
{
    Console.WriteLine("Error: Date of birth must be in DD/MM/YYYY format.");
    return;
}

if (!DateTime.TryParseExact(employmentStartDateInput, "d/M/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime employmentStartDate))
{
    Console.WriteLine("Error: Employment start date must be in DD/MM/YYYY format.");
    return;
}

if (!decimal.TryParse(monthlyNetIncomeInput, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal monthlyNetIncome))
{
    Console.WriteLine("Error: Monthly net income must be a valid number.");
    return;
}

if (!decimal.TryParse(monthlyLivingExpensesInput, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal monthlyLivingExpenses))
{
    Console.WriteLine("Error: Monthly living expenses must be a valid number.");
    return;
}

if (!decimal.TryParse(existingMonthlyDebtInput, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal existingMonthlyDebt))
{
    Console.WriteLine("Error: Existing monthly debt payments must be a valid number.");
    return;
}

if (!decimal.TryParse(requestedAmountInput, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal requestedAmount))
{
    Console.WriteLine("Error: Requested financing amount must be a valid number.");
    return;
}

if (!int.TryParse(durationMonthsInput, NumberStyles.Integer | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out int durationMonths))
{
    Console.WriteLine("Error: Financing duration must be a valid whole number.");
    return;
}

// Accept either plain numeric rate (e.g. 12) or percentage notation with one trailing '%' (e.g. 12%)
string normalizedRateInput = annualInterestRateInput;
if (normalizedRateInput.EndsWith('%'))
{
    normalizedRateInput = normalizedRateInput.Substring(0, normalizedRateInput.Length - 1).Trim();
}

if (!decimal.TryParse(normalizedRateInput, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal annualInterestRate))
{
    Console.WriteLine("Error: Annual interest rate must be a valid number.");
    return;
}

// Validate business input rules strictly in the order specified in the assignment; stop at the first error
bool isValidNationalId = rawNationalId.Length == 14;
if (isValidNationalId)
{
    for (int i = 0; i < rawNationalId.Length; i++)
    {
        if (rawNationalId[i] < '0' || rawNationalId[i] > '9')
        {
            isValidNationalId = false;
            break;
        }
    }
}

if (!isValidNationalId)
{
    Console.WriteLine("Error: National identification number must contain exactly 14 digits.");
    return;
}

if (dateOfBirth.Date > applicationDate.Date)
{
    Console.WriteLine("Error: Date of birth cannot be in the future.");
    return;
}

if (employmentStartDate.Date > applicationDate.Date)
{
    Console.WriteLine("Error: Employment start date cannot be in the future.");
    return;
}

if (employmentStartDate.Date < dateOfBirth.Date)
{
    Console.WriteLine("Error: Employment start date cannot be earlier than the date of birth.");
    return;
}

if (monthlyNetIncome <= 0m)
{
    Console.WriteLine("Error: Monthly net income must be greater than zero.");
    return;
}

if (monthlyLivingExpenses < 0m)
{
    Console.WriteLine("Error: Monthly living expenses cannot be negative.");
    return;
}

if (existingMonthlyDebt < 0m)
{
    Console.WriteLine("Error: Existing monthly debt payments cannot be negative.");
    return;
}

if (requestedAmount <= 0m)
{
    Console.WriteLine("Error: Requested financing amount must be greater than zero.");
    return;
}

if (durationMonths <= 0)
{
    Console.WriteLine("Error: Financing duration must be greater than zero.");
    return;
}

if (annualInterestRate < 0m)
{
    Console.WriteLine("Error: Annual interest rate cannot be negative.");
    return;
}

// Normalize customer full name without using arrays or collections
string trimmedFullName = rawFullName.Trim();
string normalizedFullName = "";
bool isStartOfWord = true;

for (int i = 0; i < trimmedFullName.Length; i++)
{
    char currentChar = trimmedFullName[i];
    if (char.IsWhiteSpace(currentChar))
    {
        if (!isStartOfWord)
        {
            normalizedFullName += ' ';
            isStartOfWord = true;
        }
    }
    else
    {
        normalizedFullName += isStartOfWord
            ? char.ToUpperInvariant(currentChar)
            : char.ToLowerInvariant(currentChar);
        isStartOfWord = false;
    }
}

// Normalize email and extract provider without using arrays
string normalizedEmail = rawEmail.Trim().ToLowerInvariant();
int atSymbolIndex = normalizedEmail.IndexOf('@');
string emailProvider = (atSymbolIndex >= 0 && atSymbolIndex < normalizedEmail.Length - 1)
    ? normalizedEmail.Substring(atSymbolIndex + 1)
    : "N/A";

// never print full National ID and build customer reference
string nationalIdLastFour = rawNationalId.Substring(rawNationalId.Length - 4);
string maskedNationalId = "**********" + nationalIdLastFour;
string customerReference = $"LN-{applicationDate.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}-{nationalIdLastFour}";

int customerAgeYears = applicationDate.Year - dateOfBirth.Year;
if (applicationDate.Month < dateOfBirth.Month ||
    (applicationDate.Month == dateOfBirth.Month && applicationDate.Day < dateOfBirth.Day))
{
    customerAgeYears--;
}

int employmentDurationMonths = ((applicationDate.Year - employmentStartDate.Year) * 12) +
    (applicationDate.Month - employmentStartDate.Month);
if (applicationDate.Day < employmentStartDate.Day)
{
    employmentDurationMonths--;
}

// 2.3 Financing Plans Calculation
decimal annualRateDecimal = annualInterestRate / 100m;
decimal monthlyRate = annualRateDecimal / 12m;

decimal flatTotalInterest = Math.Round(requestedAmount * annualRateDecimal * durationMonths / 12m, 2, MidpointRounding.AwayFromZero);
decimal flatTotalRepayment = requestedAmount + flatTotalInterest;
decimal flatMonthlyInstallment = Math.Round(flatTotalRepayment / durationMonths, 2, MidpointRounding.AwayFromZero);


decimal reducingMonthlyInstallment;
if (annualInterestRate == 0m)
{
    reducingMonthlyInstallment = Math.Round(requestedAmount / durationMonths, 2, MidpointRounding.AwayFromZero);
}
else
{
    decimal onePlusMonthlyRate = 1m + monthlyRate;
    
    decimal discountFactor = 1m;
    for (int i = 0; i < durationMonths; i++)
    {
        discountFactor /= onePlusMonthlyRate;
    }

    decimal rawReducingInstallment = requestedAmount * monthlyRate / (1m - discountFactor);
    reducingMonthlyInstallment = Math.Round(rawReducingInstallment, 2, MidpointRounding.AwayFromZero);
}


decimal calculationBalance = requestedAmount;
decimal reducingTotalInterest = 0m;
decimal reducingTotalRepayment = 0m;

for (int month = 1; month <= durationMonths; month++)
{
    decimal monthInterest = Math.Round(calculationBalance * monthlyRate, 2, MidpointRounding.AwayFromZero);
    decimal monthPayment;
    decimal monthPrincipal;

    if (month == durationMonths)
    {
        monthPrincipal = calculationBalance;
        monthPayment = calculationBalance + monthInterest;
        calculationBalance = 0m;
    }
    else
    {
        monthPayment = reducingMonthlyInstallment;
        monthPrincipal = monthPayment - monthInterest;
        calculationBalance -= monthPrincipal;
    }

    reducingTotalInterest += monthInterest;
    reducingTotalRepayment += monthPayment;
}

decimal installmentDifference = Math.Abs(flatMonthlyInstallment - reducingMonthlyInstallment);
decimal interestDifference = Math.Abs(flatTotalInterest - reducingTotalInterest);
decimal repaymentDifference = Math.Abs(flatTotalRepayment - reducingTotalRepayment);

string lowerTotalCostPlan;
if (reducingTotalRepayment < flatTotalRepayment)
{
    lowerTotalCostPlan = "Reducing Balance";
}
else if (flatTotalRepayment < reducingTotalRepayment)
{
    lowerTotalCostPlan = "Flat Interest";
}
else
{
    lowerTotalCostPlan = "Both plans cost the same";
}


decimal disposableIncomeBefore = monthlyNetIncome - monthlyLivingExpenses - existingMonthlyDebt;
decimal exactCurrentDti = (existingMonthlyDebt / monthlyNetIncome) * 100m;
decimal totalMonthlyDebtAfter = existingMonthlyDebt + reducingMonthlyInstallment;
decimal exactUpdatedDti = (totalMonthlyDebtAfter / monthlyNetIncome) * 100m;
decimal remainingMonthlyIncome = monthlyNetIncome - monthlyLivingExpenses - totalMonthlyDebtAfter;

decimal displayedCurrentDti = Math.Round(exactCurrentDti, 2, MidpointRounding.AwayFromZero);
decimal displayedUpdatedDti = Math.Round(exactUpdatedDti, 2, MidpointRounding.AwayFromZero);


bool failedAgePolicy = customerAgeYears < 21 || customerAgeYears > 60;
bool failedIncomePolicy = monthlyNetIncome < 5000m;
bool failedEmploymentPolicy = employmentDurationMonths < 6;
bool failedDurationPolicy = durationMonths < 6 || durationMonths > 60;
bool failedAmountPolicy = requestedAmount > 500000m;

bool failedDtiPolicy = exactUpdatedDti > 40m;
bool failedRemainingIncomePolicy = remainingMonthlyIncome < 2000m;

bool isApproved = !failedAgePolicy
    && !failedIncomePolicy
    && !failedEmploymentPolicy
    && !failedDurationPolicy
    && !failedAmountPolicy
    && !failedDtiPolicy
    && !failedRemainingIncomePolicy;

string riskClassification;
if (exactUpdatedDti <= 20m)
{
    riskClassification = "Low Risk";
}
else if (exactUpdatedDti <= 30m)
{
    riskClassification = "Medium Risk";
}
else if (exactUpdatedDti <= 40m)
{
    riskClassification = "High Risk";
}
else
{
    riskClassification = "Unacceptable Risk";
}

// 2.6 Final Financing Report
const string heavySeparator = "==============================================================================================";
const string lightSeparator = "----------------------------------------------------------------------------------------------";

Console.WriteLine();
Console.WriteLine(heavySeparator);
Console.WriteLine("                       SMART LOAN MANAGEMENT SYSTEM - FINANCING REPORT");
Console.WriteLine(heavySeparator);
Console.WriteLine($"{"Customer Reference",-36}: {customerReference}");
Console.WriteLine($"{"Application Date",-36}: {applicationDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)}");

Console.WriteLine(lightSeparator);
Console.WriteLine("CUSTOMER PROFILE");
Console.WriteLine($"{"Full Name",-36}: {normalizedFullName}");
Console.WriteLine($"{"National ID",-36}: {maskedNationalId}");
Console.WriteLine($"{"Email",-36}: {normalizedEmail}");
Console.WriteLine($"{"Email Provider",-36}: {emailProvider}");
Console.WriteLine($"{"Date of Birth",-36}: {dateOfBirth.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)}");
Console.WriteLine($"{"Age",-36}: {customerAgeYears} years");
Console.WriteLine($"{"Employment Start Date",-36}: {employmentStartDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)}");
Console.WriteLine($"{"Employment Duration",-36}: {employmentDurationMonths} months");

Console.WriteLine(lightSeparator);
Console.WriteLine("REQUESTED FINANCING");
Console.WriteLine($"{"Financing Amount",-36}: {requestedAmount.ToString("N2", CultureInfo.InvariantCulture)} EGP");
Console.WriteLine($"{"Financing Duration",-36}: {durationMonths} months");
Console.WriteLine($"{"Annual Interest Rate",-36}: {Math.Round(annualInterestRate, 2, MidpointRounding.AwayFromZero).ToString("N2", CultureInfo.InvariantCulture)}%");

Console.WriteLine(lightSeparator);
Console.WriteLine("FINANCIAL POSITION");
Console.WriteLine($"{"Monthly Net Income",-36}: {monthlyNetIncome.ToString("N2", CultureInfo.InvariantCulture)} EGP");
Console.WriteLine($"{"Monthly Living Expenses",-36}: {monthlyLivingExpenses.ToString("N2", CultureInfo.InvariantCulture)} EGP");
Console.WriteLine($"{"Existing Monthly Debt Payments",-36}: {existingMonthlyDebt.ToString("N2", CultureInfo.InvariantCulture)} EGP");
Console.WriteLine($"{"Disposable Income Before Financing",-36}: {disposableIncomeBefore.ToString("N2", CultureInfo.InvariantCulture)} EGP");
Console.WriteLine($"{"Current Debt-to-Income Ratio",-36}: {displayedCurrentDti.ToString("N2", CultureInfo.InvariantCulture)}%");
Console.WriteLine($"{"Total Monthly Debt After Financing",-36}: {totalMonthlyDebtAfter.ToString("N2", CultureInfo.InvariantCulture)} EGP");
Console.WriteLine($"{"Updated Debt-to-Income Ratio",-36}: {displayedUpdatedDti.ToString("N2", CultureInfo.InvariantCulture)}%");
Console.WriteLine($"{"Remaining Monthly Income",-36}: {remainingMonthlyIncome.ToString("N2", CultureInfo.InvariantCulture)} EGP");

Console.WriteLine(lightSeparator);
Console.WriteLine("FINANCING PLANS COMPARISON");
Console.WriteLine($"{"EGP",-24} {"Flat Interest",16} {"Reducing Balance",20} {"Difference",16}");
Console.WriteLine($"{"Monthly Installment",-24} {flatMonthlyInstallment.ToString("N2", CultureInfo.InvariantCulture),16} {reducingMonthlyInstallment.ToString("N2", CultureInfo.InvariantCulture),20} {installmentDifference.ToString("N2", CultureInfo.InvariantCulture),16}");
Console.WriteLine($"{"Total Interest",-24} {flatTotalInterest.ToString("N2", CultureInfo.InvariantCulture),16} {reducingTotalInterest.ToString("N2", CultureInfo.InvariantCulture),20} {interestDifference.ToString("N2", CultureInfo.InvariantCulture),16}");
Console.WriteLine($"{"Total Repayment",-24} {flatTotalRepayment.ToString("N2", CultureInfo.InvariantCulture),16} {reducingTotalRepayment.ToString("N2", CultureInfo.InvariantCulture),20} {repaymentDifference.ToString("N2", CultureInfo.InvariantCulture),16}");
Console.WriteLine();
Console.WriteLine($"{"Lower Total Cost",-36}: {lowerTotalCostPlan}");

Console.WriteLine(lightSeparator);
Console.WriteLine("RISK AND ELIGIBILITY");
Console.WriteLine($"{"Risk Classification",-36}: {riskClassification}");
Console.WriteLine($"{"Application Decision",-36}: {(isApproved ? "APPROVED" : "REJECTED")}");

if (isApproved)
{
    DateTime firstPaymentDate = applicationDate.AddMonths(1);
    DateTime finalPaymentDate = applicationDate.AddMonths(durationMonths);
    Console.WriteLine($"{"First Payment Date",-36}: {firstPaymentDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)}");
    Console.WriteLine($"{"Final Payment Date",-36}: {finalPaymentDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)}");


    Console.WriteLine(lightSeparator);
    Console.WriteLine("MONTHLY REPAYMENT SCHEDULE (REDUCING BALANCE, EGP)");
    Console.WriteLine($"{"No.",3}  {"Due Date",-10}  {"Opening Balance",15}  {"Payment",10}  {"Interest",10}  {"Principal",10}  {"Closing Balance",15}");

    decimal scheduleBalance = requestedAmount;
    for (int month = 1; month <= durationMonths; month++)
    {
        
        DateTime dueDate = applicationDate.AddMonths(month);
        decimal openingBalance = scheduleBalance;
        decimal interest = Math.Round(openingBalance * monthlyRate, 2, MidpointRounding.AwayFromZero);
        decimal payment;
        decimal principal;

        if (month == durationMonths)
        {
            principal = openingBalance;
            payment = openingBalance + interest;
            scheduleBalance = 0m;
        }
        else
        {
            payment = reducingMonthlyInstallment;
            principal = payment - interest;
            scheduleBalance = openingBalance - principal;
        }

        Console.WriteLine(
            $"{month,3}  {dueDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),-10}  " +
            $"{openingBalance.ToString("N2", CultureInfo.InvariantCulture),15}  " +
            $"{payment.ToString("N2", CultureInfo.InvariantCulture),10}  " +
            $"{interest.ToString("N2", CultureInfo.InvariantCulture),10}  " +
            $"{principal.ToString("N2", CultureInfo.InvariantCulture),10}  " +
            $"{scheduleBalance.ToString("N2", CultureInfo.InvariantCulture),15}");
    }
}
else
{
    Console.WriteLine();
    Console.WriteLine("REJECTION REASONS:");
    if (failedAgePolicy)
    {
        Console.WriteLine("- Customer age must be between 21 and 60 years.");
    }
    if (failedIncomePolicy)
    {
        Console.WriteLine("- Monthly net income must be at least 5,000.00 EGP.");
    }
    if (failedEmploymentPolicy)
    {
        Console.WriteLine("- Employment duration must be at least 6 completed months.");
    }
    if (failedDurationPolicy)
    {
        Console.WriteLine("- Financing duration must be between 6 and 60 months.");
    }
    if (failedAmountPolicy)
    {
        Console.WriteLine("- Requested financing amount must not exceed 500,000.00 EGP.");
    }
    if (failedDtiPolicy)
    {
        Console.WriteLine("- Updated debt-to-income ratio must not exceed 40.00%.");
    }
    if (failedRemainingIncomePolicy)
    {
        Console.WriteLine("- Remaining monthly income must be at least 2,000.00 EGP.");
    }
}

Console.WriteLine(heavySeparator);
