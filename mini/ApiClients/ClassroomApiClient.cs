using LmsMini.Application.DTOs.Classroom;
using LmsMini.WebApp.ApiClients.Dto;
using LmsMini.WebApp.ApiClients.Dto.Classroom;
using LmsMini.WebApp.ApiClients.Dto.Student;
using LmsMini.WebApp.ApiClients.Dto.Lesson;
using Microsoft.AspNetCore.WebUtilities;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace LmsMini.WebApp.ApiClients
{
    public class ClassroomApiClient : IClassroomApiClient
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _jsonOptions;

        public ClassroomApiClient(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("LmsApi");

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };
        }

        // ====================================================================
        // === 1. PHƯƠNG THỨC QUẢN LÝ / DASHBOARD (Staff/Lecturer/Admin) ===
        // ====================================================================

        public async Task<List<ClassroomDashboardItemDto>> GetDashboardClassroomsAsync(ClassroomFilterDto filter)
        {
            var url = "api/Classroom/dashboard-classrooms";
            var query = new Dictionary<string, string?>();
            if (!string.IsNullOrWhiteSpace(filter.Keyword)) query["Keyword"] = filter.Keyword;
            if (!string.IsNullOrWhiteSpace(filter.MainClassId)) query["MainClassId"] = filter.MainClassId;
            url = QueryHelpers.AddQueryString(url, query);

            try
            {
                var resp = await _http.GetAsync(url);
                resp.EnsureSuccessStatusCode();
                return await resp.Content.ReadFromJsonAsync<List<ClassroomDashboardItemDto>>(_jsonOptions) ?? new();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ClassroomApiClient] GetDashboardClassroomsAsync error: {ex.Message}");
                return new();
            }
        }

        public async Task<ClassroomOverviewDto> GetClassroomOverviewAsync(string classroomId)
        {
            var resp = await _http.GetAsync($"api/Classroom/{classroomId}/Classroom-Dashboard-Detail");
            resp.EnsureSuccessStatusCode();
            return await resp.Content.ReadFromJsonAsync<ClassroomOverviewDto>(_jsonOptions)
                           ?? throw new InvalidOperationException("Overview is null");
        }

        public async Task<(bool IsSuccess, string? Error)> CreateClassroomAsync(CreateClassroomDto dto)
        {
            var resp = await _http.PostAsJsonAsync("api/Classroom/create-classroom", dto, _jsonOptions);
            if (resp.IsSuccessStatusCode) return (true, null);
            return (false, await resp.Content.ReadAsStringAsync());
        }

        // ====================================================================
        // === 2. PHƯƠNG THỨC STUDENT PORTAL (Đồng bộ với logic Flutter) ===
        // ====================================================================

        public async Task<List<ClassroomListDto>?> GetClassroomsForStudentAsync(string studentId)
        {
            try
            {
                var url = "api/Student/Classroom/My-Classrooms";
                var resp = await _http.GetAsync(url);
                if (!resp.IsSuccessStatusCode) return null;
                return await resp.Content.ReadFromJsonAsync<List<ClassroomListDto>>(_jsonOptions);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ClassroomApiClient] GetClassroomsForStudentAsync error: {ex.Message}");
                return null;
            }
        }

        public async Task<(bool IsSuccess, string? Error, string? ClassroomId)> JoinClassroomAsync(string studentId, string inviteCode)
        {
            try
            {
                var url = "api/Student/Classroom/JoinClass-bycode";
                var jsonPayload = JsonSerializer.Serialize(inviteCode.Trim());
                using var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                var response = await _http.PostAsync(url, content);

                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    using JsonDocument doc = JsonDocument.Parse(responseJson);
                    var root = doc.RootElement;

                    string? classroomId = null;
                    if (root.TryGetProperty("classroomId", out var idElement))
                        classroomId = idElement.GetString();
                    else if (root.TryGetProperty("ClassroomId", out idElement))
                        classroomId = idElement.GetString();

                    return (true, null, classroomId);
                }

                var errorBody = await response.Content.ReadAsStringAsync();
                string specificError = "Lỗi khi tham gia lớp học.";
                try
                {
                    var apiError = JsonSerializer.Deserialize<Dictionary<string, string>>(errorBody);
                    if (apiError != null && apiError.TryGetValue("Message", out var msg)) specificError = msg;
                }
                catch { }

                return (false, specificError, null);
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi kết nối: {ex.Message}", null);
            }
        }

        public async Task<int> GetClassroomsCountForStudent(string studentId)
        {
            var classes = await GetClassroomsForStudentAsync(studentId);
            return classes?.Count ?? 0;
        }
        public async Task<ClassDetailsDto?> GetClassDetailsForStudent(string classroomId, string studentId)
        {
            try
            {
                var url = $"api/Classroom/{classroomId}/Classroom-Dashboard-Detail";
                var response = await _http.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var overview = await response.Content.ReadFromJsonAsync<ClassroomOverviewDto>(_jsonOptions);

                    if (overview != null)
                    {
                        return new ClassDetailsDto
                        {
                            ClassroomId = overview.ClassroomId,
                            ClassName = overview.ClassName,
                            LecturerName = overview.LecturerName,

                            // Sửa lỗi Convert List và DateTime?
                            Lessons = overview.Lessons.Select(l => new LessonListItemDto
                            {
                                LessonId = l.LessonId,
                                Title = l.Title,
                                // Fix lỗi DateTime: Nếu l.CreateAt null thì dùng DateTime.Now
                                PostedDate = l.CreateAt ?? DateTime.Now
                            }).ToList(),

                            // Trong file ClassroomApiClient.cs tại phương thức GetClassDetailsForStudent

                            Assignments = overview.Assignments.Select(a => new AssignmentListItemDto
                            {
                                AssignId = a.AssignId,
                                Title = a.Title,
                                // SỬA TẠI ĐÂY: Sử dụng toán tử ?? để cung cấp giá trị dự phòng nếu Deadline bị null
                                // Nếu a.Deadline là null, nó sẽ lấy giá trị DateTime.MinValue (hoặc DateTime.Now tùy bạn)
                                Deadline = a.Deadline ?? DateTime.MinValue,
                                Status = a.DeadlineStatus == "Valid" ? "Còn hạn" : "Quá hạn"
                            }).ToList()
                        };
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Web App Client] Error: {ex.Message}");
                return null;
            }
        }

        private async Task<ClassDetailsDto?> GetBasicInfoFallback(string classroomId)
        {
            // Gọi lại danh sách lớp học của sinh viên để lấy thông tin tên lớp/giảng viên cơ bản
            var resp = await _http.GetAsync("api/Student/Classroom/My-Classrooms");
            if (resp.IsSuccessStatusCode)
            {
                var list = await resp.Content.ReadFromJsonAsync<List<ClassroomListDto>>(_jsonOptions);
                var item = list?.FirstOrDefault(x => x.ClassroomId == classroomId);
                if (item != null)
                {
                    return new ClassDetailsDto
                    {
                        ClassroomId = item.ClassroomId,
                        ClassName = item.ClassName,
                        LecturerName = item.LecturerName
                    };
                }
            }
            return null;
        }

        // === 3. PHƯƠNG THỨC CHO BÀI GIẢNG (LESSON) ===

        /// <summary>
        /// Lấy chi tiết bài giảng theo ID.
        /// </summary>
        public async Task<LessonDetailDto?> GetLessonDetailAsync(string classroomId, string lessonId)
        {
            try
            {
                // URL API: api/Classroom/{classroomId}/Lessons/{lessonId}/detail
                // Lưu ý: Route của LessonController là api/Classroom/{classroomId}/Lessons
                // Action GetLessonDetail là {lessonId}/detail
                var url = $"api/Classroom/{classroomId}/Lessons/{lessonId}/detail";

                var response = await _http.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"[API Error] GetLessonDetail: {response.StatusCode} - {error}");
                    return null;
                }

                return await response.Content.ReadFromJsonAsync<LessonDetailDto>(_jsonOptions);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ClassroomApiClient] GetLessonDetailAsync error: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Tải file đính kèm của bài giảng.
        /// Trả về luồng dữ liệu (Stream) để Web App stream lại cho người dùng.
        /// </summary>
        public async Task<(Stream? FileStream, string? ContentType, string? FileName)> DownloadLessonFileAsync(string classroomId, string fileId)
        {
            try
            {
                // URL API: api/Classroom/{classroomId}/Lessons/files/{filesId}/download
                var url = $"api/Classroom/{classroomId}/Lessons/files/{fileId}/download";

                var response = await _http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);

                if (!response.IsSuccessStatusCode) return (null, null, null);

                var stream = await response.Content.ReadAsStreamAsync();
                var contentType = response.Content.Headers.ContentType?.MediaType ?? "application/octet-stream";

                // Lấy tên file từ Content-Disposition header nếu có
                string? fileName = null;
                if (response.Content.Headers.ContentDisposition != null)
                {
                    fileName = response.Content.Headers.ContentDisposition.FileNameStar ?? response.Content.Headers.ContentDisposition.FileName;
                }

                // Nếu không có header, có thể lấy tạm fileId hoặc xử lý sau
                return (stream, contentType, fileName);
            }
            catch
            {
                return (null, null, null);
            }
        }

    }
}