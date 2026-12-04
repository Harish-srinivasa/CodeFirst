using Xunit;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace CodeFirst.SeleniumTests
{
    public class StudentManagementTests : IDisposable
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        private const string BaseUrl =
            "https://localhost:44310/";

        private const string Password = "Test@12345";

        public StudentManagementTests()
        {
            var options = new ChromeOptions();

            options.AcceptInsecureCertificates = true;

            _driver = new ChromeDriver(options);

            _driver.Manage().Window.Maximize();

            _wait = new WebDriverWait(
                _driver,
                TimeSpan.FromSeconds(15)
            );

            _driver.Navigate().GoToUrl(BaseUrl);
        }

        private IWebElement Find(By locator)
        {
            return _wait.Until(driver =>
            {
                var element = driver.FindElement(locator);

                return element.Displayed && element.Enabled
                    ? element
                    : null;
            })!;
        }

        private void ClickButton(string text)
        {
            Find(By.XPath(
                $"//button[normalize-space()='{text}']"
            )).Click();
        }

        private void EnterText(string id, string value)
        {
            var element = Find(By.Id(id));

            element.Clear();
            element.SendKeys(value);
        }

        private void EnterDate(string id, string value)
        {
            var element = Find(By.Id(id));

            var script = (IJavaScriptExecutor)_driver;

            script.ExecuteScript(@"
                const setter = Object.getOwnPropertyDescriptor(
                    HTMLInputElement.prototype, 'value'
                ).set;

                setter.call(arguments[0], arguments[1]);

                arguments[0].dispatchEvent(
                    new Event('input', { bubbles: true })
                );

                arguments[0].dispatchEvent(
                    new Event('change', { bubbles: true })
                );
            ", element, value);
        }

        private void WaitForText(string text)
        {
            _wait.Until(driver =>
                driver.FindElement(By.TagName("body"))
                    .Text.Contains(text)
            );
        }

        private string RegisterUser(string role)
        {
            string email =
                $"{Guid.NewGuid():N}@example.com";

            ClickButton("Create Account");

            EnterText("reg-name", "Selenium User");

            EnterDate("reg-dob", "2000-05-15");

            new SelectElement(
                Find(By.Id("reg-role"))
            ).SelectByText(role);

            EnterText("reg-email", email);

            EnterText("reg-password", Password);

            ClickButton("Register");

            WaitForText("Registration successful");

            ClickButton("Back to Login");

            return email;
        }

        private void Login(string email)
        {
            EnterText("login-email", email);

            EnterText("login-password", Password);

            ClickButton("Login");

            WaitForText("Student Management System");
        }

        // TEST 1: Registration and Login
        [Fact]
        public void RegistrationAndLogin()
        {
            string email = RegisterUser("Teacher");

            Login(email);

            Assert.Contains(
                "Role: Teacher",
                _driver.FindElement(By.TagName("body")).Text
            );

            var script = (IJavaScriptExecutor)_driver;

            var token = script.ExecuteScript(
                "return sessionStorage.getItem('token');"
            );

            Assert.NotNull(token);
        }

        // TEST 2: Teacher CRUD Operations
        [Fact]
        public void TeacherCanPerformCRUD()
        {
            string email = RegisterUser("Teacher");

            Login(email);

            string studentEmail =
                $"{Guid.NewGuid():N}@example.com";

            // CREATE
            EnterText("student-name", "Selenium Student");

            EnterDate("student-dob", "2005-06-15");

            EnterText("student-email", studentEmail);

            EnterText(
                "student-department",
                "Computer Science"
            );

            new SelectElement(
                Find(By.Id("student-year"))
            ).SelectByValue("3");

            ClickButton("Add Student");

            WaitForText("Student created successfully");

            // READ
            var rowLocator = By.XPath(
                $"//tr[td[normalize-space()='{studentEmail}']]"
            );

            var row = Find(rowLocator);

            Assert.Contains("Selenium Student", row.Text);

            // UPDATE
            row.FindElement(
                By.XPath(".//button[normalize-space()='Edit']")
            ).Click();

            EnterText(
                "student-name",
                "Updated Selenium Student"
            );

            ClickButton("Update Student");

            WaitForText("Student updated successfully");

            _wait.Until(driver =>
                driver.FindElement(rowLocator)
                    .Text.Contains("Updated Selenium Student")
            );

            // DELETE
            Find(rowLocator).FindElement(
                By.XPath(".//button[normalize-space()='Delete']")
            ).Click();

            _wait.Until(driver =>
            {
                try
                {
                    return driver.SwitchTo().Alert();
                }
                catch (NoAlertPresentException)
                {
                    return null;
                }
            })!.Accept();

            WaitForText("Student deleted successfully");

            _wait.Until(driver =>
                driver.FindElements(rowLocator).Count == 0
            );

            Assert.Empty(
                _driver.FindElements(rowLocator)
            );
        }

        // TEST 3: Student Read-Only Access
        [Fact]
        public void StudentHasReadOnlyAccess()
        {
            string email = RegisterUser("Student");

            Login(email);

            WaitForText("Student Records");

            Assert.Contains(
                "Role: Student",
                _driver.FindElement(By.TagName("body")).Text
            );

            Assert.NotNull(
                Find(By.TagName("table"))
            );

            Assert.Empty(
                _driver.FindElements(
                    By.XPath("//button[normalize-space()='Add Student']")
                )
            );

            Assert.Empty(
                _driver.FindElements(
                    By.XPath("//button[normalize-space()='Edit']")
                )
            );

            Assert.Empty(
                _driver.FindElements(
                    By.XPath("//button[normalize-space()='Delete']")
                )
            );
        }

        // TEST 4: Logout and Session Clearance
        [Fact]
        public void LogoutClearsSession()
        {
            string email = RegisterUser("Teacher");

            Login(email);

            ClickButton("Logout");

            Find(By.Id("login-email"));

            var script = (IJavaScriptExecutor)_driver;

            Assert.Null(script.ExecuteScript(
                "return sessionStorage.getItem('token');"
            ));

            Assert.Null(script.ExecuteScript(
                "return sessionStorage.getItem('role');"
            ));

            Assert.Null(script.ExecuteScript(
                "return sessionStorage.getItem('name');"
            ));

            _driver.Navigate().Refresh();

            Assert.NotNull(
                Find(By.Id("login-email"))
            );
        }

        public void Dispose()
        {
            _driver.Quit();
            _driver.Dispose();
        }
    }
}