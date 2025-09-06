using System;
using System.Linq;
using System.Xml.Linq;
using System.Text.Json;

public class Program
{
    public static void Main(string[] args)
    {
        // Test cases
        string xml1 = "<People><Person><Name>Ali</Name><Age>35</Age><Department>IT</Department><Salary>6000</Salary><HireDate>2018-06-01</HireDate></Person><Person><Name>Ayşe</Name><Age>28</Age><Department>HR</Department><Salary>4500</Salary><HireDate>2020-04-15</HireDate></Person></People>";
        string xml2 = "<People><Person><Name>Mehmet</Name><Age>40</Age><Department>IT</Department><Salary>7500</Salary><HireDate>2017-02-01</HireDate></Person></People>";
        string xml3 = "<People><Person><Name>Zeynep</Name><Age>45</Age><Department>IT</Department><Salary>9000</Salary><HireDate>2010-01-10</HireDate></Person><Person><Name>Ahmet</Name><Age>50</Age><Department>IT</Department><Salary>8000</Salary><HireDate>2015-05-20</HireDate></Person></People>";
        string xml4 = "<People><Person><Name>Fatma</Name><Age>33</Age><Department>Finance</Department><Salary>6000</Salary><HireDate>2018-11-01</HireDate></Person></People>";
        string xml5 = "<People><Person><Name>Selim</Name><Age>32</Age><Department>IT</Department><Salary>5500</Salary><HireDate>2018-08-05</HireDate></Person></People>";

        Console.WriteLine("Test 1: " + FilterPeopleFromXml(xml1));
        Console.WriteLine("Test 2: " + FilterPeopleFromXml(xml2));
        Console.WriteLine("Test 3: " + FilterPeopleFromXml(xml3));
        Console.WriteLine("Test 4: " + FilterPeopleFromXml(xml4));
        Console.WriteLine("Test 5: " + FilterPeopleFromXml(xml5));
    }

    public static string FilterPeopleFromXml(string xmlData)
    {
        try
        {
            // Parse XML
            XDocument doc = XDocument.Parse(xmlData);
            
            // Filter people based on criteria:
            // - Age > 30
            // - Department = "IT"
            // - Salary > 5000
            // - HireDate before 2019
            var filteredPeople = doc.Descendants("Person")
                .Where(person => 
                {
                    int age = int.Parse(person.Element("Age")?.Value ?? "0");
                    string department = person.Element("Department")?.Value ?? "";
                    int salary = int.Parse(person.Element("Salary")?.Value ?? "0");
                    string hireDateStr = person.Element("HireDate")?.Value ?? "";
                    
                    // Parse hire date
                    if (DateTime.TryParse(hireDateStr, out DateTime hireDate))
                    {
                        return age > 30 && 
                               department == "IT" && 
                               salary > 5000 && 
                               hireDate.Year < 2019;
                    }
                    return false;
                })
                .ToList();

            // Extract names and sort alphabetically
            var names = filteredPeople
                .Select(person => person.Element("Name")?.Value ?? "")
                .OrderBy(name => name)
                .ToList();

            // Calculate salary statistics
            var salaries = filteredPeople
                .Select(person => int.Parse(person.Element("Salary")?.Value ?? "0"))
                .ToList();

            int totalSalary = salaries.Sum();
            double averageSalary = salaries.Count > 0 ? salaries.Average() : 0;
            int maxSalary = salaries.Count > 0 ? salaries.Max() : 0;
            int count = filteredPeople.Count;

            // Create result object
            var result = new
            {
                Names = names,
                TotalSalary = totalSalary,
                AverageSalary = averageSalary,
                MaxSalary = maxSalary,
                Count = count
            };

            // Convert to JSON
            return JsonSerializer.Serialize(result, new JsonSerializerOptions 
            { 
                PropertyNamingPolicy = null, // Use PascalCase
                WriteIndented = false
            });
        }
        catch (Exception ex)
        {
            // Return empty result in case of error
            var errorResult = new
            {
                Names = new string[0],
                TotalSalary = 0,
                AverageSalary = 0,
                MaxSalary = 0,
                Count = 0
            };
            return JsonSerializer.Serialize(errorResult);
        }
    }
}
