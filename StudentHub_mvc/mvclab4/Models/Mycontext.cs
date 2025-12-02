using Microsoft.EntityFrameworkCore;
using mvclab4.Models;
namespace mvclab4.Models
{
    public class MyContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-8DOU7PI\\SQLEXPRESS;database=MVClab4;trusted_connection=true;trustServerCertificate=true");
        }
        public virtual DbSet<Student> Students { get; set; }
        public virtual DbSet<Department> Departments { get; set; }
        public DbSet<User> Users { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            var depts = new List<Department>
        {
            new Department { DeptId = 1, DeptName = "Computer Science" },
            new Department { DeptId = 2, DeptName = "Mathematics" },
            new Department { DeptId = 3, DeptName = "Physics" },
            new Department { DeptId= 4, DeptName = "Biology" }
        };

            
            var students = new List<Student>
        {
            new Student { stdId = 1, Name = "Ahmed", Age = 20, Address = "Cairo",   Email="ahmed@gmail.com", Password="12345", DeptId = 1 },
            new Student { stdId= 2, Name = "Sara",  Age = 22, Address = "Giza",    Email="sara@gmail.com",  Password="2233sh", DeptId = 2 },
            new Student { stdId = 3, Name = "Omar",  Age = 21, Address = "Alex",    Email="omar@gmail.com",  Password="2587on", DeptId = 1 },
            new Student { stdId = 4, Name = "Mona",  Age = 23, Address = "Cairo",   Email="mona@gmail.com",  Password="587sd", DeptId = 3 },
            new Student { stdId= 5, Name = "Laila", Age = 24, Address = "Tanta",   Email="laila@gmail.com", Password="587nb", DeptId = 4 }
        };

            modelBuilder.Entity<Department>().HasData(depts);
            modelBuilder.Entity<Student>().HasData(students);
            

            base.OnModelCreating(modelBuilder);
        }
    }
}
