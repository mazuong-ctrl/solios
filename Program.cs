using solios.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC + dịch vụ cung cấp nội dung trang (dữ liệu sản phẩm, đối thủ, lộ trình, nhóm)
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<ISiteContentService, SiteContentService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseStatusCodePagesWithReExecute("/Home/NotFoundPage");
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
