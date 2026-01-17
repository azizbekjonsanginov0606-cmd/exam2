using task;

Car car = new Car("BMW", 2010, 150000);
car.ShowInfo();
// -> Марка: BMW, Год: 2010, Пробег: 150000
Console.WriteLine("-> "+car.IsOld());
// -> True