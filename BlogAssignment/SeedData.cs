// ============================================================
// FILE: SeedData.cs
// AUTHOR: Vasim Khan Sumra | Student ID: 3168340
// PURPOSE: Populates the database with sample data for testing.
//          Intentionally includes INACTIVE records to verify
//          that our LINQ query filters them out correctly.
// ============================================================

using BlogAssignment.Models;

namespace BlogAssignment
{
    public static class SeedData
    {
        public static void Seed(AppDbContext context)
        {
            // ── STEP 1: Seed BlogTypes ──────────────────────────────
            // Two active, one inactive — inactive one should be excluded from output
            if (!context.BlogTypes.Any())
            {
                context.BlogTypes.AddRange(
                    new BlogType { Name = "Technology", IsActive = true },  // ✓ Active
                    new BlogType { Name = "Lifestyle", IsActive = true },  // ✓ Active
                    new BlogType { Name = "Archived", IsActive = false }   // ✗ Excluded
                );
                context.SaveChanges();
                Console.WriteLine("✔ BlogTypes seeded.");
            }

            // ── STEP 2: Seed PostTypes ──────────────────────────────
            // Two active, one inactive
            if (!context.PostTypes.Any())
            {
                context.PostTypes.AddRange(
                    new PostType { Name = "Article", IsActive = true },    // ✓ Active
                    new PostType { Name = "Review", IsActive = true },    // ✓ Active
                    new PostType { Name = "Draft", IsActive = false }     // ✗ Excluded
                );
                context.SaveChanges();
                Console.WriteLine("✔ PostTypes seeded.");
            }

            // ── STEP 3: Seed Users ──────────────────────────────────
            // Output will be sorted alphabetically by UserName
            if (!context.Users.Any())
            {
                context.Users.AddRange(
                    new User { UserName = "Alice Johnson", Email = "alice@email.com" },
                    new User { UserName = "Bob Smith", Email = "bob@email.com" },
                    new User { UserName = "Carol White", Email = "carol@email.com" }
                );
                context.SaveChanges();
                Console.WriteLine("✔ Users seeded.");
            }

            // ── STEP 4: Seed Blogs ──────────────────────────────────
            var tech = context.BlogTypes.First(bt => bt.Name == "Technology");
            var lifestyle = context.BlogTypes.First(bt => bt.Name == "Lifestyle");
            var archived = context.BlogTypes.First(bt => bt.Name == "Archived");

            if (!context.Blogs.Any())
            {
                context.Blogs.AddRange(
                    new Blog { Url = "www.techtalks.com", IsPublic = true, BlogTypeId = tech.Id },
                    new Blog { Url = "www.lifestyleblog.ca", IsPublic = true, BlogTypeId = lifestyle.Id },
                    // This blog has an INACTIVE type — its posts will be excluded
                    new Blog { Url = "www.oldblog.net", IsPublic = false, BlogTypeId = archived.Id }
                );
                context.SaveChanges();
                Console.WriteLine("✔ Blogs seeded.");
            }

            // ── STEP 5: Seed Posts ──────────────────────────────────
            var techBlog = context.Blogs.First(b => b.Url == "www.techtalks.com");
            var lifestyleBlog = context.Blogs.First(b => b.Url == "www.lifestyleblog.ca");
            var archivedBlog = context.Blogs.First(b => b.Url == "www.oldblog.net");

            var alice = context.Users.First(u => u.UserName == "Alice Johnson");
            var bob = context.Users.First(u => u.UserName == "Bob Smith");
            var carol = context.Users.First(u => u.UserName == "Carol White");

            var article = context.PostTypes.First(pt => pt.Name == "Article");
            var review = context.PostTypes.First(pt => pt.Name == "Review");
            var draft = context.PostTypes.First(pt => pt.Name == "Draft");

            if (!context.Posts.Any())
            {
                context.Posts.AddRange(
                    // ✓ Active blog type + active post type → INCLUDED in results
                    new Post { BlogId = techBlog.Id, UserId = alice.Id, PostTypeId = article.Id },
                    new Post { BlogId = techBlog.Id, UserId = alice.Id, PostTypeId = review.Id },
                    new Post { BlogId = lifestyleBlog.Id, UserId = bob.Id, PostTypeId = article.Id },
                    new Post { BlogId = lifestyleBlog.Id, UserId = carol.Id, PostTypeId = review.Id },

                    // ✗ Inactive PostType (Draft) → EXCLUDED by PostType filter
                    new Post { BlogId = techBlog.Id, UserId = bob.Id, PostTypeId = draft.Id },

                    // ✗ Inactive BlogType (Archived) → EXCLUDED by BlogType filter
                    new Post { BlogId = archivedBlog.Id, UserId = carol.Id, PostTypeId = article.Id }
                );
                context.SaveChanges();
                Console.WriteLine("✔ Posts seeded.");
            }
        }
    }
}