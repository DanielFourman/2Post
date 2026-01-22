using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace ProjectWeb.Pages.Account
{
    public class LoginModel : PageModel
    {
        // Inner User model
        public class User
        {
            [Key]
            public string Username { get; set; }

            [Required]
            public string PasswordHash { get; set; }
        }

        public string inUsername;
        public string inPassword;
        public string ErrorMessage = "";

        public void OnGet()
        {
            // Optional: logic for GET requests
        }

        public IActionResult OnPost()
        {
            inUsername = Request.Form["username"];
            inPassword = Request.Form["password"];

            if (string.IsNullOrWhiteSpace(inUsername) || string.IsNullOrWhiteSpace(inPassword))
            {
                ErrorMessage = "Please fill in both the username and password fields.";
                return Page();
            }

            string connectionString = "Server=localhost,1433;Database=EmployeeDb;User Id=sa;Password=ImDanielFourman-CEOOf2Post!;TrustServerCertificate=True;";

            try
            {
                using var conn = new SqlConnection(connectionString);
                conn.Open();

                string query = "SELECT pass FROM Users WHERE uname = @username";
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", inUsername);

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string storedPassword = reader.GetString(0);

                    if (string.Equals(inPassword, storedPassword, StringComparison.OrdinalIgnoreCase))
                    {
                        HttpContext.Session.SetString("username", inUsername);
                        return RedirectToPage("/Index");
                    }
                }

                ErrorMessage = "Invalid username or password.";
            }
            catch (Exception ex)
            {
                ErrorMessage = $"An error occurred: {ex.Message}";
            }

            return Page();
        }
    }
}
