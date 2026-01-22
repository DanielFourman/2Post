using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Microsoft.Data.SqlClient;

namespace ProjectWeb.Pages.Shared
{
    public class FeedbackModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "Feedback cannot be empty.")]
        public string FeedbackText { get; set; }

        public string? SuccessMessage { get; set; }

        private readonly string connectionString = "Server=localhost,1433;Database=EmployeeDb;User Id=sa;Password=ImDanielFourman-CEOOf2Post!;TrustServerCertificate=True;";

        public IActionResult OnGet()
        {
            var username = HttpContext.Session.GetString("username");
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToPage("/Login");
            }
            return Page();
        }

        public IActionResult OnPost()
        {
            var username = HttpContext.Session.GetString("username");
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToPage("/Login");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var cmd = new SqlCommand("INSERT INTO Feedbacks (Content, SENDER) VALUES (@Content, @Sender)", connection);
                cmd.Parameters.AddWithValue("@Content", FeedbackText);
                cmd.Parameters.AddWithValue("@Sender", username);
                cmd.ExecuteNonQuery();
            }

            SuccessMessage = "Thank you for your feedback!";
            ModelState.Clear();
            FeedbackText = string.Empty;
            return Page();
        }
    }
}