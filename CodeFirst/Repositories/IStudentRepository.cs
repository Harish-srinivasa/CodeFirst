using CodeFirst.Models;

namespace CodeFirst.Repositories
{
    public interface IStudentRepository
    {
        List<Student> GetAll();

        Student? GetById(int id);

        bool Create(Student student);

        bool Update(Student student);

        bool Delete(int id);
    }
}