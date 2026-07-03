public class Employee 
{
    public int Id { get; set; }
    public string Name { get; set; }
    public Position Position { get; set; }
    public decimal Salary { get; set; }

    public Employee(int id, string name, Position position, decimal salary)
    {
        Id = id;
        Name = name;
        Position = position;
        Salary = salary;
    }

    public override string ToString()
    {
        return $"ID: {Id}, Name: {Name}, Position: {Position.PositionName}, Salary: {Salary:C}";
    }
}
public class Position
{
    public int Id { get; set; }
    public string PositionName { get; set; }
    public Position(int id, string positionName)
    {
        Id = id;
        PositionName = positionName;
    }
}
public class Program
{
    public static void Main(string[] args)
    {
        Position softwareEngineer = new Position(101, "Software Engineer");
        Position projectManager = new Position(102, "Project Manager");
        Position tester = new Position(103, "Tester");
        List<Position> positions = new List<Position>
        {
            softwareEngineer,
            projectManager,
            tester  
        };

         List<Employee> employees = new List<Employee>();

        employees.Add(new Employee(1, "John Doe", softwareEngineer, 50000m));
        employees.Add(new Employee(2, "Jane Smith", projectManager, 60000m));
        employees.Add(new Employee(3, "Peter Jones", projectManager, 70000m));
        employees.Add(new Employee(4, "Alice Brown", projectManager, 65000m));
        employees.Add(new Employee(5, "Bob White", softwareEngineer, 52000m));
        employees.Add(new Employee(6, "Charlie Green", softwareEngineer, 55000m));
        employees.Add(new Employee(7, "Diana Prince", softwareEngineer, 58000m));
        employees.Add(new Employee(8, "Eve Adams", softwareEngineer, 60000m));
        employees.Add(new Employee(9, "Frank Black", softwareEngineer, 53000m));

        
       var leftJoin = from pos in positions
                      join emp in employees on pos.Id equals emp.Position.Id into employeeGroup
                      from emp in employeeGroup.DefaultIfEmpty()
                      select new
                      {
                          Position = pos.PositionName,
                          Employees = emp?.Name ?? "No Employee"
                      };

        Console.WriteLine("Left Join Result:");
        foreach (var item in leftJoin)
        {
            Console.WriteLine($"Position: {item.Position}, Employees: {item.Employees}");
        }
        
    }
}