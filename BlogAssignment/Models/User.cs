// ============================================================
// FILE: Models/User.cs
// AUTHOR: Vasim Khan Sumra | Student ID: 3168340
// PURPOSE: Represents a User who writes blog posts.
//          We display the user's name and email in output,
//          and count how many posts they have made.
// ============================================================

namespace BlogAssignment.Models
{
    public class User
    {
        // Primary key for the User table
        public int Id { get; set; }

        // Required output field #4 — also used for sorting results A → Z
        public string UserName { get; set; } = string.Empty;

        // Required output field #5
        public string Email { get; set; } = string.Empty;

        // Navigation property — one User can author many Posts
        // EF Core uses this to count total posts per user in our query
        public ICollection<Post> Posts { get; set; } = new List<Post>();
    }
}