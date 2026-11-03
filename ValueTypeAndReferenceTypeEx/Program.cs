

class Test
{
    private string? Name {  get; set; }
    static void Main(string[] args)
    {
        string val1 = "ChildCat";
        string val2 = val1;
        val2 = "CatMom";

        Console.WriteLine ($"val1 id {val1} && val2 is {val2}");

        Test test = new Test()
        {
            Name = "Sandeep"
        };

        Test test1 = test;
        test1.Name = "Anil";

        Console.WriteLine($"test name is {test.Name} && test1 name is {test1.Name}");

    }
}