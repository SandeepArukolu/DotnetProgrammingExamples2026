

using System;
using System.Xml.Linq;

public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Location { get; set; }
}

//without Generic Constraints like collections no type safe
public class Repository<TEntity>
{
    public void Save(TEntity entity)
    {
        Console.WriteLine("Data saved successfully");
    }
}

//Generic Constraints type safe allow only reference types
public class GenericRepository<TEntity> where TEntity : class
{
    public void Save(List<TEntity> entity)
    {
        Console.WriteLine("Data saved successfully");
    }
}

//public class Program
//{
//    public static void Main(string[] args)
//    {
//        //// Valid: Employee is a reference type
//        //Repository<Employee> repo1 = new Repository<Employee>();

//        //repo1.Save(new Employee
//        //{
//        //    Id = 101,
//        //    Name = "Sandeep"
//        //});

//        //// Valid: string is a reference type
//        //Repository<string> repo2 = new Repository<string>();

//        //repo2.Save("Hello");

//        //// Invalid: int is a value type
//        // Repository<int> repo3 = new Repository<int>();
//        //repo3.Save(4);


//        var genericRepository = new GenericRepository<Employee>();

//        var list = new List<Employee>()
//        {
//            new Employee {Id=1, Name= "Ram"},
//            new Employee {Id=2, Name= "Arun"}
//        };

//        list.ForEach(x => x.Location = "Hyderbad");

//        genericRepository.Save(list);

//        var genericRepositoryString = new GenericRepository<string>();

//        List<string> strings = new List<string>()
//        {
//           "San",
//           "Deep"
//        };

//        genericRepositoryString.Save(strings);
//    }
//}

#region Q17

class Program1
{
    public class Animal
    {
        public string? Name { get; set; }
    }

    public class Dog : Animal
    {
        public void GetAnimalName()
        {
            Console.WriteLine();
        }
    }

    static void Main(string[] args)
    {
        IEnumerable<Animal> animals = new List<Dog>()
    {
        new Dog{ Name = "Dog"},
        new Dog {Name = "Cat"},
    };

        IEnumerable<Animal> GetAnimals = animals;

        foreach(var item in GetAnimals)
        {
            Console.WriteLine($"Result {item.Name}");
        }
    }
}


#endregion