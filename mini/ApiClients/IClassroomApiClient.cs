// LmsMini.WebApp/ApiClients/IClassroomApiClient.cs
using LmsMini.WebApp.ApiClients.Dto.Classroom;
using LmsMini.WebApp.ApiClients.Dto.Lesson;
using LmsMini.Application.DTOs.Classroom;
using LmsMini.WebApp.ApiClients.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;
// Cần đảm bảo các DTO này được định nghĩa ở đâu đó trong dự án của bạn:
// ClassroomOverviewDto, ClassroomFilterDto, ClassroomDashboardItemDto, CreateClassroomDto, ClassDetailsDto, ClassroomListDto
using LmsMini.WebApp.ApiClients.Dto.Student;

namespace LmsMini.WebApp.ApiClients
{
    public interface IClassroomApiClient
    {
        // === Phương thức Quản lý/Dashboard (Staff/Lecturer/Admin) ===
        Task<List<ClassroomDashboardItemDto>> GetDashboardClassroomsAsync(ClassroomFilterDto filter);
        Task<ClassroomOverviewDto> GetClassroomOverviewAsync(string classroomId);
        Task<(bool IsSuccess, string? Error)> CreateClassroomAsync(CreateClassroomDto dto);

        // === Phương thức Student Portal (Đã xác nhận trong các lỗi trước) ===
        Task<List<ClassroomListDto>?> GetClassroomsForStudentAsync(string studentId);
        Task<int> GetClassroomsCountForStudent(string studentId);
        Task<ClassDetailsDto?> GetClassDetailsForStudent(string classroomId, string studentId);
        // PHƯƠNG THỨC MỚI: Tham gia lớp học bằng Mã mời
        Task<(bool IsSuccess, string? Error, string? ClassroomId)> JoinClassroomAsync(string studentId, string inviteCode);

        Task<LessonDetailDto?> GetLessonDetailAsync(string classroomId, string lessonId);
        Task<(Stream? FileStream, string? ContentType, string? FileName)> DownloadLessonFileAsync(string classroomId, string fileId);
    }

    // NOTE: Trong thực tế, các DTO này phải nằm trong thư mục DTOs chung
    // Giả định ClassDetailsDto và ClassroomListDto tồn tại.
    // Nếu chưa có, bạn cần tạo chúng.
}