using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF_praktikaa7.Classes;

namespace WPF_praktikaa7.Data
{
    public class AppDbContext: DbContext
    {
        public DbSet<User> Users { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=sql.ects;Database=Practica12;User ID=student_02;Password=student_02;TrustServerCertificate=True;");


        }
    }
}
