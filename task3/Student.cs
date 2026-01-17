namespace task3;

public class Student
{
    private string _mane = string.Empty;
    private int _age=18;
    public Student(string mane)
    {
        _mane = mane;
    }
    public Student(string mane, int age)
    {
        _mane = mane;
        _age = age;
    }
    public bool IsAdult()
    {
        if (_age >= 18)
        return true;
        else
        return false;
    }
}
