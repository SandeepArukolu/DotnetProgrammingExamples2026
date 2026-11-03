

using System.Text;

class TestClass
{
    private  string? Name {  get; set; }
    static void Main(string[] args)
    {
        #region Q3 String && StringBuilder

        string fullName = "Sandeep";

        fullName += $"{' '}Arulolu";

        Console.WriteLine($"From StringBuilder {fullName}");

        StringBuilder sb = new StringBuilder();

        string firstName = "Sandeep";
        string lastName = "Arukolu";

        sb.Append(firstName);
        sb.Append(' ');
        sb.Append(lastName);
        Console.WriteLine( $"From StringBuilder {sb.ToString()}");
        #endregion

        #region Q4 Ref Struct
        Span<int> numbers = stackalloc int[5];

        numbers[0] = 10;
        numbers[1] = 20;
        #endregion


        TestClass? customer = null;
        string? name = customer?.Name;


        #region Q5 Foreach loop compile to under the hood

        List<int> numbersList = new List<int> { 1, 2, 3 };

        foreach (int number in numbers) { }

        List<int>.Enumerator enumerator = numbersList.GetEnumerator();

        try
        {
            while (enumerator.MoveNext())
            {
                int item = enumerator.Current;
                Console.WriteLine(item);
            }
        }
        finally
        {
            enumerator.Dispose();
        }

        #endregion

    }
}