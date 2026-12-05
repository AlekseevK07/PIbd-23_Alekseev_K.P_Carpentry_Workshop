using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using WoodworkingWorkshop.Data;
using WoodworkingWorkshop.Entities;
using WoodworkingWorkshop.Entities.Enums;

namespace WoodworkingWorkshop.Repositories.Implementations
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<EmployeeRepository> _logger;

        public EmployeeRepository(DataContext context, ILogger<EmployeeRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<Employee> ReadEmployees()
        {
            _logger.LogInformation("Получение всех работников");
            _context.ChangeTracker.Clear();
            return _context.Employees.AsNoTracking().ToList();
        }

        public Employee ReadEmployeeById(int id)
        {
            return _context.Employees.FirstOrDefault(e => e.Id == id);
        }

        public void CreateEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();
        }

        public void UpdateEmployee(Employee employee)
        {
            var existing = _context.Employees.Find(employee.Id);
            if (existing != null)
            {
                _context.Entry(existing).CurrentValues.SetValues(employee);
                _context.SaveChanges();
            }
        }

        public void DeleteEmployee(int id)
        {
            var employee = _context.Employees.Find(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                _context.SaveChanges();
            }
        }
    }
}