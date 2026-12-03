using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using solios.Models;
using solios.Services;

namespace solios.Controllers;

public class HomeController(ISiteContentService content, ILogger<HomeController> logger) : Controller
{
    public IActionResult Index()
    {
        return View(content.GetHome());
    }

    // Form đăng ký nhận tin ở cuối trang (#contact)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Subscribe(SubscribeForm form)
    {
        if (!ModelState.IsValid)
        {
            var error = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage;
            TempData["SubscribeError"] = error ?? "Please enter a valid email address.";
            TempData["SubscribeEmail"] = form.Email;
        }
        else
        {
            // Demo: chỉ ghi log. Có thể thay bằng lưu database / gửi email.
            logger.LogInformation("New Solios subscriber: {Email}", form.Email);
            TempData["SubscribeSuccess"] = "Thank you! We'll let you know when Solios launches near you.";
        }

        return Redirect(Url.Action(nameof(Index)) + "#contact");
    }

    public IActionResult NotFoundPage()
    {
        Response.StatusCode = 404;
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
