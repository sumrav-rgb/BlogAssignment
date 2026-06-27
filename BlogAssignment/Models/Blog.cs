// ============================================================
// FILE: Models/Blog.cs
// AUTHOR: Vasim Khan Sumra | Student ID: 3168340
// PURPOSE: Represents the Blog entity. A Blog has a URL,
//          a visibility flag (IsPublic), and belongs to a BlogType.
//          BlogTypeId is a foreign key — we display BlogType.Name
//          instead of this number in the output.
// ============================================================

namespace BlogAssignment.Models
{
    public class Blog
    {
        // Primary key for the Blog table
        public int Id { get; set; }

        // Required output field #1 — the web address of the blog
        public string Url { get; set; } = string.Empty;

        // Required output field #2 — whether the blog is visible to the public
        public bool IsPublic { get; set; }

        // Foreign key — links this blog to its type in the BlogType table
        // We do NOT display this number; we navigate to BlogType.Name instead
        public int BlogTypeId { get; set; }

        // Navigation property — EF Core uses this to JOIN Blog → BlogType
        // Gives us access to BlogType.Name and BlogType.IsActive
        public BlogType BlogType { get; set; } = null!;

        // Navigation property — one Blog can have many Posts
        public ICollection<Post> Posts { get; set; } = new List<Post>();
    }
}