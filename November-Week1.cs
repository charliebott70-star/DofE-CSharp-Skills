// Exercise 1, print

Console.WriteLine("Hello, World!");

/* Console.writeLine("Hello, World!")
  Here I didnt add a semicolon and didnt capitalise W in 'write' */

// Exercise 2, variables

string name;
name = "Charlie";
Console.WriteLine(name);

int age = 14;
Console.WriteLine(age);

/* errorVar = "error";
Console.WriteLine(errorVar):
Here I purposefully didnt declare a variable type. */

// Exercise 3, Basic calculator 

Console.WriteLine("Input the price of the item");
decimal price = Convert.ToDecimal(Console.ReadLine());

Console.WriteLine("Input the quantity of the item");
int quantity = Convert.ToInt32(Console.ReadLine());

decimal total = price * quantity;
Console.WriteLine("Total cost: " + total);