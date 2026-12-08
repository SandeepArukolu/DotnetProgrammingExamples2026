
public class Employee
{
    public string? FullName { get; init; }
    public string? Location { get; set; }
}

public class main
{
    static void Main(string[] args)
    {

        Employee employee = new Employee
        {
           FullName = "Sandeep Arukolu",
           Location = "Hyd"        
        };

        employee.Location = "Karimnagar";
        //employee.FullName = "ddhj"; // Compaile time error 
    }
}