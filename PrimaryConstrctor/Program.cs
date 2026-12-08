

class ClassicConstrctorClass
{
   public int x = 0;
   public int y = 0;  
    public ClassicConstrctorClass(int xx, int yy)
    {
        x = xx;
        y = yy;  
    }
}

class PrimaryConstructorClass(int xx, int yy)
{
    internal int x = xx;
    internal int y = yy; 


  internal void Display()
    {
        Console.WriteLine($"xx Value is {xx} && yy value is {yy}");
    }
}

class MainClass
{
    static void Main(string[] args)
    {
        //ClassicConstrctorClass classicConstrctor = new(2, 4);

        PrimaryConstructorClass primaryConstructor = new(2, 5);

        Console.WriteLine($"{primaryConstructor.x} && {primaryConstructor.y}");
    }
}