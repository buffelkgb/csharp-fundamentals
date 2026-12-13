// Developer Profile Console Application
// Week 1 - Day 4

DisplayWelcome();

string developerName = ReadRequiredText("Enter Your name: ");
string careerGoal = ReadRequiredText("Enter your career goal: ");
string developerLocation = ReadRequiredText("Enter your location:");

int dailyStudyHours = ReadStudyHours();

int weeklyStudyHours = CalculateWeeklyHours(dailyStudyHours);

int yearsOfProgramming = ReadYearsOfProgramming();

int monthlyStudyHours = CalculateMonthlyHours(dailyStudyHours);

DisplayProfile(
    developerName,
    careerGoal,
    dailyStudyHours,
    weeklyStudyHours,
    developerLocation,
    yearsOfProgramming,
    monthlyStudyHours
);

// Displays the application welcome screen
static void DisplayWelcome()
{
    Console.WriteLine("==========================================================");
    Console.WriteLine("     DEVELOPER PROFILE APPLICATION");
    Console.WriteLine("==========================================================");
    Console.WriteLine("     Application version 1");
    Console.WriteLine("==========================================================");
    Console.WriteLine("A Console Application that collects developer infromation");
    Console.WriteLine("==========================================================");
    Console.WriteLine($"Application date: {DateTime.Now:yyyy-MM-dd}");


}

// Reads text and prevents the user from submitting an empty value
static string ReadRequiredText(string prompt)
{
    while (true)
    {
        Console.Write(prompt);

        string? input = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(input))
        {
            return input.Trim();
        }

        Console.WriteLine("Input cannot be empty. Please try again.");
    }
}

//Reads and validates the number of daily study hours
static int ReadStudyHours()
{
    while(true)
    {
        Console.Write("How many hours do you intend to study per day? ");

        string? input = Console.ReadLine();

        if(int.TryParse(input, out int hours) &&
           hours >= 1 &&
           hours <= 24)

        {
            return hours;
        }
        Console.WriteLine("Invalid input. Enter a whole number between 1 and 24.");

    }
}

// calculates the total study hours dor seven days.
static int CalculateWeeklyHours(int dailyHours)
{
    return dailyHours * 7;
}

// calculates the total study hours for the month.
static int CalculateMonthlyHours(int dailyHours)
{
    return dailyHours * 30;
}

//Reads and validates years of programming
static int ReadYearsOfProgramming()
{
    while(true)
    {
        Console.Write("Enter years of programming: ");

        string? input = Console.ReadLine();

        if(int.TryParse(input, out int years) &&
           years >= 0)

        {
            return years;
        }
        Console.WriteLine("Invalid input. Enter a whole number from 0");

    }
}

// Displays the completed developer profile.
static void DisplayProfile(
    string name,
    string goal,
    int dailyHours,
    int weeklyHours,
    string developerLoc,
    int yearsOfprog,
    int monthlyStudyHours
)
{
    Console.WriteLine();
    Console.WriteLine("========================================");
    Console.WriteLine("          DEVELOPER PROFILE");
    Console.WriteLine("========================================");
    Console.WriteLine();

    Console.WriteLine($"Name: {name}");
    Console.WriteLine($"Career Goal: {goal}");
    Console.WriteLine($"Daily Study Hours: {dailyHours}");
    Console.WriteLine($"Weekly Study Hours: {weeklyHours}");
    Console.WriteLine($"Monthly Study Hours: {monthlyStudyHours}");
    Console.WriteLine($"Developer Location: {developerLoc}");
    Console.WriteLine($"Years of programming: {yearsOfprog}");

    Console.WriteLine();
    Console.WriteLine("Thank you for using this application");

}