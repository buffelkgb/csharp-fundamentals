using System;

// Student Grade Management System
// Week 1 - Day 6

DisplayWelcome();

string studentName = ReadRequiredText("Enter student name: ");
string surname = ReadRequiredText("Enter student surname: ");

int mathematicsMark = ReadMark("Enter Mathematics mark: ");
int englishMark = ReadMark("Enter English mark: ");
int geographyMark = ReadMark("Enter Geography mark: ");

// Calculate the average
decimal averageMark = CalculateAverage
(
    mathematicsMark,
    englishMark,
    geographyMark
);

// Determine the grade and final result
string grade = CalculateGrade(averageMark);
string performance = GetPerformanceDescription(grade);
bool hasPassed = averageMark >= 50;

// Display the academic record
DisplayReport
(
    studentName,
    surname,
    mathematicsMark,
    englishMark,
    geographyMark,
    averageMark,
    grade,
    performance,
    hasPassed
);

// Displays the welcome screen.
static void DisplayWelcome()
{
    Console.WriteLine("========================================");
    Console.WriteLine("       STUDENT GRADE MANAGEMENT");
    Console.WriteLine("========================================");
    Console.WriteLine();
}

// Reads text and prevents empty input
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

        Console.WriteLine("Input cannot be empty. Try again.");
    }
}

// Reads and validates a mark between 0 and 100.
static int ReadMark(string prompt)
{
    while (true)
    {
        Console.Write(prompt);

        string? input = Console.ReadLine();

        if (int.TryParse(input, out int mark) &&
            mark >= 0 &&
            mark <= 100)
        {
            return mark;
        }

        Console.WriteLine(
            "Invalid mark. Enter a whole number between 0 and 100."
        );
    }
}

// Calculates the average of three subjects.
static decimal CalculateAverage(int first, int second, int third)
{
    return (first + second + third) / 3m;
}

// Assigns a letter grade using a switch expression.
static string CalculateGrade(decimal average)
{
    return average switch
    {
        >= 80 => "A",
        >= 70 => "B",
        >= 60 => "C",
        >= 50 => "D",
        _ => "F"
    };
}

// Returns a performance description using a switch statement.
static string GetPerformanceDescription(string grade)
{
    switch (grade)
    {
        case "A":
            return "Excellent";

        case "B":
            return "Very Good";

        case "C":
            return "Good";

        case "D":
            return "Pass";

        case "F":
            return "Needs Improvement";

        default:
            return "Unknown";
    }
}

// Displays the completed student report.
static void DisplayReport(
    string name,
    string surname,
    int mathematics,
    int english,
    int geography,
    decimal average,
    string grade,
    string performance,
    bool hasPassed)
{
    Console.WriteLine();
    Console.WriteLine("========================================");
    Console.WriteLine("           STUDENT REPORT");
    Console.WriteLine("========================================");
    Console.WriteLine();

    Console.WriteLine($"Student: {name} {surname}");
    Console.WriteLine();

    Console.WriteLine($"Mathematics: {mathematics}/100");
    Console.WriteLine($"English: {english}/100");
    Console.WriteLine($"Computer Science: {geography}/100");

    Console.WriteLine();
    Console.WriteLine($"Average: {average:F2}%");
    Console.WriteLine($"Grade: {grade}");
    Console.WriteLine($"Performance: {performance}");

    Console.WriteLine();
    Console.WriteLine($"Final Result: {(hasPassed ? "PASS" : "FAIL")}");

    if (hasPassed)
    {
        Console.WriteLine("Congratulations! You passed.");
    }
    else
    {
        Console.WriteLine("Keep practising and improving.");
    }

    Console.WriteLine();
    Console.WriteLine("========================================");
}