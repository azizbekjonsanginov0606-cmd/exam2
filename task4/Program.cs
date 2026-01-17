// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
using task4;

Book b = new Book("Война и мир", "Толстой", 1869);
Console.WriteLine(b.ToString());
// -> Название: Война и мир, Автор: Толстой, Год: 1869
Console.WriteLine(b.IsClassic());
// -> True