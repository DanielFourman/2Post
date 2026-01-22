using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using System;

namespace ProjectWeb.Pages
{
    public class ProfileModel : PageModel
    {
        [BindProperty]
        public string Username { get; set; }
        public List<string> Hobbies { get; set; } = new List<string>();
        [BindProperty]
        public string Phone { get; set; }
        [BindProperty]
        public string Gender { get; set; }
        [BindProperty]
        public int YearBorn { get; set; }
        public int Age => DateTime.Now.Year - YearBorn;

        [BindProperty]
        public string Hobby { get; set; }
        [BindProperty]
        public string Hobby2 { get; set; }
        [BindProperty]
        public string Hobby3 { get; set; }
        [BindProperty]
        public string CurrentPassword { get; set; }
        [BindProperty]
        public string NewPassword { get; set; }

        private readonly string connectionString = "Server=localhost,1433;Database=EmployeeDb;User Id=sa;Password=ImDanielFourman-CEOOf2Post!;TrustServerCertificate=True;";

        public IActionResult OnGet(string username = null)
        {
            var sessionUsername = username ?? HttpContext.Session.GetString("username");
            if (string.IsNullOrEmpty(sessionUsername))
            {
                return RedirectToPage("/Login");
            }

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var cmd = new SqlCommand("SELECT uName, Hobby, Hobby2, Hobby3, Phone, Gender, YearBorn FROM Users WHERE uName = @username", connection);
                cmd.Parameters.AddWithValue("@username", sessionUsername);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Username = reader.GetString(0); // uName
                        Hobby = reader.IsDBNull(1) ? "" : reader.GetString(1);
                        Hobby2 = reader.IsDBNull(2) ? "" : reader.GetString(2);
                        Hobby3 = reader.IsDBNull(3) ? "" : reader.GetString(3);
                        Hobbies.Clear();
                        if (!string.IsNullOrEmpty(Hobby)) Hobbies.Add(Hobby);
                        if (!string.IsNullOrEmpty(Hobby2)) Hobbies.Add(Hobby2);
                        if (!string.IsNullOrEmpty(Hobby3)) Hobbies.Add(Hobby3);
                        Phone = reader.IsDBNull(4) ? "" : reader.GetString(4);
                        Gender = reader.IsDBNull(5) ? "" : reader.GetString(5);
                        YearBorn = reader.IsDBNull(6) ? 0 : reader.GetInt32(6);
                    }
                }
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var username = HttpContext.Session.GetString("username");
            if (string.IsNullOrEmpty(username))
            {
                ModelState.AddModelError(string.Empty, "Session expired. Please log in again.");
                return RedirectToPage("/Login");
            }

            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();

                // Update hobbies and phone
                var updateCmd = new SqlCommand(
                    "UPDATE Users SET Hobby = @Hobby, Hobby2 = @Hobby2, Hobby3 = @Hobby3, Phone = @Phone, Gender = @Gender, YearBorn = @YearBorn WHERE uName = @Username",
                    connection);
                updateCmd.Parameters.AddWithValue("@Hobby", Hobby ?? (object)DBNull.Value);
                updateCmd.Parameters.AddWithValue("@Hobby2", Hobby2 ?? (object)DBNull.Value);
                updateCmd.Parameters.AddWithValue("@Hobby3", Hobby3 ?? (object)DBNull.Value);
                updateCmd.Parameters.AddWithValue("@Phone", Phone ?? (object)DBNull.Value);
                updateCmd.Parameters.AddWithValue("@Gender", Gender ?? (object)DBNull.Value);
                updateCmd.Parameters.AddWithValue("@YearBorn", YearBorn);
                updateCmd.Parameters.AddWithValue("@Username", username);
                await updateCmd.ExecuteNonQueryAsync();

                // Change password if requested
                if (!string.IsNullOrEmpty(CurrentPassword) && !string.IsNullOrEmpty(NewPassword))
                {
                    // Check current password
                    var checkCmd = new SqlCommand("SELECT pass FROM Users WHERE uName = @Username", connection);
                    checkCmd.Parameters.AddWithValue("@Username", username);
                    var dbPassword = (string?)await checkCmd.ExecuteScalarAsync();

                    if (dbPassword != CurrentPassword)
                    {
                        ModelState.AddModelError(string.Empty, "Current password is incorrect.");
                        return Page();
                    }

                    var updatePassCmd = new SqlCommand("UPDATE Users SET pass = @NewPass WHERE uName = @Username", connection);
                    updatePassCmd.Parameters.AddWithValue("@NewPass", NewPassword);
                    updatePassCmd.Parameters.AddWithValue("@Username", username);
                    await updatePassCmd.ExecuteNonQueryAsync();
                }
            }

            return RedirectToPage(new { username = username });
        }
    }
}