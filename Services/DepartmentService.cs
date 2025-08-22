using EmployeeProject.Data;
using EmployeeProject.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

public class DepartmentService
{
    private readonly CompanyContext _db;

    public DepartmentService(CompanyContext db)
    {
        _db = db;
    }

    public void AddDepartment()
    {
        Console.Write("Department Name: ");
        var name = ReadNonEmpty();
        var dept = new Department { Name = name };
        _db.Departments.Add(dept);
        _db.SaveChanges();
        Console.WriteLine($"Added Department #{dept.DepartmentId}: {dept.Name}\n");
    }

    public void EditDepartment()
    {
        ListDepartments();
        Console.Write("Department Id to edit: ");
        if (!int.TryParse(Console.ReadLine(), out var id)) { Fail(); return; }
        var dept = _db.Departments.Find(id);
        if (dept == null) { NotFound("Department"); return; }
        Console.Write($"New name (current: {dept.Name}): ");
        var name = ReadNonEmpty();
        dept.Name = name;
        _db.SaveChanges();
        Console.WriteLine("Department updated.\n");
    }

    public void DeleteDepartment()
    {
        ListDepartments();
        Console.Write("Department Id to delete: ");
        if (!int.TryParse(Console.ReadLine(), out var id)) { Fail(); return; }
        var dept = _db.Departments.Include(d => d.Employees).FirstOrDefault(d => d.DepartmentId == id);
        if (dept == null) { NotFound("Department"); return; }
        _db.Departments.Remove(dept);
        _db.SaveChanges();
        Console.WriteLine("Department deleted. Employees (if any) are now Unassigned.\n");
    }

    public void ListDepartments()
    {
        var depts = _db.Departments.OrderBy(d => d.DepartmentId).ToList();
        if (!depts.Any()) { Console.WriteLine("No departments found.\n"); return; }
        Console.WriteLine("Departments:");
        foreach (var d in depts)
            Console.WriteLine($"  {d.DepartmentId}) {d.Name}");
        Console.WriteLine();
    }

    public void DisplayDepartmentData()
    {
        var depts = _db.Departments
            .Include(d => d.Employees)
            .OrderBy(d => d.DepartmentId)
            .ToList();

        if (!depts.Any()) { Console.WriteLine("No departments found.\n"); return; }

        foreach (var d in depts)
        {
            var empNames = d.Employees.Any()
                ? string.Join(", ", d.Employees.OrderBy(e => e.EmployeeId).Select(e => $"{e.FullName} (#{e.EmployeeId})"))
                : "No employees";
            Console.WriteLine($"#{d.DepartmentId} | {d.Name} | Employees: {empNames}");
        }
        Console.WriteLine();
    }

    #region Helpers
    private string ReadNonEmpty()
    {
        while (true)
        {
            var s = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
            Console.Write("Value cannot be empty. Try again: ");
        }
    }

    private void Fail() => Console.WriteLine("Invalid input.\n");
    private void NotFound(string what) => Console.WriteLine($"{what} not found.\n");
    #endregion
}
