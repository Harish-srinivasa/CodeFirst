using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using CodeFirst.DTOs;
using CodeFirst.Models;
using CodeFirst.Repositories;

namespace CodeFirst.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Student,Teacher")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentRepository _repository;

        public StudentsController(IStudentRepository repository)
        {
            _repository = repository;
        }

        // READ ALL
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                return Ok(_repository.GetAll());
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "Unable to retrieve students"
                });
            }
        }

        // READ BY ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var student = _repository.GetById(id);

                if (student == null)
                    return NotFound(new
                    {
                        message = "Student not found"
                    });

                return Ok(student);
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "Unable to retrieve student"
                });
            }
        }

        // CREATE
        [HttpPost]
        [Authorize(Roles = "Teacher")]
        public IActionResult Create(StudentDto dto)
        {
            try
            {
                var userId = int.Parse(
                    User.FindFirstValue(
                        ClaimTypes.NameIdentifier
                    )!
                );

                var student = new Student
                {
                    Name = dto.Name,
                    DateOfBirth = dto.DateOfBirth!.Value,
                    Email = dto.Email,
                    Department = dto.Department,
                    YearOfStudy = dto.YearOfStudy,
                    CreatedBy = userId
                };

                if (!_repository.Create(student))
                    return StatusCode(500, new
                    {
                        message = "Unable to create student"
                    });

                return Ok(new
                {
                    message = "Student created successfully"
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while creating student"
                });
            }
        }

        // UPDATE
        [HttpPut("{id}")]
        [Authorize(Roles = "Teacher")]
        public IActionResult Update(int id, StudentDto dto)
        {
            try
            {
                var student = new Student
                {
                    StudentId = id,
                    Name = dto.Name,
                    DateOfBirth = dto.DateOfBirth!.Value,
                    Email = dto.Email,
                    Department = dto.Department,
                    YearOfStudy = dto.YearOfStudy
                };

                if (!_repository.Update(student))
                    return NotFound(new
                    {
                        message = "Student not found"
                    });

                return Ok(new
                {
                    message = "Student updated successfully"
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while updating student"
                });
            }
        }

        // DELETE
        [HttpDelete("{id}")]
        [Authorize(Roles = "Teacher")]
        public IActionResult Delete(int id)
        {
            try
            {
                if (!_repository.Delete(id))
                    return NotFound(new
                    {
                        message = "Student not found"
                    });

                return Ok(new
                {
                    message = "Student deleted successfully"
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while deleting student"
                });
            }
        }
    }
}