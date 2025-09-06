using System;
using System.Linq;
using System.Xml.Linq;
using System.Text.Json;
using System.Collections.Generic;

public class FilterPeople
{
    public class Person
    {
        public string Name {  get; set; }
        public int Age { get; set; }
        public string Department { get; set; }
        public decimal Salary {  get; set; }
        public DateTime HireDate { get; set; }
    }
    public class FilterInfo
    {
        public List<string> Names { get; set; } = new List<string> { };
        public decimal TotalSalary { get; set; } = 0;
        public decimal AverageSalary { get; set; } = 0;
        public decimal MaxSalary { get; set; } = 0;
        public int Count { get; set; } = 0;
    }
    public static string FilterPeopleFromXml(string xmlData)
    {
        XDocument xdata = XDocument.Parse(xmlData);

        var listData = xdata.Descendants("Person").Select(emp => new Person
        {
            Name = (string)emp.Element("Name"),
            Age = (int)emp.Element("Age"),
            Department = (string)emp.Element("Department"),
            Salary = (decimal)emp.Element("Salary"),

        }).ToList();

        var filteredEmployee = listData
            .Where(e => e.Age > 30)
            .Where(e => e.Department == "IT")
            .Where(e => e.Salary > 5000)
            .Where(e => e.HireDate.Year < 2019)
            .OrderBy(e => e.Name).ToList();

        FilterInfo filterInfo = new FilterInfo();

        if (filteredEmployee.Count == 0)
        {
            return JsonSerializer.Serialize(filterInfo);
        }

        filterInfo = new FilterInfo
        {
            Names = filteredEmployee.Select( e => e.Name ).ToList(),
            TotalSalary = filteredEmployee.Sum( e => e.Salary ),
            AverageSalary = filteredEmployee.Average( e => e.Salary ),
            MaxSalary = filteredEmployee.Max( e => e.Salary ),
            Count = filteredEmployee.Count
        };

        return JsonSerializer.Serialize(filterInfo);
    }
}
