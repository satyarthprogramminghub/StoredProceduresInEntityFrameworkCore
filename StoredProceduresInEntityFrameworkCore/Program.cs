using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using StoredProceduresInEntityFrameworkCore.Data;
using StoredProceduresInEntityFrameworkCore.Models;

namespace StoredProceduresInEntityFrameworkCore
{
    public class Program
    {
        static async Task Main(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"));

            var options = optionsBuilder.Options;

            Console.WriteLine("");
            Console.WriteLine("=== EF Core Stored Procedures Demo ===\n");

            //// 1. Parameterless stored procedure
            //Console.WriteLine("1. Getting all employees:");
            //Console.WriteLine(new string('-', 80));
            //Console.WriteLine($"{"ID",-5} {"First Name",-20} {"Last Name",-20} {"Department",-15} {"Salary",-12}");
            //Console.WriteLine(new string('-', 80));

            //var allEmployees = await GetAllEmployees(options);

            //if (allEmployees.Count == 0)
            //{
            //    Console.WriteLine("No employees found.");
            //}
            //else
            //{
            //    foreach (var emp in allEmployees)
            //    {
            //        Console.WriteLine($"{emp.Id,-5} {emp.FirstName,-20} {emp.LastName,-20} {emp.Department,-15} {emp.Salary:C}");
            //    }
            //}

            //Console.WriteLine(new string('-', 80));
            //Console.WriteLine($"Total Employees: {allEmployees.Count}\n");

            // 2. Input parameters
            Console.WriteLine("2. Getting IT department employees:");
            Console.WriteLine(new string('-', 80));
            Console.WriteLine($"{"First Name",-20} {"Last Name",-20} {"Salary",-15}");
            Console.WriteLine(new string('-', 80));

            var itEmployees = await GetEmployeesByDepartment(options, "HR");

            if (itEmployees.Count == 0)
            {
                Console.WriteLine("No employees found in IT department.");
            }
            else
            {
                foreach (var emp in itEmployees)
                {
                    Console.WriteLine($"{emp.FirstName,-20} {emp.LastName,-20} {emp.Salary:C}");
                }
            }

            Console.WriteLine(new string('-', 80));
            Console.WriteLine($"Total: {itEmployees.Count}\n");
        }

        static async Task<List<Employee>> GetAllEmployees(DbContextOptions<AppDbContext> options)
        {
            using var context = new AppDbContext(options);
            return await context.Employees
                .FromSqlRaw("EXEC GetAllEmployees")
                .ToListAsync();
        }

        static async Task<List<Employee>> GetEmployeesByDepartment(DbContextOptions<AppDbContext> options, string department)
        {
            using var context = new AppDbContext(options);
            return await context.Employees
                .FromSqlRaw("EXEC GetEmployeesByDepartment @Department = {0}", department)
                .ToListAsync();
        }
    }
}
