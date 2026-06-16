using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Interfaces;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
        {
            return await _context.Students.ToListAsync();
        }

        public async Task<Student> GetStudentByIdAsync(int id)
        {
            return await _context.Students
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Student> AddStudentAsync(Student student)
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return student;
        }

        public async Task<Student> UpdateStudentAsync(int id, Student student)
        {
            var existing = await _context.Students
                .FirstOrDefaultAsync(s => s.Id == id);
            
            if (existing == null) return null;
            
            existing.Name = student.Name;
            existing.Age = student.Age;
            existing.Email = student.Email;
            existing.Marks = student.Marks;
            existing.Subject = student.Subject;
            
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.Id == id);
            
            if (student == null) return false;
            
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<IEnumerable<Student>> GetPassingStudentsAsync()
{
    return await _context.Students
        .Where(s => s.Marks >= 50)
        .ToListAsync();
}

public async Task<double> GetAverageMarksAsync()
{
    return await _context.Students
        .AverageAsync(s => s.Marks);
}

public async Task<Student> GetTopStudentAsync()
{
    return await _context.Students
        .OrderByDescending(s => s.Marks)
        .FirstOrDefaultAsync();
}
    }
}