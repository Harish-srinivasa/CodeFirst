using CodeFirst.Data;
using CodeFirst.Models;

namespace CodeFirst.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Student> GetAll()
        {
            return _context.Students.ToList();
        }

        public Student? GetById(int id)
        {
            return _context.Students.Find(id);
        }

        public bool Create(Student student)
        {
            _context.Students.Add(student);

            return _context.SaveChanges() > 0;
        }

        public bool Update(Student student)
        {
            var existing = _context.Students
                .Find(student.StudentId);

            if (existing == null)
                return false;

            existing.Name = student.Name;
            existing.DateOfBirth = student.DateOfBirth;
            existing.Email = student.Email;
            existing.Department = student.Department;
            existing.YearOfStudy = student.YearOfStudy;
            existing.UpdatedAt = DateTime.Now;

            return _context.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var student = _context.Students.Find(id);

            if (student == null)
                return false;

            _context.Students.Remove(student);

            return _context.SaveChanges() > 0;
        }
    }
}