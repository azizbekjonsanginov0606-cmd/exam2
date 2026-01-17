namespace task5;

public class  Rectangle
{
    private int _shirina;
    private int _visota;


    public Rectangle(int shirina , int visota)
    {
        _shirina=shirina;
        _visota=visota;
    }
    public int GetArea()
    {
        return 5*5;
    }
    public bool IsSquare()
    {
        if (_shirina*_visota== GetArea())
        return true;
        else
        return false;
    }
}
