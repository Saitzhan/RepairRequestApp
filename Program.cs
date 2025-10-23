using Microsoft.EntityFrameworkCore;
using RepairRequestApp.Middlewares;  
using RepairRequestApp.Models;
using RepairRequestApp.Repositories;
using RepairRequestApp.Services;


var builder = WebApplication.CreateBuilder(args);

// Добавляем сервисы
builder.Services.AddControllersWithViews();

// Добавляем Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Подключаем базу данных
builder.Services.AddDbContext<ApplicationContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<RepairRequestRepository>();
builder.Services.AddScoped<RepairRequestService>();


var app = builder.Build();

// Включаем Swagger при запуске (в режиме разработки)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Настраиваем HTTP-пайплайн
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// 👇 Наш middleware для перехвата ошибок
app.UseMiddleware<ErrorHandlingMiddleware>();


app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

// Маршруты для MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=RepairRequest}/{action=Index}/{id?}");

// Маршруты для API
app.MapControllers();

app.Run();
