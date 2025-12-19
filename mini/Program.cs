// Program.cs (Mã Nguồn Đầy Đủ Đã Cung Cấp)

using System.Net.Http.Headers;
using LmsMini.Domain.Models;
using LmsMini.WebApp.ApiClients;
using LmsMini.WebApp.Handlers;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using LmsMini.Application.DTOs.Classroom;
using Microsoft.Extensions.DependencyInjection;
using LmsMini.WebApp.Services;

var builder = WebApplication.CreateBuilder(args);

// --- CẤU HÌNH BASE URL ---
var apiBaseFromConfig = builder.Configuration["ApiBaseUrl"];
var ngrokEnv = Environment.GetEnvironmentVariable("NGROK_URL");
var apiBase = !string.IsNullOrWhiteSpace(apiBaseFromConfig) ? apiBaseFromConfig :
        !string.IsNullOrWhiteSpace(ngrokEnv) ? ngrokEnv :
        "https://localhost:7112/"; // fallback

if (!apiBase.EndsWith("/")) apiBase += "/";

// --- ĐĂNG KÝ SERVICES ---

builder.Services.AddRazorPages();

// Cookie Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
  .AddCookie(options =>
  {
      options.LoginPath = "/Account/Login";
      options.AccessDeniedPath = "/Account/AccessDenied";
  });

// HttpContextAccessor
builder.Services.AddHttpContextAccessor();

// AuthenticatedHttpMessageHandler
builder.Services.AddTransient<AuthenticatedHttpMessageHandler>();


// --- ĐĂNG KÝ HTTP CLIENTS VÀ API CLIENTS (Sử dụng AddScoped nhất quán) ---

// 1. Đăng ký Named Client "LmsApi" (Nơi cấu hình chung và Handler)
builder.Services.AddHttpClient("LmsApi", client =>
{
    client.BaseAddress = new Uri(apiBase);
    client.DefaultRequestHeaders.Accept.Clear();
    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    client.Timeout = TimeSpan.FromSeconds(60);
})
.AddHttpMessageHandler<AuthenticatedHttpMessageHandler>();


// 2. Register Client: Student (IStudentApiClient)
builder.Services.AddScoped<
  LmsMini.WebApp.ApiClients.IStudentApiClient,
  LmsMini.WebApp.ApiClients.StudentApiClient>();


// 3. Register Client: Classroom (IClassroomApiClient)
builder.Services.AddScoped<
  LmsMini.WebApp.ApiClients.IClassroomApiClient,
  LmsMini.WebApp.ApiClients.ClassroomApiClient>();

// 4. Register Client: Project (IProjectApiClient)
builder.Services.AddScoped<
  LmsMini.WebApp.ApiClients.IProjectApiClient,
  LmsMini.WebApp.ApiClients.ProjectApiClient>();

// 5. Register Client: Course (ICourseApiClient)
builder.Services.AddScoped<
  LmsMini.WebApp.ApiClients.ICourseApiClient,
  LmsMini.WebApp.ApiClients.CourseApiClient>();

// 6. Register Client: Assignment (IAssignmentApiClient)
builder.Services.AddScoped<
  LmsMini.WebApp.ApiClients.IAssignmentApiClient,
  LmsMini.WebApp.ApiClients.AssignmentApiClient>();

// 7. Register Client: ProjectClassroom (IProjectClassroomApiClient)
builder.Services.AddScoped<
  LmsMini.WebApp.ApiClients.IProjectClassroomApiClient,
  LmsMini.WebApp.ApiClients.ProjectClassroomApiClient>();

// 8. Register Client: Submission (MỚI)
builder.Services.AddScoped<
  LmsMini.WebApp.ApiClients.ISubmissionApiClient,
  LmsMini.WebApp.ApiClients.SubmissionApiClient>();


// --- BUILD VÀ PIPELINE ---
var app = builder.Build();

// Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

// Redirect root to login page
app.MapGet("/", context =>
{
    context.Response.Redirect("/Account/Login");
    return Task.CompletedTask;
});

app.Run();