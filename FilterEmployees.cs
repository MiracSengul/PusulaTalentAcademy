using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public class Employees
{
    public class EmployeeInfo
    {
        public string[] Names { get; set; } = { };
        public decimal TotalSalary { get; set; }
        public decimal AverageSalary { get; set; }
        public decimal MinSalary { get; set; }
        public decimal MaxSalary { get; set; }
        public int Count { get; set; }
    }
    public static string FilterEmployees(IEnumerable<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)> employees)
    {
        
        var filteredList = employees
        .Where(e => e.Age >= 25 && e.Age <= 40)
        .Where(e => e.Department == "IT" || e.Department == "Finance")
        .Where(e => e.Salary >= 5000 && e.Salary <= 9000)
        .Where(e => e.HireDate.Year >= 2017).ToList();

        EmployeeInfo resultList = new EmployeeInfo();

        if (filteredList.Count == 0) { 
            return JsonSerializer.Serialize(resultList);
        }

        resultList = new EmployeeInfo
        {
            Names = filteredList.OrderByDescending(e => e.Name.Length).ThenBy(e => e.Name).Select(e => e.Name).ToArray(),
                           TotalSalary= filteredList.Sum(e => e.Salary),
                           AverageSalary= filteredList.Average(e => e.Salary),
                           MinSalary= filteredList.Min(e => e.Salary),
                           MaxSalary= filteredList.Max(e => e.Salary),
                           Count= filteredList.Count()
        };

        return JsonSerializer.Serialize(resultList);
    }
}