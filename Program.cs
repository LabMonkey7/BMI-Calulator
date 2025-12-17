// See https://aka.ms/new-console-template for more information
using System.Runtime.CompilerServices;


Console.WriteLine("Input item you would like to buy:");
string PurchasedItem = Console.ReadLine();
Console.WriteLine("Input the quantity:");
string QuantityInput = Console.ReadLine();
int QuantityItem = int.Parse(QuantityInput);
Console.WriteLine("Input Unit Price of the item:");
decimal UnitPrice = decimal.Parse(Console.ReadLine());
decimal TotalCost = UnitPrice * QuantityItem;
Console.WriteLine($"Your total for {QuantityItem} {PurchasedItem} is {TotalCost}");

Console.WriteLine("How many pizza slices?");
string PizzaSliceInput = Console.ReadLine();
int PizzaSliceTotal = int.Parse(PizzaSliceInput);
Console.WriteLine("How many people want pizza?");
string PeopleInput = Console.ReadLine();
int PeopleTotal = int.Parse(PeopleInput);
int PerPerson = PizzaSliceTotal / PeopleTotal;
int Leftover = PizzaSliceTotal % PeopleTotal;
Console.WriteLine($"Each person will get {PerPerson} slices of pizza. There will be {Leftover} leftover for the host");

Console.WriteLine("What is your Math score?");
string MathScoreInput = Console.ReadLine();
int MathScore = int.Parse(MathScoreInput);
Console.WriteLine("What is your Physics score?");
string PhysicsScoreInput = Console.ReadLine();
int PhysicsScore = int.Parse(PhysicsScoreInput);
Console.WriteLine("What is your English score?");
string EnglishScoreInput = Console.ReadLine();
int EnglishScore = int.Parse(EnglishScoreInput);
int TotalScore = MathScore + PhysicsScore + EnglishScore;
double AverageScore = (double) TotalScore / 3; 
Console.WriteLine($"Your average score is {AverageScore}");

Console.WriteLine("What is the radius of the tank?");
double Radius = double.Parse(Console.ReadLine());
Console.WriteLine("What is the height of the tank?");
double Height = double.Parse(Console.ReadLine());
double Volume = Math.PI * Radius * Radius * Height; 
Console.WriteLine($"The radius of the cylinder is {Volume}");

Console.WriteLine("Enter Player X (x1):");
double x1 = double.Parse(Console.ReadLine());
Console.WriteLine("Enter Player Y (y1):");
double y1 = double.Parse(Console.ReadLine());
Console.WriteLine("Enter Enemy X (x2):");
double x2 = double.Parse(Console.ReadLine());
Console.WriteLine("Enter Enemy Y (y2):");
double y2 = double.Parse(Console.ReadLine());
double deltaX = x2 - x1;
double deltaY = y2 - y1;
double distanceSquared =
    Math.Pow(deltaX, 2) + Math.Pow(deltaY, 2);
double distance = Math.Sqrt(distanceSquared);
Console.WriteLine($"The distance between the player and the enemy is {distance:F2}");