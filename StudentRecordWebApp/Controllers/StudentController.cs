using Microsoft.AspNetCore.Mvc;
using StudentRecordWebApp.Services;

namespace StudentRecordWebApp.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        // GET: /Student/ViewOwnRecord
        public IActionResult ViewOwnRecord()
        {
            int? rollNumber = HttpContext.Session.GetInt32("RollNumber");

            if (rollNumber == null)
            {
                TempData["Error"] = "Session expired or not logged in.";
                return RedirectToAction("Login", "Account");
            }

            var student = _studentService.GetStudentByRollNumber(rollNumber.Value);

            if (student == null)
            {
                TempData["Error"] = "Student record not found.";
                return View("Error");
            }

            return View(student);
        }
    }
}

