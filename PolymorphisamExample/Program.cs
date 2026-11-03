

#region Method Overriding
class ClassMain
{
    public virtual int CountSalarys()
    {
        return 10000;
    }

}

class HrDept: ClassMain
{
    public override int CountSalarys()
    {
       int val = base.CountSalarys();

        return 50000;
    }
}

class AccountsDept: ClassMain
{
    public override int CountSalarys()
    {
        return 80000;
    }
}
#endregion

#region Method Overloading

class Employee
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public int Age { get; set; }

    public Employee GetEmployee(int id)
    {
        return new Employee { Id = id };
    }

    public Employee GetEmployee(int id, string name)
    {
        return new Employee { Id = id, Name = name };
    }

    public Employee GetEmployee(int id, string name, int age)
    {
        return new Employee { Id = id, Name = name, Age = age };
    }
}


#endregion

class MainMethod
{
    static void Main(string[] args)
    {
        // ClassMain hrDpt = new HrDept();
        // ClassMain AccDpt = new AccountsDept();

        //Console.WriteLine($"HrDpt Salary is: {hrDpt.CountSalarys()}");
        //Console.WriteLine($"AccDpt Salary is: {AccDpt.CountSalarys()}");

        Employee employee = new Employee();
       var employee1 = employee.GetEmployee(25);
       var employee2 =  employee.GetEmployee(25, "Sandeep");
      var employee3 =  employee.GetEmployee(25, "Sandeep", 30);

    }
}