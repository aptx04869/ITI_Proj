using EmployeeProject.Data;
using EmployeeProject.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

public class EmployeeService
{
    private readonly CompanyContext _db;
    private readonly DepartmentService _deptService;
    private readonly ProjectService _projService;

    public EmployeeService(CompanyContext db, DepartmentService deptService, ProjectService projService)
    {
        _db = db;
        _deptService = deptService;
        _projService = projService;
    }

    public void AddEmployee()
    {
        Console.Write("Employee Full Name: ");
        var name = ReadNonEmpty();
        var emp = new Employee { FullName = name };

        Console.Write("Assign to a Department now? (y/n): ");
        var ans = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
        if (ans == "y")
        {
            var deptId = ChooseDepartmentId(true);
            emp.DepartmentId = deptId;
        }

        _db.Employees.Add(emp);
        _db.SaveChanges();
        Console.WriteLine($"Added Employee #{emp.EmployeeId}: {emp.FullName}\n");

        Console.Write("Assign to Projects now? (y/n): ");
        ans = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
        if (ans == "y") AssignProjectsInteractive(emp.EmployeeId);
    }

    public void EditEmployee()
    {
        ListEmployees();
        Console.Write("Employee Id to edit (name): ");
        if (!int.TryParse(Console.ReadLine(), out var id)) { Fail(); return; }
        var emp = _db.Employees.Find(id);
        if (emp == null) { NotFound("Employee"); return; }
        Console.Write($"New full name (current: {emp.FullName}): ");
        var name = ReadNonEmpty();
        emp.FullName = name;
        _db.SaveChanges();
        Console.WriteLine("Employee updated.\n");
    }

    public void DeleteEmployee()
    {
        ListEmployees();
        Console.Write("Employee Id to delete: ");
        if (!int.TryParse(Console.ReadLine(), out var id)) { Fail(); return; }
        var emp = _db.Employees.Include(e => e.Projects).FirstOrDefault(e => e.EmployeeId == id);
        if (emp == null) { NotFound("Employee"); return; }
        _db.Employees.Remove(emp);
        _db.SaveChanges();
        Console.WriteLine("Employee deleted.\n");
    }

    public void DisplayEmployeeData()
    {
        var emps = _db.Employees
            .Include(e => e.Department)
            .Include(e => e.Projects)
            .OrderBy(e => e.EmployeeId)
            .ToList();

        if (!emps.Any()) { Console.WriteLine("No employees found.\n"); return; }

        foreach (var e in emps)
        {
            var deptName = e.Department?.Name ?? "Unassigned";
            var projList = e.Projects.Any()
                ? string.Join(", ", e.Projects.OrderBy(p => p.ProjectId).Select(p => p.Title))
                : "None";
            Console.WriteLine($"#{e.EmployeeId} | {e.FullName} | Dept: {deptName} | Projects: {projList}");
        }
        Console.WriteLine();
    }


    public void AssignEmployeeToDepartment()
    {
        ListEmployees();
        Console.Write("Employee Id: ");
        if (!int.TryParse(Console.ReadLine(), out var empId)) { Fail(); return; }
        var emp = _db.Employees.Find(empId);
        if (emp == null) { NotFound("Employee"); return; }

        var deptId = ChooseDepartmentId(true);
        emp.DepartmentId = deptId;
        _db.SaveChanges();
        Console.WriteLine("Employee department updated.\n");
    }

    public void AssignEmployeeToProject()
    {
        ListEmployees();
        Console.Write("Employee Id: ");
        if (!int.TryParse(Console.ReadLine(), out var empId)) { Fail(); return; }
        var emp = _db.Employees.Include(e => e.Projects).FirstOrDefault(e => e.EmployeeId == empId);
        if (emp == null) { NotFound("Employee"); return; }

        _projService.ListProjects();
        Console.Write("Project Id to assign: ");
        if (!int.TryParse(Console.ReadLine(), out var projId)) { Fail(); return; }
        var proj = _db.Projects.Find(projId);
        if (proj == null) { NotFound("Project"); return; }

        if (emp.Projects.Any(p => p.ProjectId == projId))
        {
            Console.WriteLine("Employee already in this project.\n");
            return;
        }

        emp.Projects.Add(proj);
        _db.SaveChanges();
        Console.WriteLine("Employee assigned to project.\n");
    }

    public void RemoveEmployeeFromProject()
    {
        ListEmployees();
        Console.Write("Employee Id: ");
        if (!int.TryParse(Console.ReadLine(), out var empId)) { Fail(); return; }
        var emp = _db.Employees.Include(e => e.Projects).FirstOrDefault(e => e.EmployeeId == empId);
        if (emp == null) { NotFound("Employee"); return; }

        if (!emp.Projects.Any())
        {
            Console.WriteLine("Employee is not assigned to any projects.\n");
            return;
        }

        Console.WriteLine("Employee's Projects:");
        foreach (var p in emp.Projects)
            Console.WriteLine($"  {p.ProjectId}) {p.Title}");
        Console.Write("Project Id to remove: ");
        if (!int.TryParse(Console.ReadLine(), out var projId)) { Fail(); return; }

        var toRemove = emp.Projects.FirstOrDefault(p => p.ProjectId == projId);
        if (toRemove == null)
        {
            Console.WriteLine("This employee is not in the selected project.\n");
            return;
        }

        emp.Projects.Remove(toRemove);
        _db.SaveChanges();
        Console.WriteLine("Employee removed from project.\n");
    }

    public void ListEmployees()
    {
        var emps = _db.Employees.OrderBy(e => e.EmployeeId).ToList();
        if (!emps.Any()) { Console.WriteLine("No employees found.\n"); return; }
        Console.WriteLine("Employees:");
        foreach (var e in emps)
            Console.WriteLine($"  {e.EmployeeId}) {e.FullName}");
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

    private int? ChooseDepartmentId(bool allowSkip)
    {
        _deptService.ListDepartments();
        if (allowSkip)
        {
            Console.Write("Enter Department Id, or leave blank for Unassigned: ");
            var raw = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(raw)) return null;
            if (!int.TryParse(raw, out var id)) { Fail(); return null; }
            var exists = _db.Departments.Any(d => d.DepartmentId == id);
            if (!exists) { NotFound("Department"); return null; }
            return id;
        }
        else
        {
            Console.Write("Enter Department Id: ");
            if (!int.TryParse(Console.ReadLine(), out var id)) { Fail(); return null; }
            var exists = _db.Departments.Any(d => d.DepartmentId == id);
            if (!exists) { NotFound("Department"); return null; }
            return id;
        }
    }

    private void AssignProjectsInteractive(int employeeId)
    {
        while (true)
        {
            _projService.ListProjects();
            Console.Write("Project Id to add (blank to stop): ");
            var raw = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(raw)) break;
            if (!int.TryParse(raw, out var projId)) { Fail(); continue; }

            var emp = _db.Employees.Include(e => e.Projects).FirstOrDefault(e => e.EmployeeId == employeeId);
            var proj = _db.Projects.Find(projId);
            if (emp == null) { NotFound("Employee"); break; }
            if (proj == null) { NotFound("Project"); continue; }
            if (emp.Projects.Any(p => p.ProjectId == projId))
            {
                Console.WriteLine("Already assigned.\n");
                continue;
            }
            emp.Projects.Add(proj);
            _db.SaveChanges();
            Console.WriteLine("Assigned.\n");
        }
    }

    private void Fail() => Console.WriteLine("Invalid input.\n");
    private void NotFound(string what) => Console.WriteLine($"{what} not found.\n");
    #endregion
}
