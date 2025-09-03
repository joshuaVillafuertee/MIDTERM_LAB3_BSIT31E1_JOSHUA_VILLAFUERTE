using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentMvcApp.Entities.DTOs;
using StudentMvcApp.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentMvcApp.Web.Pages.Students
{
    public class IndexModel : PageModel
    {
        private readonly IStudentService _studentService;
        public List<StudentDto> Students { get; set; } = new();

        public IndexModel(IStudentService studentService)
        {
            _studentService = studentService;
        }

        public async Task OnGetAsync()
        {
            Students = await _studentService.GetAllAsync();
        }
    }
}
