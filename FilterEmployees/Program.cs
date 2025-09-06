using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public static class EmployeeFilter
{
    public static string FilterEmployees(IEnumerable<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)> employees)
    {
        // Filter employees based on criteria
        var filteredEmployees = employees.Where(emp => 
            emp.Age >= 25 && emp.Age <= 40 &&                    // Age between 25-40 (inclusive)
            (emp.Department == "IT" || emp.Department == "Finance") && // Department is IT or Finance
            emp.Salary >= 5000m && emp.Salary <= 9000m &&        // Salary between 5000-9000 (inclusive)
            emp.HireDate >= new DateTime(2018, 1, 1)            // Hire date after 2017 (from 2018 onwards)
        ).ToList();

        // Sort names by length (descending) then alphabetically
        var sortedNames = filteredEmployees
            .Select(emp => emp.Name)
            .OrderByDescending(name => name.Length)
            .ThenBy(name => name)
            .ToList();

        // Calculate salary statistics
        var totalSalary = filteredEmployees.Sum(emp => emp.Salary);
        var averageSalary = filteredEmployees.Count > 0 ? totalSalary / filteredEmployees.Count : 0;
        var minSalary = filteredEmployees.Count > 0 ? filteredEmployees.Min(emp => emp.Salary) : 0;
        var maxSalary = filteredEmployees.Count > 0 ? filteredEmployees.Max(emp => emp.Salary) : 0;
        var count = filteredEmployees.Count;

        // Create result object
        var result = new
        {
            Names = sortedNames,
            TotalSalary = totalSalary,
            AverageSalary = Math.Round(averageSalary, 2),
            MinSalary = minSalary,
            MaxSalary = maxSalary,
            Count = count
        };

        // Return as JSON string
        return JsonSerializer.Serialize(result, new JsonSerializerOptions 
        { 
            PropertyNamingPolicy = null  // Use PascalCase to match expected output
        });
    }
}

class Program
{
    static void Main()
    {
        // Test cases
        Console.WriteLine("Test Case 1:");
        var test1 = new List<(string, int, string, decimal, DateTime)>
        {
            ("Ali", 30, "IT", 6000m, new DateTime(2018, 5, 1)),
            ("Ayşe", 35, "Finance", 8500m, new DateTime(2019, 3, 15)),
            ("Veli", 28, "IT", 7000m, new DateTime(2020, 1, 1))
        };
        Console.WriteLine(EmployeeFilter.FilterEmployees(test1));
        Console.WriteLine();

        Console.WriteLine("Test Case 2:");
        var test2 = new List<(string, int, string, decimal, DateTime)>
        {
            ("Mehmet", 26, "Finance", 5000m, new DateTime(2021, 7, 1)),
            ("Zeynep", 39, "IT", 9000m, new DateTime(2018, 11, 20))
        };
        Console.WriteLine(EmployeeFilter.FilterEmployees(test2));
        Console.WriteLine();

        Console.WriteLine("Test Case 3:");
        var test3 = new List<(string, int, string, decimal, DateTime)>
        {
            ("Burak", 41, "IT", 6000m, new DateTime(2018, 6, 1))
        };
        Console.WriteLine(EmployeeFilter.FilterEmployees(test3));
        Console.WriteLine();

        Console.WriteLine("Test Case 4:");
        var test4 = new List<(string, int, string, decimal, DateTime)>
        {
            ("Canan", 29, "Finance", 8000m, new DateTime(2019, 9, 1)),
            ("Okan", 35, "IT", 7500m, new DateTime(2020, 5, 10))
        };
        Console.WriteLine(EmployeeFilter.FilterEmployees(test4));
        Console.WriteLine();

        Console.WriteLine("Test Case 5:");
        var test5 = new List<(string, int, string, decimal, DateTime)>
        {
            ("Elif", 27, "Finance", 6500m, new DateTime(2018, 12, 31))
        };
        Console.WriteLine(EmployeeFilter.FilterEmployees(test5));
    }
}
