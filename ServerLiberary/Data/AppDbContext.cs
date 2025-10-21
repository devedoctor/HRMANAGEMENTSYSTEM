
using BaseLibrary.Entities;
using Microsoft.EntityFrameworkCore;


namespace ServerLiberary.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<GeneralDepartment> GeneralDepartments { get; set; }
        public DbSet<Branch> Branchs { get; set; }
        public DbSet<Town> Towns { get; set; }  
        public DbSet<Applicationuser> Applicationusers { get; set; }
   
    }
}
