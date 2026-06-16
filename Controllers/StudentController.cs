using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI.Interfaces;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentRepository _repository;

        public StudentController(IStudentRepository repository)
        {
            _repository = repository;
        }

        // GET api/students
        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            try
            {
                var students = await _repository.GetAllStudentsAsync();
                return Ok(students);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // GET api/students/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            try
            {
                var student = await _repository.GetStudentByIdAsync(id);
                if (student == null)
                    return NotFound("Student not found");
                return Ok(student);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // POST api/students
        [HttpPost]
        public async Task<IActionResult> AddStudent(Student student)
        {
            try
            {
                var added = await _repository.AddStudentAsync(student);
                return CreatedAtAction(nameof(GetStudentById), 
                    new { id = added.Id }, added);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // PUT api/students/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, Student student)
        {
            try
            {
                var updated = await _repository.UpdateStudentAsync(id, student);
                if (updated == null)
                    return NotFound("Student not found");
                return Ok(updated);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // DELETE api/students/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            try
            {
                var result = await _repository.DeleteStudentAsync(id);
                if (!result)
                    return NotFound("Student not found");
                return Ok("Student deleted successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
         [HttpGet("passing")]
         public async Task<IActionResult> GetPassingStudents()
        {
            try
            {
                var result = await _repository.GetPassingStudentsAsync();
                return Ok(result);
            }
            catch(Exception ex)
            {
                 return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("average")]

        public async Task<IActionResult> GetAverageMarks()
        {
            try
            {
                var result = await _repository.GetAverageMarksAsync();
                return Ok(result);
            }
            catch(Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet("top")]
        public async Task<IActionResult> GetTopStudent()
        {
            try{
            var result = await _repository.GetTopStudentAsync();
            return Ok(result);
            }
            catch(Exception ex)
            {
                return StatusCode(500,ex.Message);
            }
        }
           
    }
}