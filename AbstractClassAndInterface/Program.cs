
public abstract class ClassAbstract
{

    #region AbstractClass Example
    public virtual string OrganiztionName()
    {
        return "NPCI";
    }

    public abstract int CalculateSalary();
}

class Comman
{
    public class NPCIClass : ClassAbstract
    {
        public override int CalculateSalary()
        {
            return 100000;
        }
    }

    public class UPIClass : ClassAbstract
    {
        public override int CalculateSalary()
        {
            return 200000;
        }

        public override string OrganiztionName()
        {
            return "UPI";
        }
    }


    //static void Main(string[] args)
    //{
    //    NPCIClass nPCIClass = new();
    //    UPIClass uPI = new();

    //    Console.WriteLine($"Organization Name {nPCIClass.OrganiztionName()} And Salary Details : {nPCIClass.CalculateSalary()}");
    //    Console.WriteLine($"Organization Name {uPI.OrganiztionName()} And Salary Details : {uPI.CalculateSalary()}");
    //}
}
#endregion


    #region Interface Example
    
    interface Organization
    {
        string Organization();
        string DepartmentName();
        int EmpolyeesCount();
    }
 
 interface FinancialManagement
{
    public long AnnualIncome();
}



class ClassMain
    {
        public class MadhapurBranch : Organization, FinancialManagement
    {
        public long AnnualIncome()
        {
            return 1000000;
        }

        public string DepartmentName()
            {
                return "MadhapurDept";
            }

            public int EmpolyeesCount()
            {
                return 1000;
            }

            public string Organization()
            {
               return "ISB";
            }
        }

        public class KondapurBranch : Organization
        {
            public string DepartmentName()
            {
                return "KondapurDept";
            }

            public int EmpolyeesCount()
            {
                return 800;
            }

            public string Organization()
            {
                return "ISB";
            }
        }

        //static void Main(string[] args)
        //{
        //    MadhapurBranch madhapurBranch = new ();
        //    KondapurBranch kondapurBranch = new KondapurBranch();

        //  Console.WriteLine($"DepartMentName {madhapurBranch.DepartmentName()} && Organization Name {madhapurBranch.Organization()} && Employee Count is {madhapurBranch.EmpolyeesCount()} && Annual income is {madhapurBranch.AnnualIncome()}");
        //  Console.WriteLine($"DepartMentName {kondapurBranch.DepartmentName()} && Organization Name {kondapurBranch.Organization()} && Employee Count is {kondapurBranch.EmpolyeesCount()}");

        //}
    }
#endregion

#region Base class reference child class object
interface AddName
{
    public string Name { get; set; }

    string AddName()
    {
        return "Sandeep";
    }

}

class NameClass : AddName
{
    public string Name { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

   public string AddName()
    {
        return "Ramesh";
    }

    static void Main(string[] args)
    {
        AddName name = new NameClass();
       string cnnc = name.AddName();
    }
}
#endregion
