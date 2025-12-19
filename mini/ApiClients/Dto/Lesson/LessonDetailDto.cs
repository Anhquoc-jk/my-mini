namespace LmsMini.WebApp.ApiClients.Dto.Lesson
{
    public class LessonDetailDto
    {
        public string? ClassroomID { get; set; }
        public string? LessonId { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }
        public DateTime? CreatedAt { get; set; }
        public List<LessonFileDto>? Files { get; set; }
    }

    public class LessonFileDto
    {
        public string? FilesId { get; set; }
        public string? FileName { get; set; }
        // FilePath và FileType thường không cần hiển thị, chỉ cần ID để download
    }
}