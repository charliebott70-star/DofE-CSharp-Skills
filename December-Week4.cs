// Exercise 1, while loop with TryParse

decimal price;

while (true)
{
    Console.Write("Enter a valid price: ");
    string? priceInput = Console.ReadLine();

    if (decimal.TryParse(priceInput, out price) && price >= 0)
    {
        break;
    }

    Console.WriteLine("Invalid input. Try again.");
}

Console.WriteLine($"Accepted price: £{price:F2}");




// Exercise 2, while loop with multiple conditions

int peopleCount = 0;
bool isValid = false;

while (!isValid)
{
    Console.Write("Enter number of people (at least 1): ");
    string? peopleInput = Console.ReadLine();

    if (int.TryParse(peopleInput, out int parsedPeople) && parsedPeople > 0)
    {
        peopleCount = parsedPeople;
        isValid = true;
    }
    else
    {
        Console.WriteLine("Please enter a whole number greater than 0.");
    }
}

Console.WriteLine($"People count set to: {peopleCount}");

/* while (!isValid)
{
    Console.Write("Enter number of people: ");
    string? peopleInput = Console.ReadLine();
    int.TryParse(peopleInput, out int parsedPeople);
    // Here i didnt to update 'isValid = true' when valid, causing an infinite loop.
} */




// Exercise 3, Upgrading Week 2 Bill Splitter with while loops

decimal billTotal;
while (true)
{
    Console.Write("Enter the bill total: ");
    string? billInput = Console.ReadLine();

    if (decimal.TryParse(billInput, out billTotal) && billTotal >= 0)
    {
        break;
    }

    Console.WriteLine("Invalid bill! Please enter a number 0 or higher.");
}

int peopleNum;
while (true)
{
    Console.Write("Enter the number of people: ");
    string? peopleInput = Console.ReadLine();

    if (int.TryParse(peopleInput, out peopleNum) && peopleCount > 0)
    {
        break;
    }

    Console.WriteLine("Invalid people count! Please enter a whole number greater than 0.");
}

decimal tipPercent;
while (true)
{
    Console.Write("Enter the tip percentage (e.g. 10 or 15): ");
    string? tipInput = Console.ReadLine();

    if (decimal.TryParse(tipInput, out tipPercent) && tipPercent >= 0)
    {
        break;
    }

    Console.WriteLine("Invalid tip! Please enter a number 0 or higher.");
}

decimal tipAmount = billTotal * (tipPercent / 100m);
decimal grandTotal = billTotal + tipAmount;
decimal perPerson = grandTotal / peopleCount;

Console.WriteLine($"Subtotal: £{billTotal:F2}");
Console.WriteLine($"Tip ({tipPercent}%): £{tipAmount:F2}");
Console.WriteLine($"Grand Total: £{grandTotal:F2}");
Console.WriteLine($"Per Person: £{perPerson:F2}");