using Microsoft.AspNetCore.Mvc;
using StudentMvcApp.Entities.DTOs;
using StudentMvcApp.Services;
using System.Threading.Tasks;

namespace StudentMvcApp.Web.Controllers
{
    public class StudentsController : Controller
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        public async Task<IActionResult> Index()
        {
            var students = await _studentService.GetAllAsync();
            return View(students);
        }

        [HttpPost]
        public async Task<IActionResult> Create(StudentDto student)
        {
            if (ModelState.IsValid)
            {
                await _studentService.AddAsync(student);
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }
    }
}
