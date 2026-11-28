// Exercise 1, Else If practice

Console.Write("Enter score (0-100):");
string? scoreText = Console.ReadLine();

if (double.TryParse(scoreText, out double score) && score >= 0 && score <= 100)
{
    if (score >= 90)
        Console.WriteLine("Mastering");
    else if (score >= 70)
        Console.WriteLine("Secure");
    else if (score >= 30)
        Console.WriteLine("Developing");
    else
        Console.WriteLine("Emerging");
}
else
{
    Console.WriteLine("Enter a number between 0 and 100");
}
/* if (score >= 0 || score <= 100)
   I used || instead of &&, which lets numbers outside 0-100 pass the check (|| works as an OR operator so it only checks if at least one condition is met) */




// Exercise 2, Booleans and ! operator

bool hasPass = true;
bool isBanned = false;

if (hasPass && !isBanned)
{
    Console.WriteLine("Access Granted");
}




// Exercise 3, Basic switch with user input

Console.Write("Pick an option (A or B): ");
string choice = (Console.ReadLine() ?? "");

switch (choice)
{
    case "A":
        Console.WriteLine("Option A selected");
        break;
    case "B":
        Console.WriteLine("Option B selected");
        break;
    default:
        Console.WriteLine("Unknown option");
        break;
}
