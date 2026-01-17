// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
using task8;

PersonRecord p1 = new("Ali", 17);
Console.WriteLine(p1.IsAdult());
// -> False
PersonRecord p2 = p1 with { Age = 20 };
Console.WriteLine(p2);
// -> PersonRecord { Name = Ali, Age = 20 }