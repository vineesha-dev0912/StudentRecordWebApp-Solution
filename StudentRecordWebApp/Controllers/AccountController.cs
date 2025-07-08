using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using StudentRecordWebApp.Models;

namespace StudentRecordWebApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly IConfiguration _configuration;

        public AccountController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string connectionString = _configuration.GetConnectionString("ConnStrMVC");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Users WHERE Username = @Username AND Password = @Password", con);
                cmd.Parameters.AddWithValue("@Username", model.Username);
                cmd.Parameters.AddWithValue("@Password", model.Password);
                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string role = reader["Role"].ToString();
                    HttpContext.Session.SetString("Username", model.Username);
                    HttpContext.Session.SetString("Role", role);

                    reader.Close();

                    if (role == "Student")
                    {
                        // Get RollNumber from Students table using Name
                        SqlCommand getStudentCmd = new SqlCommand("SELECT RollNumber FROM Students WHERE Name = @Name AND IsActive = 1", con);
                        getStudentCmd.Parameters.AddWithValue("@Name", model.Username);
                        var rollNumber = getStudentCmd.ExecuteScalar();

                        if (rollNumber != null)
                        {
                            HttpContext.Session.SetInt32("RollNumber", Convert.ToInt32(rollNumber));
                            return RedirectToAction("ViewOwnRecord", "Student");
                        }
                        else
                        {
                            ViewBag.Error = "Student record not found.";
                            return View(model);
                        }
                    }
                    else if (role == "Invigilator")
                    {
                        return RedirectToAction("Index", "Invigilator");
                    }
                    else
                    {
                        ViewBag.Error = "Unknown user role.";
                        return View(model);
                    }
                }
                else
                {
                    ViewBag.Error = "Invalid username or password.";
                    return View(model);
                }
            }
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["Message"] = "You have been logged out successfully.";
            return RedirectToAction("Login");
        }
    }
}
