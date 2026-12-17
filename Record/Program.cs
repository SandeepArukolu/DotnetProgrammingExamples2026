
//class Example

class Program
{

    public class ClassEmployee
    {
        public string? Name { get; set; }
    }

    public record RecordEmployee
    {
        public string? Name { set; get; }
    }


    //static void Main(string[] args)
    //{
    //    ClassEmployee employee1 = new ClassEmployee()
    //    {
    //        Name = "Sandeep"
    //    };

    //    ClassEmployee employee2 = new ClassEmployee()
    //    {
    //        Name = "Sandeep"
    //    };

    //    RecordEmployee employeeR1 = new RecordEmployee()
    //    {
    //        Name = "Kiran"
    //    };

    //    RecordEmployee employeeR2 = new RecordEmployee()
    //    {
    //        Name = "Kiran"  //KiraN not work false 
    //    };

    //    if (employee1 != employee2)
    //    {
    //        Console.WriteLine($"The result of  ClassEmployee is:{false}");
    //    }
    //     if(employeeR1 == employeeR2)
    //    {
    //        Console.WriteLine($"The result of  RecordEmployee is:{true}");
    //    }
    //}

    #region Q)15 example

    //public record struct RStrct(int x, int y)
    //{
    //    static void Main(string[] args)
    //    {
    //        RStrct rStrct = new RStrct(10, 15);
    //        RStrct strct = rStrct;

    //        strct.y = 60;

    //        Console.WriteLine($"the x value is {strct.x}");
    //        Console.WriteLine($"the y value is {strct.y}");
    //    }
    //}

    public record class RClass(int x, int y)
    {
        static void Main(string[] args)
        {
            RClass rclass = new RClass(10, 15);
            RClass Rcls = rclass;

            Rcls = rclass with { y = 60 };

            Console.WriteLine($"the x value is {Rcls.x}");
            Console.WriteLine($"the y value is {Rcls.y}");
        }
    }


    #endregion
}