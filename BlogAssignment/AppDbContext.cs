// ============================================================
// FILE: AppDbContext.cs
// AUTHOR: Vasim Khan Sumra | Student ID: 3168340
// PURPOSE: The Database Context — the main bridge between C#
//          and MySQL. It defines which tables exist and how
//          to connect. EF Core reads this to generate migrations.
// ============================================================

using Microsoft.EntityFrameworkCore;
using BlogAssignment.Models;

namespace BlogAssignment
{
    public class AppDbContext : DbContext
    {
        // Each DbSet represents one table in the MySQL database
        // EF Core reads these and creates the tables during migration

        public DbSet<Blog> Blogs { get; set; }
        public DbSet<BlogType> BlogTypes { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<PostType> PostTypes { get; set; }
        public DbSet<User> Users { get; set; }

        // Configures the MySQL connection using the Pomelo provider
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseMySql(
                // Update Server, Database, User, Password to match your MySQL setup
                "Server=localhost;Database=BlogDb;User=root;Password=Vasim@123456;",

                // Tells Pomelo which MySQL version we're running (8.0 is standard)
                new MySqlServerVersion(new Version(8, 0, 0))
            );
        }
    }
}