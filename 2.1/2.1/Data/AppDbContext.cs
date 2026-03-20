using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using _2._1.Models;
namespace _2._1.Data
{
    public class AppDbContext: DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }

        // Configure teh database connection
        protected override void OnConfiguring(DbContextOptionsBuilder opt)
        {
            opt.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=UniversityDB; Trusted_Connection=True; TrustServerCertificate=True;");
        }
    }
}
