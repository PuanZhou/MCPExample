using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace MCPExample
{
    public class StudentService
    {
        private List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "林沖", Age = 20 },
            new Student { Id = 2, Name = "宋江", Age = 22 },
            new Student { Id = 3, Name = "魯智深", Age = 23 },
            new Student { Id = 4, Name = "武松", Age = 21 },
            new Student { Id = 5, Name = "吳用", Age = 30 },
        };

        public async Task<List<Student>> GetAllStudents()
        {
            return await Task.FromResult(students);
        }
        public async Task<Student> GetStudentByName(string name)
        {
            var student = students.FirstOrDefault(s => s.Name == name);
            if (student is null)
            {
                throw new KeyNotFoundException($"Student with name '{name}' not found.");
            }
            return await Task.FromResult(student);
        }
    }

    public class Student
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int Age { get; set; }
    }

}