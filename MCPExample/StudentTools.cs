using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using ModelContextProtocol.Server;

namespace MCPExample
{
    [McpServerToolType]
    public class StudentTools
    {
        private readonly StudentService _studentService;

        public StudentTools(StudentService studentService)
        {
            _studentService = studentService;
        }

        [McpServerTool,Description("取得所有學生資料")]
        public async Task<string> GetAllStudents()
        {
            var result = await _studentService.GetAllStudents();

            return JsonSerializer.Serialize(result);
        }

        [McpServerTool, Description("依姓名取得學生資料")]
        public async Task<string> GetStudentByName(string name)
        {
            var result = await _studentService.GetStudentByName(name);
            return JsonSerializer.Serialize(result);
        }
    }
}