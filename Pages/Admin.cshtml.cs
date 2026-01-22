using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace ProjectWeb.Pages
{
    public class AdminModel : PageModel
    {
        public string TableHtml = "";
        public string Msg = "";

        public void OnGet()
        {
            if (HttpContext.Session.GetString("role") != "Admin")
            {
                Response.Redirect("/Index");
                return;
            }

            string field1 = Request.Query["field1"];
            string value1 = Request.Query["value1"];
            string field2 = Request.Query["field2"];
            string value2 = Request.Query["value2"];
            string op = Request.Query["op"];

            string query = "SELECT * FROM Users";
            string whereClause = "";
            bool hasCondition = false;

            if (!string.IsNullOrEmpty(field1) && !string.IsNullOrEmpty(value1))
            {
                if (field1 == "YearBorn")
                    whereClause += field1 + " = @value1";
                else
                    whereClause += field1 + " LIKE @value1";
                hasCondition = true;
            }

            if (!string.IsNullOrEmpty(field2) && !string.IsNullOrEmpty(value2))
            {
                if (hasCondition)
                {
                    if (op == "OR")
                        whereClause += " OR ";
                    else
                        whereClause += " AND ";
                }

                if (field2 == "YearBorn")
                    whereClause += field2 + " = @value2";
                else
                    whereClause += field2 + " LIKE @value2";

                hasCondition = true;
            }

            if (hasCondition)
            {
                query += " WHERE " + whereClause;
            }

            string connectionString = "Server=localhost,1433;Database=EmployeeDb;User Id=sa;Password=ImDanielFourman-CEOOf2Post!;TrustServerCertificate=True;";
            using SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);

            if (!string.IsNullOrEmpty(field1) && !string.IsNullOrEmpty(value1))
            {
                if (field1 == "YearBorn")
                    cmd.Parameters.AddWithValue("@value1", int.Parse(value1));
                else
                    cmd.Parameters.AddWithValue("@value1", "%" + value1 + "%");
            }

            if (!string.IsNullOrEmpty(field2) && !string.IsNullOrEmpty(value2))
            {
                if (field2 == "YearBorn")
                    cmd.Parameters.AddWithValue("@value2", int.Parse(value2));
                else
                    cmd.Parameters.AddWithValue("@value2", "%" + value2 + "%");
            }

            using SqlDataReader reader = cmd.ExecuteReader();

            if (!reader.HasRows)
            {
                Msg = "No results found.";
                return;
            }



            while (reader.Read())
            {
                TableHtml += "<tr><td>" + reader["uName"] + "</td><td>" +
                                      reader["pass"] + "</td><td>" +
                                      reader["Hobby"] + "</td><td>" +
                                      reader["Hobby2"] + "</td><td>" +
                                      reader["Hobby3"] + "</td><td>" +
                                      reader["Phone"] + "</td><td>" +
                                      reader["Gender"] + "</td><td>" +
                                      reader["YearBorn"] + "</td><td>" +
                                      reader["Role"] + "</td>";

                TableHtml += "<td><form method='post' style='display:inline;'>" +
                             "<input type='hidden' name='deleteUser' value='" + reader["uName"] + "' />" +
                             "<input name='__RequestVerificationToken' type='hidden' value='" + 
                             (HttpContext != null ? HttpContext.RequestServices.GetService(typeof(Microsoft.AspNetCore.Antiforgery.IAntiforgery)) is Microsoft.AspNetCore.Antiforgery.IAntiforgery antiforgery ? antiforgery.GetAndStoreTokens(HttpContext).RequestToken : "" : "") + "' />" +
                             "<button type='submit' onclick=\"return confirm('Are you sure you want to delete this user?');\">Delete</button>" +
                             "</form></td></tr>";
            }

            TableHtml += "</table>";
            Msg = "Search results:";
        }

        public void OnPost()
        {
            if (HttpContext.Session.GetString("role") != "Admin")
            {
                Response.Redirect("/Index");
                return;
            }

            string deleteUser = Request.Form["deleteUser"];
            if (!string.IsNullOrEmpty(deleteUser))
            {
                string connectionString = "Server=localhost,1433;Database=EmployeeDb;User Id=sa;Password=ImDanielFourman-CEOOf2Post!;TrustServerCertificate=True;";
                using SqlConnection conn = new SqlConnection(connectionString);
                conn.Open();
                using SqlCommand cmd = new SqlCommand("DELETE FROM Users WHERE uName = @uName", conn);
                cmd.Parameters.AddWithValue("@uName", deleteUser);
                cmd.ExecuteNonQuery();
                Msg = $"User '{deleteUser}' deleted.";
            }


            OnGet();
        }
    }
}