using Microsoft.EntityFrameworkCore;
using StudentMvcApp.Data.Models;
using StudentMvcApp.Entities.DTOs;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentMvcApp.Services
{
    public class StudentService : IStudentService
    {
        private readonly StudentDbContext _context;

        public StudentService(StudentDbContext context)
        {
            _context = context;
        }

        public async Task<List<StudentDto>> GetAllAsync()
        {
            return await _context.Students
                .Select(s => new StudentDto
                {
                    Id = s.Id,
                    Name = s.Name ?? string.Empty,
                    Age = s.Age ?? 0,
                    Course = s.Course ?? string.Empty
                })
                .ToListAsync();
        }

        public async Task<StudentDto?> GetByIdAsync(int id)
        {
            var s = await _context.Students.FindAsync(id);
            if (s == null) return null;
            return new StudentDto
            {
                Id = s.Id,
                Name = s.Name ?? string.Empty,
                Age = s.Age ?? 0,
                Course = s.Course ?? string.Empty
            };
        }

        public async Task AddAsync(StudentDto student)
        {
            var entity = new Student
            {
                Name = student.Name,
                Age = student.Age,
                Course = student.Course
            };
            _context.Students.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(StudentDto student)
        {
            var entity = await _context.Students.FindAsync(student.Id);
            if (entity != null)
            {
                entity.Name = student.Name;
                entity.Age = student.Age;
                entity.Course = student.Course;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Students.FindAsync(id);
            if (entity != null)
            {
                _context.Students.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
