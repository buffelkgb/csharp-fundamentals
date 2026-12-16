using System.Globalization;

// Personal Finance calculator
// Week 1 - day 5


Console.WriteLine("========================================");
Console.WriteLine("      PERSONAL FINANCE CALCULATOR       ");
Console.WriteLine("========================================");
Console.WriteLine();

decimal monthlyIncome = ReadMoney("Enter your monthly income (R): ", allowZero:false);

decimal monthlyExpenses = ReadMoney("Enter your monthly expenses (R): ", allowZero:true);

decimal savingsTarget = ReadMoney("Enter your monthly savings target (R):", allowZero:true);


// Perfrom financial calculations.
decimal remainingBalance = monthlyIncome - monthlyExpenses;

decimal savingsRate = (remainingBalance / monthlyIncome) * 100m;

bool isWithinBudget =  monthlyExpenses <= monthlyIncome;

bool canReachSavingsTarget = remainingBalance >= savingsTarget;

decimal annualIncome = monthlyIncome * 12m;


// Display the financial report
DisplayFinancialReport
(
    monthlyIncome,
    monthlyExpenses,
    savingsTarget,
    remainingBalance,
    savingsRate,
    isWithinBudget,
    canReachSavingsTarget
);


// Reads and validates a monetary amount
static decimal ReadMoney(string prompt, bool allowZero)
{
    while(true)
    {
        Console.Write(prompt);

        string? input = Console.ReadLine();

        bool isValidNumber = decimal.TryParse
        (
            input,
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out decimal amount
        );

        if(isValidNumber && amount >= 0 &&(allowZero || amount > 0))
        {
            return amount;
        }

        Console.WriteLine("Invalid amount. Enter a valid non-negative number using a dot for decimals.");

        if(!allowZero)
        {
            Console.WriteLine("This amount must be greater than zero.");
        }
    }   
}

// Display the financial report
static void DisplayFinancialReport
(
    decimal income,
    decimal expenses,
    decimal savingsTarget,
    decimal balance,
    decimal savingsRate,
    bool isWithinBudget,
    bool canReachSavingsTarget
)
{
    CultureInfo southAfricanCulture = CultureInfo.GetCultureInfo("en-ZA");

    Console.WriteLine();
    Console.WriteLine("========================================");
    Console.WriteLine("            FINANCIAL REPORT            ");
    Console.WriteLine("========================================");
    Console.WriteLine();

    Console.WriteLine($"Monthly Income: R{income.ToString("N2", southAfricanCulture)}");

    Console.WriteLine($"Monthly Expenses: R{expenses.ToString("N2", southAfricanCulture)}");

    Console.WriteLine($"Savings Target: R{savingsTarget.ToString("N2", southAfricanCulture)}");

    Console.WriteLine($"Remaining Balance: R{balance.ToString("N2", southAfricanCulture)}");

    Console.WriteLine($"Potential Savings Rate: {savingsRate:N2}%");

    Console.WriteLine($"Within Budget: {(isWithinBudget ? "Yes" : "No")}");

    Console.WriteLine($"Savings Target Achievable: {(canReachSavingsTarget ? "Yes" : "No")}");

    if(balance < 0)
    {
        Console.WriteLine("Warning: Your expenses exceed your income.");
    }

    else if(balance == 0)
    {
        Console.WriteLine("You have used your entire monthly income.");
    }

    else
    {
        Console.WriteLine("You have money remaining after expenses.");
    }

    Console.WriteLine();
    Console.WriteLine("Thank you for using the calculator!");
}