// Lesson 1: Variables and types
// Run with: dotnet run --project lessons/01-variables-and-types/code

// Explicit types: you state what kind of value each variable holds.
string name = "Ada";
int age = 25;
double height = 1.72;
bool isLearning = true;
char initial = 'A';

Console.WriteLine($"Name: {name}");
Console.WriteLine($"Age: {age}");
Console.WriteLine($"Height: {height} m");
Console.WriteLine($"Learning C#: {isLearning}");
Console.WriteLine($"Initial: {initial}");

// Implicit types: the compiler infers the type from the value.
var city = "Kano";   // inferred as string
var year = 2026;     // inferred as int

Console.WriteLine($"{city} in {year}");

// Constants: values that cannot change after they are set.
const double TaxRate = 0.075;
double price = 200;
double total = price + price * TaxRate;

Console.WriteLine($"Total with tax: {total}");