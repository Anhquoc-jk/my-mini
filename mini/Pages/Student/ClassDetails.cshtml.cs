using LmsMini.WebApp.ApiClients;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using LmsMini.WebApp.ApiClients.Dto.Student;

namespace LmsMini.WebApp.Pages.Student
{
    [Authorize(Roles = "Student")]
    public class ClassDetailsModel : PageModel
    {
        private readonly IClassroomApiClient _classroomApiClient;

        public ClassDetailsDto ClassDetails { get; set; } = new ClassDetailsDto();

        [TempData]
        public string Message { get; set; }

        public ClassDetailsModel(IClassroomApiClient classroomApiClient)
        {
            _classroomApiClient = classroomApiClient;
        }

        public async Task<IActionResult> OnGetAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return RedirectToPage("/Student/Classrooms");
            }

            try
            {
                var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                // Giả định API ClassroomApiClient có phương thức GetClassDetailsForStudent
                ClassDetails = await _classroomApiClient.GetClassDetailsForStudent(id, studentId)
                               ?? throw new Exception("Classroom not found.");

            }
            catch (Exception ex)
            {
                Message = $"Lỗi tải chi tiết lớp học: {ex.Message}";
                return RedirectToPage("/Student/Classrooms");
            }
            return Page();
        }
    }
}