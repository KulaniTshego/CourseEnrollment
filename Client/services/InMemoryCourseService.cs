using Client.Services;
using Client.Shared;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace Client.Shared


{
   
        public class UserDto
        {
            public string FullName { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
    }

    public class InMemoryUserAuth
    {
        private readonly List<UserDto> _users = new();


        public Task<bool> RegisterAsync(string fullName, string email, string password)
        {
            if (_users.Any(u => u.Email == email))
                return Task.FromResult(false); // Email already exists

            _users.Add(new UserDto
            {
                FullName = fullName,
                Email = email,
                Password = password
            });

            return Task.FromResult(true);
        }
        public Task<bool> RegisterUserAsync(UserDto user)
        {
            // Check if email already exists
            if (_users.Any(u => u.Email.ToLower() == user.Email.ToLower()))
                return Task.FromResult(false);

            _users.Add(user);
            return Task.FromResult(true);
        }

        public Task<UserDto?> LoginAsync(string email, string password)
        {
            var user = _users.FirstOrDefault(u => u.Email.ToLower() == email.ToLower() && u.Password == password);
            return Task.FromResult(user);
        }

        public Task<List<UserDto>> GetAllUsersAsync() => Task.FromResult(_users);
    }
    public class InMemoryCourseService
    {
        private readonly List<CourseDto> _courses;
        private int _nextId = 1;

        public InMemoryCourseService()
        {
            _courses = new List<CourseDto>
        {
           new CourseDto { Title = "Computer Science 101", Description = "Introduction to computer science", Id=_nextId++ },
                new CourseDto { Title = "Mechanical Engineering", Description = "Basics of mechanical engineering",Id=_nextId++},
                new CourseDto { Title = "Business Management", Description = "Learn business and management skills", Id=_nextId++},
                new CourseDto { Title = "Electrical Engineering", Description = "Learn electrical systems", Id=_nextId++ },
                new CourseDto { Title = "Civil Engineering", Description = "Construction and civil projects", Id=_nextId++}
        };
        }

        public Task<List<CourseDto>> GetCoursesAsync() => Task.FromResult(_courses);

        public Task AddCourseAsync(CourseDto course)
        {
            course.Id = _nextId++;
            _courses.Add(course);
            return Task.CompletedTask;
        }

        public Task UpdateCourseAsync(CourseDto course)
        {
            var existing = _courses.FirstOrDefault(c => c.Id == course.Id);
            if (existing != null)
            {
                existing.Title = course.Title;
                existing.Description = course.Description;
            }
            return Task.CompletedTask;
        }

        public Task DeleteCourseAsync(int id)
        {
            var course = _courses.FirstOrDefault(c => c.Id == id);
            if (course != null) _courses.Remove(course);
            return Task.CompletedTask;
        }
    }



}
