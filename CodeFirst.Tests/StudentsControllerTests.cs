using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using CodeFirst.Controllers;
using CodeFirst.Models;
using CodeFirst.Repositories;

namespace CodeFirst.Tests
{
    public class StudentsControllerTests
    {
        [Fact]
        public void GetById_MissingStudent_ReturnsNotFound()
        {
            var repository = new Mock<IStudentRepository>();

            repository.Setup(r => r.GetById(999))
                .Returns((Student?)null);

            var controller = new StudentsController(
                repository.Object
            );

            var result = controller.GetById(999);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public void WriteOperations_RequireTeacherRole()
        {
            string[] methods = { "Create", "Update", "Delete" };

            foreach (var methodName in methods)
            {
                var method = typeof(StudentsController)
                    .GetMethod(methodName);

                Assert.NotNull(method);

                var attributes = method!.GetCustomAttributes(
                    typeof(AuthorizeAttribute), true
                );

                Assert.Contains(attributes, attribute =>
                    ((AuthorizeAttribute)attribute).Roles
                    == "Teacher"
                );
            }
        }
    }
}