using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using System;
using System.IO;
using System.Threading.Tasks;

namespace ProjectWeb.Pages
{
    public class PostModel : PageModel
    {
        [BindProperty]
        public string PostContent { get; set; }
        public string ErrorMessage { get; set; }

        private string connectionString = "Server=localhost,1433;Database=EmployeeDb;User Id=sa;Password=ImDanielFourman-CEOOf2Post!;TrustServerCertificate=True;";

        public IActionResult OnGet()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("username")))
            {
                return RedirectToPage("/Login");
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var username = HttpContext.Session.GetString("username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToPage("/Login");
            }

            if (string.IsNullOrWhiteSpace(PostContent) && Request.Form.Files["imageUpload"] == null)
            {
                ErrorMessage = "Please add some text or an image.";
                return Page();
            }

            string imagePath = null;
            IFormFile uploadedImage = Request.Form.Files["imageUpload"];

            if (uploadedImage != null && uploadedImage.Length > 0)
            {
                try
                {
                    string uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
                    if (!Directory.Exists(uploadDir))
                    {
                        Directory.CreateDirectory(uploadDir);
                    }

                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(uploadedImage.FileName);
                    string filePath = Path.Combine(uploadDir, fileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await uploadedImage.CopyToAsync(fileStream);
                    }

                    imagePath = "/images/" + fileName;
                }
                catch (Exception ex)
                {
                    ErrorMessage = "Image upload failed: " + ex.Message;
                    return Page();
                }
            }

            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string query = "INSERT INTO Posts (Username, Content, ImagePath, PostedAt) VALUES (@Username, @Content, @ImagePath, @PostedAt)";
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);
                        command.Parameters.AddWithValue("@Content", (object)PostContent ?? DBNull.Value);
                        command.Parameters.AddWithValue("@ImagePath", (object)imagePath ?? DBNull.Value);
                        command.Parameters.AddWithValue("@PostedAt", DateTime.Now);

                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Database error: " + ex.Message;
                return Page();
            }

            return RedirectToPage("/Index");
        }
    }
}
