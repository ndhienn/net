using Supermarket.DataContracts; // Import để dùng Model
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// --- 1. Đăng ký các Dịch vụ (Services) ---
builder.Services.AddControllers(); // Đăng ký Controller
builder.Services.AddEndpointsApiExplorer();

// Cấu hình CORS (Để cho phép Client Uno gọi vào API này)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()   // Chấp nhận mọi nguồn
              .AllowAnyMethod()   // Chấp nhận mọi hành động (GET, POST...)
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// --- 2. Cấu hình đường ống xử lý (Pipeline) ---

// Bật Swagger UI để test API
// if (app.Environment.IsDevelopment())
// {
//     app.UseSwagger();
//     app.UseSwaggerUI();
// }

app.UseHttpsRedirection();

app.UseCors("AllowAll"); // Kích hoạt CORS

app.UseAuthorization();

app.MapControllers(); // Kích hoạt các Controller (như ProductsController)

// --- LỆNH QUAN TRỌNG NHẤT: CHẠY SERVER ---
app.Run();