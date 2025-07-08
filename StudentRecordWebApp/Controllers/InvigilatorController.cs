using Microsoft.AspNetCore.Mvc;
using StudentRecordWebApp.Models;
using StudentRecordWebApp.Services;

namespace StudentRecordWebApp.Controllers
{
    public class InvigilatorController : Controller
    {
        private readonly IStudentService _studentService;

        public InvigilatorController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        // GET: /Invigilator/
        public IActionResult Index()
        {
            var students = _studentService.GetAllStudents();
            return View(students);
        }

        // GET: /Invigilator/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Invigilator/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            if (!ModelState.IsValid)
            {
                return View(student); // Return with validation error messages
            }

            _studentService.AddStudent(student);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Invigilator/Edit/{rollNumber}
        public IActionResult Edit(int rollNumber)
        {
            var student = _studentService.GetStudentByRollNumber(rollNumber);
            if (student == null)
                return NotFound();

            return View(student);
        }

        // POST: /Invigilator/Edit/{rollNumber}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Student student)
        {
            if (ModelState.IsValid)
            {
                _studentService.UpdateStudentMarks(student);
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: /Invigilator/Delete/{rollNumber}
        public IActionResult Delete(int rollNumber)
        {
            var student = _studentService.GetStudentByRollNumber(rollNumber);
            if (student == null)
                return NotFound();

            return View(student);
        }

        // POST: /Invigilator/Delete/{rollNumber}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        
        public IActionResult DeleteConfirmed(int rollNumber)
        {
            _studentService.DeleteStudent(rollNumber);
            TempData["Message"] = "Student record deleted successfully.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult ToggleActive(int rollNumber)
        {
            var student = _studentService.GetStudentByRollNumber(rollNumber);

            if (student != null)
            {
                student.IsActive = !student.IsActive; // Toggle ON/OFF
                _studentService.UpdateStudent(student); // Updates DB
                TempData["Message"] = $"Student '{student.Name}' is now {(student.IsActive ? "Active" : "Inactive")}.";
            }

            return RedirectToAction("Index");
        }




        // GET: /Invigilator/Details/{rollNumber}
        public IActionResult Details(int rollNumber)
        {
            var student = _studentService.GetStudentByRollNumber(rollNumber);
            if (student == null)
                return NotFound();

            return View(student);
        }
    }
}
