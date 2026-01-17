namespace task4;

public class Book
{
    private string _name = string.Empty;
    private string _aftor =string.Empty;
    private int _age;

    public Book(string name, string aftor, int age)
    {
        _name = name;
        _age = age;
        _aftor = aftor;
    }
    public string ShowInfo()
    {
        return $" -> Название: {_name},Афтор: {_aftor}, Год:{_age} ";
    }
    public bool IsClassic()
    {
        if (2026 - _age > 50)
        return true;
        else
        return false;
    }

}
