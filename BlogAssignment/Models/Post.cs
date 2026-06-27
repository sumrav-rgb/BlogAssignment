// ============================================================
// FILE: Models/Post.cs
// AUTHOR: Vasim Khan Sumra | Student ID: 3168340
// PURPOSE: The central entity — a Post belongs to a Blog,
//          is written by a User, and has a PostType.
//          All three use foreign keys. We navigate through
//          them to display names instead of ID numbers.
// ============================================================

namespace BlogAssignment.Models
{
    public class Post
    {
        // Primary key for the Post table
        public int Id { get; set; }

        // Foreign key — which blog this post belongs to
        public int BlogId { get; set; }

        // Navigation — gives us Blog.Url, Blog.IsPublic, Blog.BlogType.Name
        public Blog Blog { get; set; } = null!;

        // Foreign key — which user wrote this post
        public int UserId { get; set; }

        // Navigation — gives us User.UserName and User.Email
        public User User { get; set; } = null!;

        // Foreign key — what type of post this is
        public int PostTypeId { get; set; }

        // Navigation — gives us PostType.Name and PostType.IsActive
        public PostType PostType { get; set; } = null!;
    }
}