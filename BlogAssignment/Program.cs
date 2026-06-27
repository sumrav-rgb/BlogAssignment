// ============================================================
// FILE: Program.cs
// AUTHOR: Vasim Khan Sumra | Student ID: 3168340
// PURPOSE: Entry point of the application.
//          1. Connects to MySQL using AppDbContext
//          2. Applies migrations (creates tables if needed)
//          3. Seeds sample data
//          4. Runs the main LINQ query
//          5. Displays all 7 required fields to the console
//
// Required output fields:
//   1. Blog URL
//   2. Blog IsPublic
//   3. Blog Type Name  (not the foreign key ID)
//   4. Post User Name
//   5. Post User Email Address
//   6. Total number of posts the user has posted
//   7. Post Type Name  (not the foreign key ID)
//
// Filters applied:
//   - Exclude posts where PostType.IsActive == false
//   - Exclude posts where BlogType.IsActive == false
//
// Sort: Alphabetical by UserName A → Z
// ============================================================

using Microsoft.EntityFrameworkCore;
using BlogAssignment;

// ── 1. CREATE DB CONTEXT ─────────────────────────────────────
// AppDbContext is our connection bridge to MySQL.
// "using" ensures the connection is closed when we're done.
using var context = new AppDbContext();

// ── 2. APPLY MIGRATIONS ──────────────────────────────────────
// This creates the BlogDb database and all tables in MySQL
// if they don't already exist — same as "dotnet ef database update"
Console.WriteLine("Applying migrations...");
context.Database.Migrate();
Console.WriteLine("✔ Database ready.\n");

// ── 3. SEED SAMPLE DATA ──────────────────────────────────────
// Inserts BlogTypes, PostTypes, Users, Blogs, and Posts
// into the database. Skips if tables already have data.
Console.WriteLine("Seeding data...");
SeedData.Seed(context);
Console.WriteLine("✔ Seeding complete.\n");

// ── 4. MAIN LINQ QUERY ───────────────────────────────────────
// We start from Posts and navigate to all related entities.
//
// Include() / ThenInclude() — tells EF Core to JOIN related tables
// Where()    — applies the two required filters
// GroupBy()  — groups rows so we can COUNT posts per user
// Select()   — picks only the 7 required output fields
// OrderBy()  — sorts results A → Z by UserName

var results = context.Posts

    // JOIN Post → Blog → BlogType (for BlogType.Name and IsActive)
    .Include(p => p.Blog)
        .ThenInclude(b => b.BlogType)

    // JOIN Post → User (for UserName and Email)
    .Include(p => p.User)

    // JOIN Post → PostType (for PostType.Name and IsActive)
    .Include(p => p.PostType)

    // FILTER 1: Only include posts where the PostType is active
    .Where(p => p.PostType.IsActive == true)

    // FILTER 2: Only include posts where the BlogType is active
    .Where(p => p.Blog.BlogType.IsActive == true)

    // GROUP BY all the fields we need — this lets us count
    // how many posts each user has per blog+posttype combination
    .GroupBy(p => new
    {
        p.Blog.Url,
        p.Blog.IsPublic,
        BlogTypeName = p.Blog.BlogType.Name,
        p.User.UserName,
        p.User.Email,
        PostTypeName = p.PostType.Name
    })

    // PROJECT into an anonymous object with all 7 required fields
    .Select(g => new
    {
        g.Key.Url,               // 1. Blog URL
        g.Key.IsPublic,          // 2. Blog IsPublic
        g.Key.BlogTypeName,      // 3. Blog Type Name
        g.Key.UserName,          // 4. User Name
        g.Key.Email,             // 5. User Email
        TotalPosts = g.Count(),  // 6. Total posts by this user
        g.Key.PostTypeName       // 7. Post Type Name
    })

    // SORT: Alphabetical by UserName A → Z (as required)
    .OrderBy(r => r.UserName)

    // Execute the query and load results into memory
    .ToList();

// ── 5. DISPLAY RESULTS ───────────────────────────────────────
Console.WriteLine("============================================================");
Console.WriteLine("           BLOG & POST QUERY RESULTS");
Console.WriteLine("============================================================\n");

if (!results.Any())
{
    Console.WriteLine("No results found. Check that active blogs and posts exist.");
}
else
{
    int rowNumber = 1;

    foreach (var row in results)
    {
        Console.WriteLine($"--- Record #{rowNumber++} ---");

        // 1. Blog URL
        Console.WriteLine($"  Blog URL         : {row.Url}");

        // 2. Blog IsPublic — shown as Yes/No for readability
        Console.WriteLine($"  Blog Is Public   : {(row.IsPublic ? "Yes" : "No")}");

        // 3. Blog Type Name — name instead of foreign key number
        Console.WriteLine($"  Blog Type        : {row.BlogTypeName}");

        // 4. User Name
        Console.WriteLine($"  User Name        : {row.UserName}");

        // 5. User Email
        Console.WriteLine($"  User Email       : {row.Email}");

        // 6. Total posts this user made (grouped count)
        Console.WriteLine($"  Total Posts      : {row.TotalPosts}");

        // 7. Post Type Name — name instead of foreign key number
        Console.WriteLine($"  Post Type        : {row.PostTypeName}");

        Console.WriteLine();
    }
}

Console.WriteLine("============================================================");
Console.WriteLine($"  Total records returned: {results.Count}");
Console.WriteLine("============================================================");