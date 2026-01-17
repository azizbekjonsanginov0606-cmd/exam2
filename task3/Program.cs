// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
using task3;
Student s1 = new Student("Ali");
Console.WriteLine(s1.IsAdult());
// -> True

Student s2 = new Student("Bob", 16);
Console.WriteLine(s2.IsAdult());
// -> False