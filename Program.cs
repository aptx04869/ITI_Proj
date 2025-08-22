using Microsoft.EntityFrameworkCore;
using EmployeeProject.Data;
using System;

public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        using var db = new CompanyContext();

        // Apply migrations at runtime
        db.Database.Migrate();

        var deptService = new DepartmentService(db);
        var projService = new ProjectService(db);
        var empService = new EmployeeService(db, deptService, projService);

        while (true)
        {
            PrintMainMenu();
            Console.Write("Choose: ");
            var input = Console.ReadLine()?.Trim();

            switch (input)
            {
                case "1": deptService.AddDepartment(); break;
                case "2": deptService.EditDepartment(); break;
                case "3": deptService.DeleteDepartment(); break;
                case "4": projService.AddProject(); break;
                case "5": projService.EditProject(); break;
                case "6": projService.DeleteProject(); break;
                case "7": empService.AddEmployee(); break;
                case "8": empService.EditEmployee(); break;
                case "9": empService.DeleteEmployee(); break;
                case "10": empService.AssignEmployeeToDepartment(); break;
                case "11": empService.AssignEmployeeToProject(); break;
                case "12": empService.RemoveEmployeeFromProject(); break;
                case "13": empService.DisplayEmployeeData(); break;
                case "14": deptService.DisplayDepartmentData(); break;
                case "15": projService.DisplayProjectData(); break;
                case "0": return;
                default: Console.WriteLine("Invalid choice. Try again.\n"); break;
            }
        }
    }

    private static void PrintMainMenu()
    {
        Console.WriteLine("====================================");
        Console.WriteLine("  Company Manager (EF Core + SQLite)");
        Console.WriteLine("====================================");
        Console.WriteLine("Departments:\n  1) Add\n  2) Edit\n  3) Delete");
        Console.WriteLine("Projects:\n  4) Add\n  5) Edit\n  6) Delete");
        Console.WriteLine("Employees:\n  7) Add\n  8) Edit\n  9) Delete\n 10) Assign to Dept\n 11) Assign to Project\n 12) Remove from Project");
        Console.WriteLine("Display:\n 13) Employee Data\n 14) Department Data\n 15) Project Data");
        Console.WriteLine(" 0) Exit\n");
    }
}
