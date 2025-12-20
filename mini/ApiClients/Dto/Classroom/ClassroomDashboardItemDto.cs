namespace LmsMini.WebApp.ApiClients.Dto.Classroom
{
    public class ClassroomDashboardItemDto
    {
        public string ClassroomId { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;
        public string ClassSub { get; set; } = string.Empty; // Tên môn học
        public string MainClassName { get; set; } = string.Empty; // Lớp chủ nhiệm (nếu có)
        public string LecturerName { get; set; } = string.Empty;
        public string ClassStatus { get; set; } = string.Empty;
        public string InviteCode { get; set; } = string.Empty;
        public string? Course { get; set; }
    }
}