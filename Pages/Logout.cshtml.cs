using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using System;

namespace ProjectWeb.Pages.Account
{
    public class LogoutModel : PageModel
    {
        public IActionResult OnGet()  // Change to OnGet to handle GET requests
        {
            string connectionString = "Server=localhost,1433;Database=EmployeeDb;User Id=sa;Password=ImDanielFourman-CEOOf2Post!;TrustServerCertificate=True;";

            // Get the logged-in username from session
            string username = HttpContext.Session.GetString("username");


            // Clear session data
            HttpContext.Session.Clear();

            // Redirect to home page after logout
            return RedirectToPage("/Index");
        }
    }
}
