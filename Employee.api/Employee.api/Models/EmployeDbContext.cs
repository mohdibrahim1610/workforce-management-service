using Microsoft.EntityFrameworkCore;

namespace Employee.api.Models
{
    public class EmployeDbContext:DbContext
    {
        public EmployeDbContext(DbContextOptions<EmployeDbContext> options) : base(options)
        {
        }
        public DbSet<EmployeeModel> Employees { get; set; }
        public DbSet<Department> Department { get; set; }
        public DbSet<Designation> Designation { get; set; }

    }
}
