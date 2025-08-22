using EmployeeProject.Data;
using EmployeeProject.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

public class ProjectService
{
    private readonly CompanyContext _db;

    public ProjectService(CompanyContext db)
    {
        _db = db;
    }

    public void AddProject()
    {
        Console.Write("Project Title: ");
        var title = ReadNonEmpty();
        var prj = new Project { Title = title };
        _db.Projects.Add(prj);
        _db.SaveChanges();
        Console.WriteLine($"Added Project #{prj.ProjectId}: {prj.Title}\n");
    }

    public void EditProject()
    {
        ListProjects();
        Console.Write("Project Id to edit: ");
        if (!int.TryParse(Console.ReadLine(), out var id)) { Fail(); return; }
        var proj = _db.Projects.Find(id);
        if (proj == null) { NotFound("Project"); return; }
        Console.Write($"New title (current: {proj.Title}): ");
        var title = ReadNonEmpty();
        proj.Title = title;
        _db.SaveChanges();
        Console.WriteLine("Project updated.\n");
    }

    public void DeleteProject()
    {
        ListProjects();
        Console.Write("Project Id to delete: ");
        if (!int.TryParse(Console.ReadLine(), out var id)) { Fail(); return; }
        var proj = _db.Projects.Include(p => p.Employees).FirstOrDefault(p => p.ProjectId == id);
        if (proj == null) { NotFound("Project"); return; }
        _db.Projects.Remove(proj);
        _db.SaveChanges();
        Console.WriteLine("Project deleted.\n");
    }

    public void ListProjects()
    {
        var projects = _db.Projects.OrderBy(p => p.ProjectId).ToList();
        if (!projects.Any()) { Console.WriteLine("No projects found.\n"); return; }
        Console.WriteLine("Projects:");
        foreach (var p in projects)
            Console.WriteLine($"  {p.ProjectId}) {p.Title}");
        Console.WriteLine();
    }
    public void DisplayProjectData()
    {
        var projects = _db.Projects
            .Include(p => p.Employees)
            .OrderBy(p => p.ProjectId)
            .ToList();

        if (!projects.Any()) { Console.WriteLine("No projects found.\n"); return; }

        foreach (var p in projects)
        {
            var empNames = p.Employees.Any()
                ? string.Join(", ", p.Employees.OrderBy(e => e.EmployeeId).Select(e => $"{e.FullName} (#{e.EmployeeId})"))
                : "No employees";
            Console.WriteLine($"#{p.ProjectId} | {p.Title} | Employees: {empNames}");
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
