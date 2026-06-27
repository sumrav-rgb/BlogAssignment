// ============================================================
// FILE: Models/BlogType.cs
// AUTHOR: Vasim Khan Sumra | Student ID: 3168340
// PURPOSE: Represents the BlogType entity in the database.
//          Each Blog belongs to a type (e.g., Technology, Lifestyle).
//          The IsActive flag lets us filter out inactive blog types.
// ============================================================

namespace BlogAssignment.Models
{
    public class BlogType
    {
        // Primary key — EF Core automatically recognizes "Id" as the PK
        public int Id { get; set; }

        // The name of the blog type — displayed in output instead of the FK number
        public string Name { get; set; } = string.Empty;

        // Used for filtering: we EXCLUDE blogs where BlogType.IsActive == false
        public bool IsActive { get; set; }

        // Navigation property — one BlogType can have many Blogs
        // EF Core uses this to perform JOINs automatically
        public ICollection<Blog> Blogs { get; set; } = new List<Blog>();
    }
}