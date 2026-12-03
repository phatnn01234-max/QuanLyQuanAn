using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.
builder.Services.AddControllersWithViews();

// 1. ĐĂNG KÝ DỊCH VỤ SESSION (Thêm vào trước builder.Build)

builder.Services.AddSession(options => {
    options.IdleTimeout = TimeSpan.FromHours(4); // Cài đặt thời gian tự động đăng xuất nếu không thao tác (VD: 4 tiếng)
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

////// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// 2. KÍCH HOẠT SESSION (Bắt buộc phải nằm giữa UseRouting và UseAuthorization)

app.UseSession();

app.UseAuthorization();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    // 3. ĐỔI ROUTE MẶC ĐỊNH: Chạy app lên là vào thẳng Auth/Login
    pattern: "{controller=Auth}/{action=Login}/{id?}")
    .WithStaticAssets();

app.Run();