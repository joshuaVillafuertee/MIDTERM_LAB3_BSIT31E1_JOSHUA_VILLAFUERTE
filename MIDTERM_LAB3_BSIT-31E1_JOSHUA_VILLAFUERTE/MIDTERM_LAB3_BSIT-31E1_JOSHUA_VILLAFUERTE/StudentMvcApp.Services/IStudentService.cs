using StudentMvcApp.Entities.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentMvcApp.Services
{
    public interface IStudentService
    {
        Task<List<StudentDto>> GetAllAsync();
        Task<StudentDto?> GetByIdAsync(int id);
        Task AddAsync(StudentDto student);
        Task UpdateAsync(StudentDto student);
        Task DeleteAsync(int id);
    }
}
