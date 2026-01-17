namespace task;

public class Car
{
    private string _make = string.Empty;
    private int _age;
    private decimal _probeg;

    public Car(string make, int age, decimal probeg)
    {
        _make = make;
        _age = age;
        _probeg = probeg;
    }
    public void ShowInfo()
    {
        Console.WriteLine(" -> Марка: {_make}, Год:{_age}, Пробег: {_probeg}");
    }
    public bool IsOld()
    {
        if (2026 - _age > 10)
        return true;
        else
        return false;
    }
}
