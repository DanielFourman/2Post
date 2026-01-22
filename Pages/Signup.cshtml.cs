using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Http;
using System.Text.RegularExpressions;

namespace ProjectWeb.Pages
{
    public class SignupModel : PageModel
    {
        public string inUsername;
        public string inPassword;
        public string inYearBorn;
        public string inPhone;
        public string inGender;
        public string inHobby;
        public string inHobby2;
        public string inHobby3;
        public string inRole = "User"; // Default role
        public string UsernameError = "";
        public string PasswordError = "";
        public string Message = "";

        public void OnGet()
        {
        }

        public void OnPost()
        {
            inUsername = Request.Form["username"];
            inPassword = Request.Form["password"];
            inYearBorn = Request.Form["yearborn"];
            inPhone = Request.Form["phone"];
            inGender = Request.Form["gender"];
            inHobby = Request.Form["hobby"];
            inHobby2 = Request.Form["hobby2"];
            inHobby3 = Request.Form["hobby3"];
            // Role is not in the form, default to "User"

            bool isValid = true;

            string connectionString = "Server=localhost,1433;Database=EmployeeDb;User Id=sa;Password=ImDanielFourman-CEOOf2Post!;TrustServerCertificate=True;";
            using SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();

            SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE uName = @inUsername", conn);
            checkCmd.Parameters.AddWithValue("@inUsername", inUsername);
            int count = (int)checkCmd.ExecuteScalar();
            if (count > 0)
            {
                UsernameError = "Username is already taken. Try something else.";
                isValid = false;
            }

            // Password validation
            if (string.IsNullOrEmpty(inPassword) || inPassword.Length < 8)
            {
                PasswordError = "Password must be 8 characters or more.";
                isValid = false;
            }
            else
            {
                bool hasUpper = Regex.IsMatch(inPassword, "[A-Z]");
                bool hasDigit = Regex.IsMatch(inPassword, "[0-9]");
                bool hasSpecial = Regex.IsMatch(inPassword, "[^a-zA-Z0-9]");

                if (!hasUpper || !hasDigit || !hasSpecial)
                {
                    PasswordError = "Password must have at least one uppercase letter, one number, and one special character.";
                    isValid = false;
                }
            }

            if (!isValid)
                return;

            // Insert new user with all fields except Id
            string query = @"INSERT INTO Users 
                (uName, pass, YearBorn, Phone, Gender, Hobby, Hobby2, Hobby3, Role) 
                VALUES 
                (@inUsername, @inPassword, @inYearBorn, @inPhone, @inGender, @inHobby, @inHobby2, @inHobby3, @inRole)";
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@inUsername", inUsername);
            cmd.Parameters.AddWithValue("@inPassword", inPassword);
            cmd.Parameters.AddWithValue("@inYearBorn", string.IsNullOrEmpty(inYearBorn) ? (object)DBNull.Value : int.Parse(inYearBorn));
            cmd.Parameters.AddWithValue("@inPhone", string.IsNullOrEmpty(inPhone) ? (object)DBNull.Value : inPhone);
            cmd.Parameters.AddWithValue("@inGender", string.IsNullOrEmpty(inGender) ? (object)DBNull.Value : inGender);
            cmd.Parameters.AddWithValue("@inHobby", string.IsNullOrEmpty(inHobby) ? (object)DBNull.Value : inHobby);
            cmd.Parameters.AddWithValue("@inHobby2", string.IsNullOrEmpty(inHobby2) ? (object)DBNull.Value : inHobby2);
            cmd.Parameters.AddWithValue("@inHobby3", string.IsNullOrEmpty(inHobby3) ? (object)DBNull.Value : inHobby3);
            cmd.Parameters.AddWithValue("@inRole", string.IsNullOrEmpty(inRole) ? (object)DBNull.Value : inRole);
            cmd.ExecuteNonQuery();

            HttpContext.Session.SetString("username", inUsername);

            Response.Redirect("/Index");
        }
    }
}
