# Solios Suncare — ASP.NET Core MVC (.NET 10)

Website giới thiệu sản phẩm Solios Daily Calm Sunscreen (Team Aliens).

## Chạy
- Visual Studio: mở `solios.csproj` → F5
- Hoặc PowerShell: `dotnet run` → mở http://localhost:5080

## Cấu trúc
- `Services/SiteContentService.cs` — TOÀN BỘ nội dung (giá, tính năng, đối thủ, lộ trình, thành viên). Sửa chữ ở đây.
- `Controllers/HomeController.cs` — Index, Subscribe (form email, POST + validate), Error, 404.
- `Models/` — các model + `SubscribeForm` (DataAnnotations).
- `Views/Home/Index.cshtml` — trang chính (Hero, The Label, Customers, Positioning, Future, Team, CTA).
- `Views/Shared/_Icon.cshtml` — bộ icon SVG; `_Layout.cshtml` — header/footer.
- `wwwroot/css/site.css`, `wwwroot/js/site.js` — CSS & JavaScript thuần (không Bootstrap/jQuery).
- `wwwroot/images/` — ảnh cắt từ file thiết kế PDF.

## Đưa lên Internet (Deploy)
- **GitHub Pages (bản tĩnh, miễn phí):** `.github/workflows/pages.yml` tự build bản tĩnh bằng `scripts/build-static.sh` mỗi khi push lên `main`.
  Bật một lần: repo → Settings → Pages → Source: **GitHub Actions**. Địa chỉ: `https://<user>.github.io/<repo>/`.
  Bản tĩnh không có server: form email chỉ hiện lời cảm ơn, không lưu email.
- **Bản đầy đủ (.NET chạy thật):** Azure App Service (Free F1, .NET 10) → Deployment Center → chọn repo GitHub;
  hoặc Render/Railway dùng `Dockerfile`.
