
Console.WriteLine("====================================");
Console.WriteLine("     MY SOFTWARE ENGINEERING JOURNEY");
Console.WriteLine("====================================");

Console.WriteLine();

Console.Write("Enter your name: ");
string? name = Console.ReadLine();

if (string.IsNullOrWhiteSpace(name))
{
    name = "Future Software Engineer";
}

Console.Write("Enter your career goal: ");
string? careerGoal = Console.ReadLine();

if (string.IsNullOrWhiteSpace(careerGoal))
{
    careerGoal = "Junior C# Software Engineer";
}

Console.Write("How many hours will you study daily? ");
string? studyHours = Console.ReadLine();

Console.WriteLine();
Console.WriteLine("========== MY PROFILE ==========");

Console.WriteLine($"Name: {name}");
Console.WriteLine($"Career Goal: {careerGoal}");
Console.WriteLine($"Daily Study Commitment: {studyHours} hours");

Console.WriteLine();
Console.WriteLine("My journey starts today!");
Console.WriteLine("I am building my professional C# portfolio.");
Console.WriteLine("====================================");
