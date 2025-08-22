// See https://aka.ms/new-console-template for more information
Console.Write("Enter age: ");
var ageText = Console.ReadLine();
if (!int.TryParse(ageText, out var age))
{
    Console.WriteLine("Please enter a whole number for age.");
}

Console.Write("Enter GPA: ");
var GPAText = Console.ReadLine();
if (!double.TryParse(GPAText, out var gpa))
{
    Console.WriteLine("Please enter a number for GPA.");
}

Console.Write("Enter Enrollment true/false: ");
var EnrollmentText = Console.ReadLine();
if (!bool.TryParse(EnrollmentText, out var Enrollment))
{
    Console.WriteLine("Please enter a whole number for age.");
}

Console.WriteLine($"Student(age: {age}, gpa: {gpa}, enrolled: {Enrollment})");

