// See https://aka.ms/new-console-template for more information
Console.WriteLine("Enter Your Name");
string name = Console.ReadLine();
Console.WriteLine("Enter Your Surname");
string surname = Console.ReadLine();
Console.WriteLine("Enter your year of birthday");
DateOnly time = DateOnly.Parse(Console.ReadLine());
int age = DateOnly.FromDateTime(DateTime.Now).Year - time.Year;
string Message = $"Your full name is {name} {surname} and you are {age} years old.";
Console.WriteLine(Message);