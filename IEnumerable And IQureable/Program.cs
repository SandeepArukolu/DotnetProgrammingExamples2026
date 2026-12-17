
public class Program
{

    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }


        public void GetEmpData(List<Employee> employees)
        {
            ICollection<Employee> employees1 = employees.ToList();
            IEnumerable<Employee> employees2 = employees.ToList();
            IList<Employee> employees3 = employees.ToList();

            employees1.Add(new Employee { Id = 3, Name = "" });
            employees1.Remove(employees[1]);
            employees3.RemoveAt(0);
        }
    }

    static void Main(string[] args)
    {
        Employee employee = new Employee();

        List<Employee> employees = new List<Employee>()
        {
            new Employee { Id = 1, Name = "" },
            new Employee { Id = 2, Name = "" },
        };

      employee.GetEmpData(employees);
    }
}
