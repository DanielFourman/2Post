using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace ProjectWeb.Pages
{
    public class IndexModel : PageModel
    {
        // Inner Post model
        public class Post
        {
            public string Username { get; set; }
            public string Content { get; set; }
            public string ImagePath { get; set; }
            public DateTime PostedAt { get; set; }
            public string UserRole { get; set; }
        }

        public List<Post> Posts { get; set; } = new List<Post>();

        public string LoggedInUsername { get; set; }
        public string Role { get; set; }

        private readonly string connectionString = "Server=localhost,1433;Database=EmployeeDb;User Id=sa;Password=ImDanielFourman-CEOOf2Post!;TrustServerCertificate=True;";

        public void OnGet()
        {
            LoggedInUsername = HttpContext.Session.GetString("username");

            // Get user role
            if (!string.IsNullOrEmpty(LoggedInUsername))
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string roleQuery = "SELECT Role FROM Users WHERE uName = @Username";
                    using (var command = new SqlCommand(roleQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Username", LoggedInUsername);
                        var result = command.ExecuteScalar();
                        Role = result as string;
                    }
                }
            }

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"
                    SELECT p.Username, p.Content, p.ImagePath, p.PostedAt, u.Role
                    FROM Posts p
                    LEFT JOIN Users u ON p.Username = u.uName
                    ORDER BY p.PostedAt DESC";
                using (var command = new SqlCommand(query, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var post = new Post
                            {
                                Username = reader.GetString(0),
                                Content = reader.GetString(1),
                                ImagePath = reader.IsDBNull(2) ? null : reader.GetString(2),
                                PostedAt = reader.GetDateTime(3),
                                UserRole = reader.IsDBNull(4) ? null : reader.GetString(4)
                            };
                            Posts.Add(post);
                        }
                    }
                }
            }
        }

        // Delete Post Logic
        public async Task<IActionResult> OnPostDeleteAsync(string postedAt)
        {
            LoggedInUsername = HttpContext.Session.GetString("username");

            if (string.IsNullOrEmpty(LoggedInUsername))
            {
                return Unauthorized();
            }

            // Fetch user role from database
            string userRole = null;
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string roleQuery = "SELECT Role FROM Users WHERE uName = @Username";
                using (var command = new SqlCommand(roleQuery, connection))
                {
                    command.Parameters.AddWithValue("@Username", LoggedInUsername);
                    var result = await command.ExecuteScalarAsync();
                    userRole = result as string;
                }
            }

            if (userRole != "Admin")
            {
                return Unauthorized();
            }

            if (string.IsNullOrEmpty(postedAt) ||
                !DateTime.TryParseExact(postedAt, "o", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime parsedPostedAt))
            {
                return BadRequest("Invalid timestamp.");
            }

            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string deleteQuery = "DELETE FROM Posts WHERE PostedAt = @PostedAt";
                using (var command = new SqlCommand(deleteQuery, connection))
                {
                    command.Parameters.AddWithValue("@PostedAt", parsedPostedAt);
                    await command.ExecuteNonQueryAsync();
                }
            }

            return RedirectToPage(); // Refresh page after deletion
        }
    }
}
