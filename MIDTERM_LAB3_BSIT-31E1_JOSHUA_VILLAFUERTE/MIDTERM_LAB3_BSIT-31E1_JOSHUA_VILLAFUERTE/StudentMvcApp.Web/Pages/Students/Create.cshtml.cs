using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentMvcApp.Entities.DTOs;
using StudentMvcApp.Services;
using System.Threading.Tasks;

namespace StudentMvcApp.Web.Pages.Students
{
    public class CreateModel : PageModel
    {
        private readonly IStudentService _studentService;

        [BindProperty]
        public StudentDto Student { get; set; } = new();

        public CreateModel(IStudentService studentService)
        {
            _studentService = studentService;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            await _studentService.AddAsync(Student);
            return RedirectToPage("Index");
        }
    }
}
