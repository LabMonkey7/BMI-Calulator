// See https://aka.ms/new-console-template for more information
using System.Runtime.CompilerServices;


Console.WriteLine("What is your weight?");
string EnterWeight = Console.ReadLine();
double Weight = double.Parse(EnterWeight);
Console.WriteLine("What is your height?");
string EnterHeight = Console.ReadLine();
double Height = double.Parse(EnterHeight);
double bmi = Weight / (Height * Height);
Console.WriteLine($"Your BMI is {bmi}");