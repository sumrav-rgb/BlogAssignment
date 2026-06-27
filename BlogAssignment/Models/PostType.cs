// ============================================================
// FILE: Models/PostType.cs
// AUTHOR: Vasim Khan Sumra | Student ID: 3168340
// PURPOSE: Represents the PostType entity (e.g., Article, Review).
//          IsActive is used to filter out posts with inactive types.
//          We display PostType.Name in output, not the foreign key.
// ============================================================

namespace BlogAssignment.Models
{
    public class PostType
    {
        // Primary key for the PostType table
        public int Id { get; set; }

        // Required output field #7 — displayed instead of the FK number
        public string Name { get; set; } = string.Empty;

        // Used for filtering: we EXCLUDE posts where PostType.IsActive == false
        public bool IsActive { get; set; }

        // Navigation property — one PostType links to many Posts
        public ICollection<Post> Posts { get; set; } = new List<Post>();
    }
}